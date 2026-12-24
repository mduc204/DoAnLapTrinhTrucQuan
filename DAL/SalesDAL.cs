using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class SalesDAL
{
    internal static DataTable Tables(bool includeInactive = false) => DbHelper.ExecuteQuery("""
        SELECT t.Code AS TableId, t.Code AS TableName, N'Bàn tiêu chuẩn' AS TableType,
               t.Capacity AS Seats, t.IsActive, a.Name AS AreaName,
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

    internal static void RequireTableManager()
    {
        const string sql = """
            SELECT COUNT(*) FROM dbo.Employee e JOIN dbo.Role r ON r.RoleId=e.RoleId
            WHERE e.EmployeeId=@id AND e.IsActive=1 AND r.Name=N'Quản lý'
            """;
        if (!Session.CanManage || DbHelper.ExecuteScalar(sql, [new("@id", Session.EmployeeId)]) is not 1)
            throw new InvalidOperationException("Chỉ quản lý đang hoạt động được sửa bàn và khu vực.");
    }

    internal static void AddArea(string name)
    {
        RequireTableManager();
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
        if (capacity.HasValue) RequireTableManager();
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

    internal static DataTable Products() => ProductDAL.MenuRows();

    internal static bool Run(Action action)
    {
        try { action(); return true; }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            MessageBox.Show("Không thể cập nhật dữ liệu bán hàng.\n" + DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex));
            return false;
        }
    }

    // Keep the numeric range locked until the caller inserts and commits.
    internal static string AllocateCode(SqlTransaction tx, bool invoice)
    {
        var (table, prefix) = invoice ? ("Invoice", "HD") : ("SaleOrder", "DH");
        using var command = new SqlCommand($"""
            SELECT COALESCE(MAX(TRY_CONVERT(bigint, SUBSTRING(Code,3,13))),0)+1
            FROM dbo.{table} WITH (UPDLOCK,HOLDLOCK)
            WHERE Code LIKE '{prefix}[0-9]%'
              AND SUBSTRING(Code,3,13) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'
            """, tx.Connection, tx);
        long next = (long)command.ExecuteScalar()!;
        if (next > 9_999_999_999_999)
            throw new InvalidOperationException($"Đã hết mã {prefix}.");
        return prefix + next.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
    }

    // Mỗi lần lưu thay toàn bộ chi tiết nên ID dòng cuối là phiên bản của đơn.
    internal static void CheckOrder(SqlTransaction tx, Order order, string? tableCode)
    {
        using var cmd = new SqlCommand("""
            SELECT o.Code, o.Status, t.Code, (SELECT MAX(OrderDetailId) FROM SaleOrderDetail WHERE OrderId=o.OrderId)
            FROM SaleOrder o WITH (UPDLOCK,HOLDLOCK)
            LEFT JOIN DiningTable t ON t.TableId=o.TableId
            WHERE o.Code=@code OR (o.Status='Open' AND (t.Code=@table OR (o.TableId IS NULL AND @table IS NULL)))
            """, tx.Connection, tx);
        cmd.Parameters.AddWithValue("@code", order.Code);
        cmd.Parameters.Add("@table", SqlDbType.VarChar, 20).Value = (object?)tableCode ?? DBNull.Value;
        using var rows = cmd.ExecuteReader();
        bool exists = rows.Read();
        if (!exists && order.Revision == 0) return;
        if (!exists || order.Revision == 0 || rows.GetString(0) != order.Code ||
            rows.GetString(1) != "Open" || (rows.IsDBNull(2) ? null : rows.GetString(2)) != tableCode ||
            rows.IsDBNull(3) || rows.GetInt32(3) != order.Revision || rows.Read())
            throw new InvalidOperationException("Đơn hoặc bàn đã thay đổi. Hãy tải lại trước khi tiếp tục.");
    }

    internal sealed record OrderData(Dictionary<string, Order> Open, List<SalesRecord> History);

    internal static OrderData LoadOrders(bool includeHistory)
    {
        EnsureKitchenStage();
        var open = new Dictionary<string, Order>();
        var history = new List<SalesRecord>();
        var rows = DbHelper.ExecuteQuery("""
            SELECT d.OrderDetailId, d.KitchenStage, o.Code AS OrderCode, t.Code AS TableCode, o.CreatedAt, o.Status,
                   COALESCE(v.Code,'') AS VoucherCode, o.DiscountAmount,
                   m.Code AS ProductCode, m.Name AS ProductName, d.Quantity, d.UnitPrice,
                   COALESCE(d.Note,'') AS Note
            FROM SaleOrder o
            INNER JOIN SaleOrderDetail d ON d.OrderId=o.OrderId
            INNER JOIN MenuItem m ON m.MenuItemId=d.MenuItemId
            LEFT JOIN DiningTable t ON t.TableId=o.TableId
            LEFT JOIN Voucher v ON v.VoucherId=o.VoucherId
            WHERE o.Status = 'Open' OR (@IncludeHistory = 1 AND
                (o.Status = 'Cancelled' OR (o.Status = 'Paid' AND EXISTS
                    (SELECT 1 FROM Invoice i WHERE i.OrderId = o.OrderId AND i.Code IS NOT NULL))))
            ORDER BY o.OrderId,d.OrderDetailId OPTION (RECOMPILE)
            """, [new SqlParameter("@IncludeHistory", SqlDbType.Bit) { Value = includeHistory }]);
        foreach (var group in rows.AsEnumerable().GroupBy(r => (string)r["OrderCode"]))
        {
            var row = group.First();
            var lines = group.Select(item => new OrderLine((string)item["ProductName"], Convert.ToInt32(item["Quantity"]),
                Convert.ToDecimal(item["UnitPrice"]), (string)item["ProductCode"], (string)item["Note"]))
                .GroupBy(line => (line.ProductId, line.UnitPrice, line.Note))
                .Select(items => items.First() with { Quantity = items.Sum(item => item.Quantity) }).ToArray();
            var order = new Order(group.Key, (DateTime)row["CreatedAt"], 1,
                lines, (string)row["VoucherCode"], group.Max(r => (int)r["OrderDetailId"]), Convert.ToDecimal(row["DiscountAmount"]))
            {
                Kitchen = group.Select(item => new KitchenBatch((int)item["OrderDetailId"], (string)item["ProductName"],
                    (int)item["Quantity"], (byte)item["KitchenStage"], (string)item["Note"])).ToArray()
            };
            string? tableCode = row.Field<string>("TableCode");
            string tableName = tableCode is null ? "Mang về" : $"Tại quán · Bàn {tableCode}";
            switch ((string)row["Status"])
            {
                case "Open":
                    open[tableCode ?? string.Empty] = order;
                    break;
                case "Cancelled":
                    history.Add(new(order, tableName, null, "Đã hủy", true));
                    break;
                case "Paid":
                    history.Add(new(order, tableName, null, "Đã thanh toán"));
                    break;
            }
        }
        return new(open, history);
    }

    private static void EnsureKitchenStage()
    {
        if (DbHelper.ExecuteScalar("SELECT CASE WHEN COL_LENGTH('dbo.SaleOrderDetail','KitchenStage') IS NULL THEN 0 ELSE 1 END") is not 1)
        {
            DbHelper.ExecuteNonQuery("""
                ALTER TABLE dbo.SaleOrderDetail ADD KitchenStage TINYINT NOT NULL
                    CONSTRAINT DF_SaleOrderDetail_KitchenStage DEFAULT (0) WITH VALUES;
                """);
        }
        DbHelper.ExecuteNonQuery("""
            IF NOT EXISTS (SELECT 1 FROM sys.check_constraints
                           WHERE name='CK_SaleOrderDetail_KitchenStage')
                ALTER TABLE dbo.SaleOrderDetail ADD CONSTRAINT CK_SaleOrderDetail_KitchenStage
                    CHECK (KitchenStage BETWEEN 0 AND 3);
            UPDATE d SET KitchenStage=3
            FROM dbo.SaleOrderDetail d
            JOIN dbo.SaleOrder o ON o.OrderId=d.OrderId
            WHERE o.Status='Paid';
            """);
    }

    internal static void AdvanceKitchen(Order order, IEnumerable<KitchenBatch> batches)
    {
        using var db = DbHelper.GetConnection();
        db.Open();
        using var tx = db.BeginTransaction();
        RequireSeller(tx, kitchen: true);
        foreach (var batch in batches.OrderBy(b => b.DetailId))
        {
            using var cmd = new SqlCommand("""
                UPDATE d SET KitchenStage = KitchenStage + 1
                FROM SaleOrder o WITH (UPDLOCK) JOIN SaleOrderDetail d ON d.OrderId=o.OrderId
                WHERE o.Code=@code AND o.Status='Open' AND d.OrderDetailId=@id
                  AND d.KitchenStage=@stage AND d.KitchenStage<3
                  AND (SELECT MAX(OrderDetailId) FROM SaleOrderDetail WHERE OrderId=o.OrderId)=@revision
                """, db, tx);
            cmd.Parameters.AddWithValue("@code", order.Code);
            cmd.Parameters.AddWithValue("@id", batch.DetailId);
            cmd.Parameters.AddWithValue("@stage", batch.Stage);
            cmd.Parameters.AddWithValue("@revision", order.Revision);
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Đơn hoặc tiến độ bếp đã thay đổi. Hãy tải lại đơn.");
        }
        tx.Commit();
    }

    private static void RequireSeller(SqlTransaction tx, bool cancel = false, bool kitchen = false)
    {
        using var command = new SqlCommand("""
            SELECT r.Name FROM Employee e JOIN Role r ON r.RoleId=e.RoleId
            WHERE e.EmployeeId=@user AND e.IsActive=1
            """,tx.Connection,tx);
        command.Parameters.AddWithValue("@user", Session.EmployeeId);
        if (!(kitchen ? Session.CanViewOrders : Session.CanSell) || (cancel && !Session.CanCollect) || command.ExecuteScalar() as string != Session.Role)
            throw new InvalidOperationException("Quyền xử lý đơn không hợp lệ. Hãy đăng nhập lại.");
    }

    internal static void MoveTable(DiningTable from, DiningTable to)
    {
        if (!Session.CanSell || from.Order is not Order source || from.Id == to.Id)
            throw new InvalidOperationException("Không thể chuyển bàn.");
        using var db = DbHelper.GetConnection();
        db.Open();
        using var tx = db.BeginTransaction(IsolationLevel.Serializable);
        RequireSeller(tx);
        CheckOrder(tx, source, from.Id);
        if (to.Order is Order target) CheckOrder(tx, target, to.Id);
        using var command = new SqlCommand("""
            DECLARE @dest int=(SELECT TableId FROM DiningTable WITH (UPDLOCK,HOLDLOCK)
                WHERE Code=@to AND IsActive=1 AND Status IN ('Occupied','Available'));
            IF @dest IS NULL OR EXISTS (SELECT 1 FROM SaleOrder WHERE TableId=@dest
                AND Status='Open' AND (@target IS NULL OR Code<>@target))
                THROW 51000,N'Bàn đích đã thay đổi. Hãy tải lại.',1;
            IF @target IS NULL
                UPDATE SaleOrder SET TableId=@dest WHERE Code=@source;
            ELSE
            BEGIN
                DECLARE @destOrder int=(SELECT OrderId FROM SaleOrder WHERE Code=@target);
                INSERT SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice,Note,KitchenStage)
                    SELECT @destOrder,d.MenuItemId,d.Quantity,d.UnitPrice,d.Note,d.KitchenStage
                    FROM SaleOrderDetail d JOIN SaleOrder o ON o.OrderId=d.OrderId WHERE o.Code=@source;
                UPDATE SaleOrder SET Subtotal=(SELECT SUM(Quantity*UnitPrice) FROM SaleOrderDetail WHERE OrderId=@destOrder),
                    TotalAmount=(SELECT SUM(Quantity*UnitPrice) FROM SaleOrderDetail WHERE OrderId=@destOrder),
                    VoucherId=NULL, DiscountAmount=0 WHERE OrderId=@destOrder;
                UPDATE SaleOrder SET Status='Cancelled',Note=CONCAT(N'Gộp vào ',@target) WHERE Code=@source;
            END;
            UPDATE DiningTable SET Status='Available' WHERE Code=@from;
            UPDATE DiningTable SET Status='Occupied' WHERE TableId=@dest;
            """,db,tx);
        command.Parameters.AddWithValue("@from",from.Id);
        command.Parameters.AddWithValue("@to",to.Id);
        command.Parameters.AddWithValue("@source",source.Code);
        command.Parameters.Add("@target",SqlDbType.VarChar,15).Value=(object?)to.Order?.Code ?? DBNull.Value;
        command.ExecuteNonQuery();
        tx.Commit();
    }

    internal static Order Save(Order order, string? tableCode, int status)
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

        RequireSeller(tx, status == 1);
        if (status == 0 && order.Revision == 0)
            order = order with { Code = AllocateCode(tx, invoice: false) };
        CheckOrder(tx, order, tableCode);
        if (status == 1)
        {
            if (Execute("UPDATE SaleOrder SET Status='Cancelled' WHERE Code=@code AND Status='Open'", ("code", order.Code)) != 1)
                throw new InvalidOperationException("Đơn không còn ở trạng thái đang mở.");
            if (tableCode is not null)
                Execute("UPDATE DiningTable SET Status='Available' WHERE Code=@code", ("code", tableCode));
            tx.Commit();
            return order;
        }

        if (Session.EmployeeId <= 0)
            throw new InvalidOperationException("Không xác định được nhân viên đang đăng nhập.");

        var previous = new List<(int Item, decimal Price, string Note, int Quantity, byte Stage)>();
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
            // Read the latest kitchen progress inside the same transaction as the cart rewrite.
            using var remove = new SqlCommand("""
                DELETE FROM SaleOrderDetail
                OUTPUT deleted.MenuItemId, deleted.UnitPrice, deleted.Note, deleted.Quantity, deleted.KitchenStage
                WHERE OrderId=@id
                """, connection, tx);
            remove.Parameters.AddWithValue("@id", orderId);
            using var reader = remove.ExecuteReader();
            while (reader.Read())
                previous.Add((reader.GetInt32(0), reader.GetDecimal(1), reader.IsDBNull(2) ? "" : reader.GetString(2),
                    reader.GetInt32(3), reader.GetByte(4)));
        }

        foreach (var line in order.Lines)
        {
            object? menuItemId = Scalar("SELECT MenuItemId FROM MenuItem WHERE Code=@code AND IsActive=1", ("code", line.ProductId));
            if (menuItemId is null || menuItemId == DBNull.Value)
                throw new InvalidOperationException($"Không tìm thấy món {line.ProductId} đang bán.");
            void InsertBatch(int quantity, byte stage) => Execute("""
                INSERT INTO SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice,Note,KitchenStage)
                VALUES(@orderId,@menuItemId,@quantity,@unitPrice,@note,@stage)
                """, ("orderId", orderId), ("menuItemId", menuItemId), ("quantity", quantity),
                ("unitPrice", line.UnitPrice), ("note", line.Note), ("stage", stage));

            int remaining = line.Quantity;
            foreach (var batch in previous.Where(b => b.Item == (int)menuItemId && b.Price == line.UnitPrice &&
                         b.Note == line.Note).OrderByDescending(b => b.Stage))
            {
                if (remaining == 0) break;
                int retained = Math.Min(remaining, batch.Quantity);
                InsertBatch(retained, batch.Stage);
                remaining -= retained;
            }
            if (remaining > 0) InsertBatch(remaining, 0);
        }

        if (tableCode is not null && Execute("""
            UPDATE DiningTable SET Status='Occupied'
            WHERE Code=@code AND IsActive=1 AND Status IN ('Available','Occupied')
            """, ("code", tableCode)) != 1)
            throw new InvalidOperationException("Bàn không còn khả dụng.");

        int revision = Convert.ToInt32(Scalar("SELECT MAX(OrderDetailId) FROM SaleOrderDetail WHERE OrderId=@id", ("id", orderId)));
        tx.Commit();
        return order with { Revision = revision };
    }
}
