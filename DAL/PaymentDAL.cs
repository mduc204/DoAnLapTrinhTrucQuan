using System.Data;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal sealed class PaymentDAL
{
    internal PaymentRecord ProcessPayment(Order order, string? tableCode, string method, decimal amountReceived)
    {
        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        object? Scalar(string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue("@" + name, value ?? DBNull.Value);
            return command.ExecuteScalar();
        }

        int Execute(string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue("@" + name, value ?? DBNull.Value);
            return command.ExecuteNonQuery();
        }

        if (!Session.CanCollect || Session.EmployeeId <= 0)
            throw new InvalidOperationException("Không xác định được nhân viên đang đăng nhập.");

        object? employee = Scalar("SELECT e.EmployeeId FROM Employee e JOIN Role r ON r.RoleId=e.RoleId WHERE e.EmployeeId=@id AND e.IsActive=1 AND r.Name IN (N'Quản lý',N'Thu ngân')",
            ("id", Session.EmployeeId));
        if (employee is null || employee == DBNull.Value)
            throw new InvalidOperationException("Tài khoản không có quyền thanh toán hoặc đã bị khóa.");
        if (order.Total <= 0 || amountReceived < order.Total)
            throw new InvalidOperationException("Số tiền khách đưa chưa đủ thanh toán.");

        object? voucherId = DBNull.Value;
        if (!string.IsNullOrWhiteSpace(order.Voucher))
        {
            using var command = new SqlCommand("SELECT * FROM Voucher WITH (UPDLOCK,HOLDLOCK) WHERE Code=@code", connection, transaction);
            command.Parameters.AddWithValue("@code", order.Voucher);
            var voucherRows = new DataTable();
            using (var reader = command.ExecuteReader())
                voucherRows.Load(reader);
            if (voucherRows.Rows.Count == 0)
                throw new InvalidOperationException("Không tìm thấy voucher. Hãy áp dụng lại.");

            var voucher = VoucherDAL.MapVoucher(voucherRows.Rows[0]);
            decimal discount = VoucherBLL.CalculateDiscount(voucher, order.Subtotal, tableCode is null);
            if (discount != order.Discount)
                throw new InvalidOperationException("Điều kiện voucher đã thay đổi. Hãy áp dụng lại.");
            voucherId = Convert.ToInt32(voucherRows.Rows[0]["VoucherId"]);
        }
        else if (order.Discount != 0)
        {
            throw new InvalidOperationException("Đơn có giảm giá nhưng không có mã voucher.");
        }

        if (order.Revision == 0)
            order = order with { Code = SalesDAL.AllocateCode(transaction, invoice: false) };
        SalesDAL.CheckOrder(transaction, order, tableCode);
        object? orderInfo = Scalar("SELECT OrderId FROM SaleOrder WITH (UPDLOCK,HOLDLOCK) WHERE Code=@code AND Status='Open'",
            ("code", order.Code));
        int orderId;
        DateTime paidAt = (DateTime)Scalar("SELECT GETDATE()")!;
        if (method == "Cash" && Scalar("""
            IF OBJECT_ID('dbo.CashHandover','U') IS NOT NULL
                SELECT 1 FROM CashHandover h WITH (UPDLOCK,HOLDLOCK) JOIN Shift s ON s.ShiftId=h.ShiftId
                WHERE h.BusinessDate=CAST(@now AS date) AND h.Counted IS NOT NULL
                  AND CAST(@now AS time)>=s.StartTime AND CAST(@now AS time)<s.EndTime
            """, ("now", paidAt)) is int)
            throw new InvalidOperationException("Ca đã bàn giao quỹ. Không thể nhận thêm tiền mặt cho ca này.");
        if (orderInfo is null || orderInfo == DBNull.Value)
        {
            object? existing = Scalar("SELECT OrderId FROM SaleOrder WHERE Code=@code", ("code", order.Code));
            if (existing is not null && existing != DBNull.Value)
                throw new InvalidOperationException("Đơn này đã được thanh toán hoặc đã hủy.");

            object? insertedOrder = Scalar("""
                INSERT INTO SaleOrder(Code,TableId,EmployeeId,VoucherId,Status,Subtotal,DiscountAmount,TotalAmount,PaidAt)
                VALUES(@code,(SELECT TableId FROM DiningTable WHERE Code=@tableCode),@employeeId,@voucherId,
                       'Paid',@subtotal,@discount,@total,@paidAt);
                SELECT CAST(SCOPE_IDENTITY() AS int);
                """, ("code", order.Code), ("tableCode", tableCode), ("employeeId", Session.EmployeeId),
                ("voucherId", voucherId), ("subtotal", order.Subtotal), ("discount", order.Discount),
                ("total", order.Total), ("paidAt", paidAt));
            orderId = Convert.ToInt32(insertedOrder);
        }
        else
        {
            orderId = Convert.ToInt32(orderInfo);
            if (Execute("""
                UPDATE SaleOrder SET TableId=(SELECT TableId FROM DiningTable WHERE Code=@tableCode),
                    EmployeeId=@employeeId,VoucherId=@voucherId,Status='Paid',Subtotal=@subtotal,
                    DiscountAmount=@discount,TotalAmount=@total,PaidAt=@paidAt
                WHERE OrderId=@orderId AND Status='Open'
                """, ("tableCode", tableCode), ("employeeId", Session.EmployeeId), ("voucherId", voucherId),
                ("subtotal", order.Subtotal), ("discount", order.Discount), ("total", order.Total),
                ("paidAt", paidAt), ("orderId", orderId)) != 1)
                throw new InvalidOperationException("Đơn hàng đã thay đổi. Hãy tải lại trước khi thanh toán.");
            Execute("DELETE FROM SaleOrderDetail WHERE OrderId=@orderId", ("orderId", orderId));
        }

        foreach (var line in order.Lines)
        {
            object? menuItemId = Scalar("SELECT MenuItemId FROM MenuItem WHERE Code=@code AND IsActive=1",
                ("code", line.ProductId));
            if (menuItemId is null || menuItemId == DBNull.Value)
                throw new InvalidOperationException($"Không tìm thấy món {line.ProductId} đang bán.");
            Execute("""
                INSERT INTO SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice,Note,KitchenStage)
                VALUES(@orderId,@menuItemId,@quantity,@price,@note,3)
                """, ("orderId", orderId), ("menuItemId", menuItemId), ("quantity", line.Quantity),
                ("price", line.UnitPrice), ("note", line.Note));
        }

        // Xuất theo tổng định lượng của cả đơn, cùng giao dịch với hóa đơn.
        var shortage = Scalar("""
            DECLARE @need TABLE (Id int PRIMARY KEY, Qty decimal(18,3));
            INSERT @need SELECT r.IngredientId,SUM(r.Quantity*d.Quantity)
                FROM SaleOrderDetail d JOIN Recipe r ON r.MenuItemId=d.MenuItemId
                WHERE d.OrderId=@id GROUP BY r.IngredientId;
            IF EXISTS (SELECT 1 FROM @need)
            BEGIN
                DECLARE @missing nvarchar(100);
                SELECT TOP(1) @missing=i.Name FROM Ingredient i WITH (UPDLOCK,HOLDLOCK)
                    JOIN @need n ON n.Id=i.IngredientId WHERE i.IsActive=0 OR i.StockQuantity<n.Qty;
                IF @missing IS NOT NULL BEGIN SELECT @missing; RETURN; END;
                INSERT StockTransaction(Code,Type,EmployeeId,Note)
                    VALUES(CONCAT('PXDH',@id),'Export',@employee,CONCAT(N'Bán hàng ',@code));
                DECLARE @stock int=SCOPE_IDENTITY();
                INSERT StockTransactionDetail(StockTransactionId,IngredientId,Quantity,UnitCost)
                    SELECT @stock,i.IngredientId,n.Qty,i.ImportPrice FROM Ingredient i JOIN @need n ON n.Id=i.IngredientId;
                UPDATE i SET StockQuantity=StockQuantity-n.Qty FROM Ingredient i JOIN @need n ON n.Id=i.IngredientId;
            END
            """, ("id", orderId), ("employee", Session.EmployeeId), ("code", order.Code));
        if (shortage is string ingredient)
            throw new InvalidOperationException($"Không đủ nguyên liệu hoặc đã ngừng dùng: {ingredient}. Hãy kiểm tra kho.");

        if (voucherId != DBNull.Value && Execute("""
            UPDATE Voucher SET UsedCount=UsedCount+1
            WHERE VoucherId=@voucherId AND IsActive=1 AND StartDate<=@now AND EndDate>=@now
              AND (UsageLimit IS NULL OR UsedCount<UsageLimit)
            """, ("voucherId", voucherId), ("now", paidAt)) != 1)
            throw new InvalidOperationException("Voucher vừa hết lượt hoặc hết hạn. Hãy áp dụng lại.");

        object? paymentId = Scalar("""
            INSERT INTO Payment(OrderId,Method,Amount,AmountReceived,PaidAt,EmployeeId)
            VALUES(@orderId,@method,@amount,@received,@paidAt,@employeeId);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """, ("orderId", orderId), ("method", method), ("amount", order.Total),
            ("received", amountReceived), ("paidAt", paidAt), ("employeeId", Session.EmployeeId));

        string invoiceCode = SalesDAL.AllocateCode(transaction, invoice: true);
        Execute("INSERT INTO Invoice(Code,OrderId,IssuedAt) VALUES(@code,@orderId,@issuedAt)",
            ("code", invoiceCode), ("orderId", orderId), ("issuedAt", paidAt));

        if (tableCode is not null && Execute("""
            UPDATE DiningTable SET Status='Available'
            WHERE Code=@code AND IsActive=1 AND Status IN ('Available','Occupied')
            """, ("code", tableCode)) != 1)
            throw new InvalidOperationException("Không thể trả bàn về trạng thái trống.");

        transaction.Commit();
        return new PaymentRecord(Convert.ToInt32(paymentId), orderId, invoiceCode, order.Code, method,
            order.Total, amountReceived, Math.Max(0, amountReceived - order.Total), paidAt,
            Session.EmployeeId, Session.FullName);
    }
}
