using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class SalesDAL
{
    internal static DataTable Tables() => DbHelper.ExecuteQuery("""
        SELECT t.*,a.MapArea FROM DiningTables t JOIN Areas a ON a.AreaName=t.AreaName
        WHERE Archived=0 ORDER BY TableId
        """);

    internal static bool Run(Action action)
    {
        try { action(); return true; }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            MessageBox.Show("Không thể cập nhật dữ liệu bán hàng. Kiểm tra kết nối và script DB/Sales.sql.\n" + ex.Message);
            return false;
        }
    }

    internal static string NextCode() => $"DH{Convert.ToInt32(DbHelper.ExecuteScalar("SELECT NEXT VALUE FOR SalesOrderNumber")):000000}";

    internal static void LoadOrders(IReadOnlyList<DiningTable> tables, DiningTable takeaway,
        List<Invoice> invoices, List<SalesRecord> cancelled)
    {
        var rows = DbHelper.ExecuteQuery("""
            SELECT o.*,d.ProductId,d.ProductName,d.Quantity,d.UnitPrice,d.Note
            FROM Orders o JOIN OrderDetails d ON o.OrderId=d.OrderId ORDER BY o.OrderId,d.LineNumber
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
                lines, (string)r["Voucher"], (int)r["Revision"]);
            string? id = r.Field<string>("TableId");
            string name = id == null ? "Mang về" : $"Tại quán · Bàn {id}";
            switch ((int)r["Status"])
            {
                case 0:
                    var table = id == null ? takeaway : tables.FirstOrDefault(t => t.Id == id);
                    if (table != null) table.Order = order;
                    break;
                case 1: cancelled.Add(new(order,name,null,"Đã hủy",true)); break;
                case 2: invoices.Add(new("HD"+order.Code[2..],order,name,(string)r["Method"],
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
        if (tableId != null && Exec("UPDATE DiningTables SET State=@next WHERE TableId=@id AND Archived=0 AND State=@expected",
            ("id",tableId),("expected",order.Revision==0 ? 0 : 1),("next",status==0 ? 1 : 2)) != 1)
            throw new InvalidOperationException("Trạng thái bàn đã thay đổi. Hãy mở lại sơ đồ.");
        string sql = order.Revision==0
            ? "INSERT Orders(OrderId,TableId,Guests,Voucher,Status,Revision,PaidAt,Method,Received,Cashier) VALUES(@id,@table,@guests,@voucher,@status,1,@paid,@method,@received,@cashier)"
            : "UPDATE Orders SET Revision=Revision+1,Voucher=@voucher,Status=@status,PaidAt=@paid,Method=@method,Received=@received,Cashier=@cashier WHERE OrderId=@id AND Revision=@revision AND Status=0";
        if (Exec(sql,("id",order.Code),("table",tableId),("guests",order.Guests),("voucher",order.Voucher),
            ("status",status),("revision",order.Revision),("paid",payment?.PaidAt),("method",payment?.Method),
            ("received",payment?.Received),("cashier",payment?.Cashier)) != 1)
            throw new InvalidOperationException("Đơn đã thay đổi. Hãy mở lại POS.");
        Exec("DELETE FROM OrderDetails WHERE OrderId=@id",("id",order.Code));
        for (int i=0;i<order.Lines.Length;i++)
        {
            var line=order.Lines[i];
            Exec("INSERT OrderDetails(OrderId,LineNumber,ProductId,ProductName,Quantity,UnitPrice,Note) VALUES(@id,@i,@product,@name,@qty,@price,@note)",
                ("id",order.Code),("i",i),("product",line.ProductId),("name",line.Name),("qty",line.Quantity),("price",line.UnitPrice),("note",line.Note));
        }
        tx.Commit();
    }
}
