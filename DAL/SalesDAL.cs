using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class SalesDAL
{
    internal static DataTable Tables(bool includeInactive = false) => DbHelper.ExecuteQuery("""
        SELECT t.Code AS TableId, t.Code AS TableName, N'Bàn tiêu chuẩn' AS TableType,
               t.Capacity AS Seats, t.Capacity AS MaxSeats, t.IsActive, a.Name AS AreaName,
               CASE WHEN a.Name LIKE N'%Sân%' OR a.Name LIKE N'%vườn%' THEN 1
                    WHEN a.Name LIKE N'%Tầng 2%' THEN 2 ELSE 0 END AS MapArea,
               CASE WHEN t.IsActive=0 OR t.Status='Reserved' THEN 3
                    WHEN t.Status='Occupied' AND NOT EXISTS
                         (SELECT 1 FROM SaleOrder o WHERE o.TableId=t.TableId AND o.Status='Open') THEN 0
                    WHEN t.Status='Available' THEN 0
                    WHEN t.Status='Occupied' THEN 1 ELSE 3 END AS State
        FROM DiningTable t
        INNER JOIN Area a ON a.AreaId=t.AreaId
        WHERE (@IncludeInactive=1 OR t.IsActive=1) AND a.IsActive=1
        ORDER BY t.Code
        """, new[] { new SqlParameter("@IncludeInactive", includeInactive) });

    internal static List<TableArea> Areas() => DbHelper.ExecuteQuery(
        "SELECT AreaId, Name FROM dbo.Area WHERE IsActive=1 ORDER BY AreaId")
        .AsEnumerable().Select(r => new TableArea((int)r["AreaId"], (string)r["Name"])).ToList();

    internal static void AddArea(string name)
    {
        const string sql = """
            INSERT INTO dbo.Area(Name)
            SELECT @name WHERE NOT EXISTS
                (SELECT 1 FROM dbo.Area WITH (UPDLOCK,HOLDLOCK) WHERE Name=@name);
            """;
        if (DbHelper.ExecuteNonQuery(sql, [new("@name", name)]) != 1)
            throw new InvalidOperationException("Tên khu vực đã tồn tại.");
    }

    // Recompute under a lock when inserting, including inactive tables and areas.
    internal static string TableCode(TableArea area, int? capacity = null)
    {
        const string sql = """
            SET XACT_ABORT ON;
            BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM dbo.Area WITH (HOLDLOCK)
                           WHERE AreaId=@area AND Name=@name AND IsActive=1)
                THROW 51000,N'Khu vực không còn hoạt động.',1;
            DECLARE @next bigint;
            SELECT @next=COALESCE(MAX(TRY_CONVERT(bigint,SUBSTRING(Code,LEN(@prefix)+1,10))),0)+1
            FROM dbo.DiningTable WITH (UPDLOCK,HOLDLOCK)
            WHERE Code LIKE @prefix+'[0-9]%'
              AND SUBSTRING(Code,LEN(@prefix)+1,10) NOT LIKE '%[^0-9]%';
            DECLARE @code varchar(30)=@prefix+CASE WHEN @next<10 THEN '0' ELSE '' END+CONVERT(varchar(20),@next);
            IF LEN(@code)>10 THROW 51001,N'Mã bàn vượt quá 10 ký tự.',1;
            IF @capacity IS NOT NULL
                INSERT INTO dbo.DiningTable(Code,AreaId,Capacity,Status)
                VALUES(@code,@area,@capacity,'Available');
            COMMIT;
            SELECT @code;
            """;
        return (string)DbHelper.ExecuteScalar(sql, [new("@area", area.Id), new("@name", area.Name),
            new SqlParameter("@prefix", SqlDbType.VarChar, 20) { Value = area.Prefix },
            new SqlParameter("@capacity", SqlDbType.Int) { Value = (object?)capacity ?? DBNull.Value }])!;
    }

    internal static DataTable Products() => DbHelper.ExecuteQuery("""
        SELECT m.Code AS ProductId, m.Name AS ProductName, c.Name AS CategoryName,
               m.Price, m.IsActive
        FROM MenuItem m
        INNER JOIN Category c ON c.CategoryId=m.CategoryId
        WHERE m.IsActive=1 AND c.IsActive=1
        ORDER BY c.Name, m.Name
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

    internal static string NextCode()
    {
        object? value = DbHelper.ExecuteScalar("SELECT ISNULL(MAX(TRY_CONVERT(int, SUBSTRING(Code, 3, 20))), 0) + 1 FROM SaleOrder WHERE Code LIKE 'DH%'");
        return $"DH{Convert.ToInt32(value):000000}";
    }

    internal static void LoadOrders(IReadOnlyList<DiningTable> tables, DiningTable takeaway,
        List<Invoice> invoices, List<SalesRecord> cancelled)
    {
        var rows = DbHelper.ExecuteQuery("""
            SELECT o.Code AS OrderCode, t.Code AS TableCode, o.CreatedAt, o.Status,
                   COALESCE(v.Code,'') AS VoucherCode, o.DiscountAmount,
                   m.Code AS ProductCode, m.Name AS ProductName, d.Quantity, d.UnitPrice,
                   COALESCE(d.Note,'') AS Note, i.Code AS InvoiceCode,
                   COALESCE(p.PaidAt,i.IssuedAt) AS PaidAt,
                   COALESCE(p.AmountReceived,p.Amount,0) AS AmountReceived,
                   COALESCE(e.FullName,'') AS CashierName,
                   CASE p.Method WHEN 'Cash' THEN N'Tiền mặt' WHEN 'Card' THEN N'Thẻ POS'
                        WHEN 'Transfer' THEN N'Chuyển khoản' ELSE N'' END AS PaymentMethod
            FROM SaleOrder o
            INNER JOIN SaleOrderDetail d ON d.OrderId=o.OrderId
            INNER JOIN MenuItem m ON m.MenuItemId=d.MenuItemId
            LEFT JOIN DiningTable t ON t.TableId=o.TableId
            LEFT JOIN Voucher v ON v.VoucherId=o.VoucherId
            LEFT JOIN Invoice i ON i.OrderId=o.OrderId
            LEFT JOIN Payment p ON p.OrderId=o.OrderId
            LEFT JOIN Employee e ON e.EmployeeId=p.EmployeeId
            ORDER BY o.OrderId,d.OrderDetailId
            """);
        foreach (var table in tables.Append(takeaway)) table.Order = null;
        invoices.Clear();
        cancelled.Clear();
        foreach (var group in rows.AsEnumerable().GroupBy(r => (string)r["OrderCode"]))
        {
            var row = group.First();
            var lines = group.Select(item => new OrderLine((string)item["ProductName"], Convert.ToInt32(item["Quantity"]),
                Convert.ToDecimal(item["UnitPrice"]), (string)item["ProductCode"], (string)item["Note"])).ToArray();
            var order = new Order(group.Key, Convert.ToDateTime(row["CreatedAt"]).ToString("HH:mm"), 1,
                lines, (string)row["VoucherCode"], 1, Convert.ToDecimal(row["DiscountAmount"]));
            string? tableCode = row.Field<string>("TableCode");
            string tableName = tableCode is null ? "Mang về" : $"Tại quán · Bàn {tableCode}";
            switch ((string)row["Status"])
            {
                case "Open":
                    var table = tableCode is null ? takeaway : tables.FirstOrDefault(item => item.Id == tableCode);
                    if (table is not null) table.Order = order;
                    break;
                case "Cancelled":
                    cancelled.Add(new(order, tableName, null, "Đã hủy", true));
                    break;
                case "Paid" when row["InvoiceCode"] != DBNull.Value:
                    invoices.Add(new((string)row["InvoiceCode"], order, tableName, (string)row["PaymentMethod"],
                        Convert.ToDecimal(row["AmountReceived"]), Convert.ToDateTime(row["PaidAt"]), (string)row["CashierName"]));
                    break;
            }
        }
    }

    internal static void Save(Order order, string? tableCode, int status)
    {
        if (status is not (0 or 1))
            throw new InvalidOperationException("Trạng thái đơn hàng không hợp lệ.");

        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var tx = connection.BeginTransaction();

        object? Scalar(string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, tx);
            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue("@" + name, value ?? DBNull.Value);
            return command.ExecuteScalar();
        }

        int Execute(string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = new SqlCommand(sql, connection, tx);
            foreach (var (name, value) in parameters)
                command.Parameters.AddWithValue("@" + name, value ?? DBNull.Value);
            return command.ExecuteNonQuery();
        }

        if (status == 1)
        {
            if (Execute("UPDATE SaleOrder SET Status='Cancelled' WHERE Code=@code AND Status='Open'", ("code", order.Code)) != 1)
                throw new InvalidOperationException("Đơn không còn ở trạng thái đang mở.");
            if (tableCode is not null)
                Execute("UPDATE DiningTable SET Status='Available' WHERE Code=@code", ("code", tableCode));
            tx.Commit();
            return;
        }

        if (Session.EmployeeId <= 0)
            throw new InvalidOperationException("Không xác định được nhân viên đang đăng nhập.");

        object? orderId = Scalar("SELECT OrderId FROM SaleOrder WITH(UPDLOCK,HOLDLOCK) WHERE Code=@code", ("code", order.Code));
        object? voucherId = string.IsNullOrWhiteSpace(order.Voucher)
            ? DBNull.Value
            : Scalar("SELECT VoucherId FROM Voucher WHERE Code=@code AND IsActive=1", ("code", order.Voucher));
        if (!string.IsNullOrWhiteSpace(order.Voucher) && (voucherId is null || voucherId == DBNull.Value))
            throw new InvalidOperationException("Không tìm thấy voucher đang hoạt động.");
        if (order.Discount > 0 && string.IsNullOrWhiteSpace(order.Voucher))
            throw new InvalidOperationException("Đơn có giảm giá nhưng không có mã voucher.");

        if (orderId is null)
        {
            orderId = Scalar("""
                INSERT INTO SaleOrder(Code,TableId,EmployeeId,VoucherId,Status,Subtotal,DiscountAmount,TotalAmount)
                VALUES(@orderCode,(SELECT TableId FROM DiningTable WHERE Code=@tableCode),@employeeId,@voucherId,
                       'Open',@subtotal,@discount,@total);
                SELECT CAST(SCOPE_IDENTITY() AS int);
                """, ("orderCode", order.Code), ("tableCode", tableCode), ("employeeId", Session.EmployeeId),
                ("voucherId", voucherId), ("subtotal", order.Subtotal), ("discount", order.Discount), ("total", order.Total));
        }
        else
        {
            int updated = Execute("""
                UPDATE SaleOrder SET TableId=(SELECT TableId FROM DiningTable WHERE Code=@tableCode),
                    EmployeeId=@employeeId,VoucherId=@voucherId,Subtotal=@subtotal,
                    DiscountAmount=@discount,TotalAmount=@total
                WHERE OrderId=@orderId AND Status='Open'
                """, ("tableCode", tableCode), ("employeeId", Session.EmployeeId), ("voucherId", voucherId),
                ("subtotal", order.Subtotal), ("discount", order.Discount), ("total", order.Total), ("orderId", orderId));
            if (updated != 1)
                throw new InvalidOperationException("Đơn đã được thanh toán hoặc hủy.");
            Execute("DELETE FROM SaleOrderDetail WHERE OrderId=@orderId", ("orderId", orderId));
        }

        foreach (var line in order.Lines)
        {
            object? menuItemId = Scalar("SELECT MenuItemId FROM MenuItem WHERE Code=@code AND IsActive=1", ("code", line.ProductId));
            if (menuItemId is null || menuItemId == DBNull.Value)
                throw new InvalidOperationException($"Không tìm thấy món {line.ProductId} đang bán.");
            Execute("""
                INSERT INTO SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice,Note)
                VALUES(@orderId,@menuItemId,@quantity,@unitPrice,@note)
                """, ("orderId", orderId), ("menuItemId", menuItemId), ("quantity", line.Quantity),
                ("unitPrice", line.UnitPrice), ("note", line.Note));
        }

        if (tableCode is not null && Execute("""
            UPDATE DiningTable SET Status='Occupied'
            WHERE Code=@code AND IsActive=1 AND Status IN ('Available','Occupied')
            """, ("code", tableCode)) != 1)
            throw new InvalidOperationException("Bàn không còn khả dụng.");

        tx.Commit();
    }
}
