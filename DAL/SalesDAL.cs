using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class SalesDAL
{
    internal static DataTable Tables() => DbHelper.ExecuteQuery("""
        SELECT t.Code AS TableId,t.TableName,t.TableType,t.Capacity AS Seats,t.MaxSeats,t.State,
               a.Name AS AreaName,a.MapArea
        FROM DiningTables t JOIN Areas a ON a.AreaId=t.AreaId
        WHERE t.IsActive=1 AND a.IsActive=1 ORDER BY t.Code
        """);

    internal static bool Run(Action action)
    {
        try { action(); return true; }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            MessageBox.Show("Không thể cập nhật dữ liệu bán hàng.\n" + ex.Message);
            return false;
        }
    }

    internal static string NextCode() => $"DH{Convert.ToInt32(DbHelper.ExecuteScalar("SELECT NEXT VALUE FOR SalesOrderNumber")):000000}";

    internal static void LoadOrders(IReadOnlyList<DiningTable> tables, DiningTable takeaway,
        List<Invoice> invoices, List<SalesRecord> cancelled)
    {
        var rows = DbHelper.ExecuteQuery("""
            SELECT o.Code AS OrderId,t.Code AS TableId,o.CreatedAt AS OpenedAt,o.Guests,o.Revision,
                   COALESCE(v.Code,'') AS Voucher,o.DiscountAmount,o.Status,m.Code AS ProductId,
                   d.ProductName,d.Quantity,d.UnitPrice,COALESCE(d.Note,'') AS Note,
                   i.Code AS InvoiceCode,p.PaidAt,COALESCE(p.AmountReceived,p.Amount) AS Received,
                   COALESCE(p.Cashier,e.FullName,'') AS Cashier,
                   CASE p.Method WHEN 'Cash' THEN N'Tiền mặt' WHEN 'Card' THEN N'Thẻ POS'
                        ELSE N'Chuyển khoản' END AS Method
            FROM SaleOrders o JOIN SaleOrderDetails d ON d.OrderId=o.OrderId
            JOIN MenuItems m ON m.MenuItemId=d.MenuItemId
            LEFT JOIN DiningTables t ON t.TableId=o.TableId
            LEFT JOIN Vouchers v ON v.VoucherId=o.VoucherId
            LEFT JOIN Invoices i ON i.OrderId=o.OrderId
            LEFT JOIN Payments p ON p.OrderId=o.OrderId
            LEFT JOIN Employees e ON e.EmployeeId=p.EmployeeId
            ORDER BY o.OrderId,d.OrderDetailId
            """);
        foreach (var table in tables.Append(takeaway)) table.Order = null;
        invoices.Clear();
        cancelled.Clear();
        foreach (var group in rows.AsEnumerable().GroupBy(r => (string)r["OrderId"]))
        {
            var r = group.First();
            var lines = group.Select(x => new OrderLine((string)x["ProductName"],(int)x["Quantity"],
                (decimal)x["UnitPrice"],(string)x["ProductId"],(string)x["Note"])).ToArray();
            var order = new Order(group.Key, ((DateTime)r["OpenedAt"]).ToString("HH:mm"), (int)r["Guests"],
                lines, (string)r["Voucher"], (int)r["Revision"], (decimal)r["DiscountAmount"]);
            string? id = r.Field<string>("TableId");
            string name = id == null ? "Mang về" : $"Tại quán · Bàn {id}";
            switch ((string)r["Status"])
            {
                case "Open":
                    var table = id == null ? takeaway : tables.FirstOrDefault(t => t.Id == id);
                    if (table != null) table.Order = order;
                    break;
                case "Cancelled": cancelled.Add(new(order,name,null,"Đã hủy",true)); break;
                case "Paid": invoices.Add(new((string)r["InvoiceCode"],order,name,(string)r["Method"],
                    (decimal)r["Received"],(DateTime)r["PaidAt"],(string)r["Cashier"])); break;
            }
        }
    }

    internal static void Save(Order order, string? tableId, int status, Invoice? payment = null)
    {
        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();
        int Exec(string sql, params (string,object?)[] args)
        {
            using var cmd = new SqlCommand(sql,connection,tx);
            foreach (var (name,value) in args) cmd.Parameters.AddWithValue("@"+name,value ?? DBNull.Value);
            return cmd.ExecuteNonQuery();
        }
        if (tableId != null && Exec("""
            UPDATE DiningTables SET State=@next WHERE Code=@id AND IsActive=1 AND State=@expected
            """, ("id",tableId),("expected",order.Revision==0 ? 0 : 1),("next",status==0 ? 1 : 2)) != 1)
            throw new InvalidOperationException("Trạng thái bàn đã thay đổi. Hãy mở lại sơ đồ.");

        string state = status switch { 0 => "Open", 1 => "Cancelled", 2 => "Paid", _ => throw new InvalidOperationException() };
        if (status == 2 && payment == null) throw new InvalidOperationException("Thiếu thanh toán.");
        if (order.Voucher != "" && status != 1)
        {
            using var check = new SqlCommand("SELECT * FROM Vouchers WITH(UPDLOCK,HOLDLOCK) WHERE Code=@code",connection,tx);
            check.Parameters.AddWithValue("@code",order.Voucher);
            var rows = new DataTable();
            using (var reader = check.ExecuteReader()) rows.Load(reader);
            if (rows.Rows.Count == 0 || Discount(VoucherDAL.MapVoucher(rows.Rows[0]),order.Subtotal,tableId == null) != order.Discount)
                throw new InvalidOperationException("Voucher đã thay đổi. Vui lòng áp dụng lại.");
            if (status == 2)
                Exec("UPDATE Vouchers SET UsedCount=UsedCount+1 WHERE Code=@code",("code",order.Voucher));
        }
        string sql = order.Revision == 0 ? """
            INSERT SaleOrders(Code,TableId,Guests,VoucherId,Status,Subtotal,DiscountAmount,TotalAmount,PaidAt,EmployeeId)
            VALUES(@id,(SELECT TableId FROM DiningTables WHERE Code=@table),@guests,
                (SELECT VoucherId FROM Vouchers WHERE Code=@voucher),@status,@subtotal,@discount,@total,@paid,
                (SELECT EmployeeId FROM Employees WHERE Username=@cashier))
            """ : """
            UPDATE SaleOrders SET Revision=Revision+1,VoucherId=(SELECT VoucherId FROM Vouchers WHERE Code=@voucher),
                Status=@status,Subtotal=@subtotal,DiscountAmount=@discount,TotalAmount=@total,PaidAt=@paid,
                EmployeeId=COALESCE(EmployeeId,(SELECT EmployeeId FROM Employees WHERE Username=@cashier))
            WHERE Code=@id AND Revision=@revision AND Status='Open'
            """;
        if (Exec(sql,("id",order.Code),("table",tableId),("guests",order.Guests),("voucher",order.Voucher),
            ("status",state),("revision",order.Revision),("paid",payment?.PaidAt),("cashier",payment?.Cashier),
            ("subtotal",order.Subtotal),("discount",order.Discount),("total",order.Total)) != 1)
            throw new InvalidOperationException("Đơn đã thay đổi. Hãy mở lại POS.");

        Exec("DELETE FROM SaleOrderDetails WHERE OrderId=(SELECT OrderId FROM SaleOrders WHERE Code=@id)",("id",order.Code));
        foreach (var line in order.Lines)
        {
            Exec("""
                INSERT SaleOrderDetails(OrderId,MenuItemId,ProductName,Quantity,UnitPrice,Note)
                VALUES((SELECT OrderId FROM SaleOrders WHERE Code=@id),(SELECT MenuItemId FROM MenuItems WHERE Code=@product),
                    @name,@qty,@price,@note)
                """, ("id",order.Code),("product",line.ProductId),("name",line.Name),("qty",line.Quantity),
                ("price",line.UnitPrice),("note",line.Note));
        }
        if (payment != null)
        {
            string method = payment.Method switch
            {
                "Tiền mặt" => "Cash", "Chuyển khoản" => "Transfer", "Thẻ POS" => "Card",
                _ => throw new InvalidOperationException("Phương thức thanh toán không hợp lệ.")
            };
            Exec("""
                INSERT Payments(OrderId,Method,Amount,AmountReceived,PaidAt,EmployeeId,Cashier)
                SELECT OrderId,@method,TotalAmount,@received,PaidAt,EmployeeId,@cashier FROM SaleOrders WHERE Code=@id;
                INSERT Invoices(Code,OrderId,IssuedAt)
                SELECT @invoice,OrderId,PaidAt FROM SaleOrders WHERE Code=@id;
                """, ("id",order.Code),("method",method),("received",payment.Received),
                ("cashier",payment.Cashier),("invoice",payment.Code));
        }
        tx.Commit();
    }

    internal static decimal Discount(Models.Catalog.Voucher? voucher, decimal subtotal, bool takeaway)
    {

        string scope = takeaway ? "Mang về" : "Tại quán";
        if (voucher == null || voucher.Status != "Đang hiệu lực" || subtotal < voucher.MinOrder ||
            (voucher.Scope != "Tất cả" && voucher.Scope != scope))
            throw new InvalidOperationException("Voucher không hợp lệ hoặc đơn chưa đủ điều kiện.");
        decimal value = voucher.DiscountType == "TienMat" ? voucher.DiscountValue : subtotal * voucher.DiscountValue / 100;
        if (voucher.MaxDiscount > 0) value = Math.Min(value,voucher.MaxDiscount);
        if (value >= subtotal) throw new InvalidOperationException("Số tiền thanh toán phải lớn hơn 0.");
        return Math.Round(value,0,MidpointRounding.AwayFromZero);
    }
}
