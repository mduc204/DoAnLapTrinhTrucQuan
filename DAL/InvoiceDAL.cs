using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.DAL;

internal sealed class InvoiceDAL
{
    internal IReadOnlyList<Invoice> GetInvoices(DateTime fromDate, DateTime toDate)
    {
        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var command = new SqlCommand("""
            SELECT i.Code AS InvoiceCode, o.OrderId, o.Code AS OrderCode, o.CreatedAt,
                   o.Subtotal, o.DiscountAmount, COALESCE(v.Code,'') AS VoucherCode,
                   t.Code AS TableCode, p.Method, p.Amount, COALESCE(p.AmountReceived,p.Amount) AS AmountReceived,
                   p.PaidAt, e.FullName AS CashierName
            FROM Invoice i
            INNER JOIN SaleOrder o ON o.OrderId=i.OrderId
            INNER JOIN Payment p ON p.OrderId=o.OrderId
            INNER JOIN Employee e ON e.EmployeeId=p.EmployeeId
            LEFT JOIN DiningTable t ON t.TableId=o.TableId
            LEFT JOIN Voucher v ON v.VoucherId=o.VoucherId
            WHERE i.IssuedAt>=@fromDate AND i.IssuedAt<@toDate
            ORDER BY i.IssuedAt DESC, i.InvoiceId DESC
            """, connection);
        command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = fromDate.Date;
        command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = toDate.Date.AddDays(1);
        var headers = new DataTable();
        using (var reader = command.ExecuteReader())
            headers.Load(reader);
        return headers.AsEnumerable().Select(row => MapInvoice(row, connection)).ToArray();
    }

    internal Invoice? GetByCode(string invoiceCode)
    {
        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var command = new SqlCommand("""
            SELECT i.Code AS InvoiceCode, o.OrderId, o.Code AS OrderCode, o.CreatedAt,
                   o.Subtotal, o.DiscountAmount, COALESCE(v.Code,'') AS VoucherCode,
                   t.Code AS TableCode, p.Method, p.Amount, COALESCE(p.AmountReceived,p.Amount) AS AmountReceived,
                   p.PaidAt, e.FullName AS CashierName
            FROM Invoice i
            INNER JOIN SaleOrder o ON o.OrderId=i.OrderId
            INNER JOIN Payment p ON p.OrderId=o.OrderId
            INNER JOIN Employee e ON e.EmployeeId=p.EmployeeId
            LEFT JOIN DiningTable t ON t.TableId=o.TableId
            LEFT JOIN Voucher v ON v.VoucherId=o.VoucherId
            WHERE i.Code=@code
            """, connection);
        command.Parameters.Add("@code", SqlDbType.VarChar, 15).Value = invoiceCode.Trim();
        var headers = new DataTable();
        using (var reader = command.ExecuteReader())
            headers.Load(reader);
        return headers.Rows.Count == 0 ? null : MapInvoice(headers.Rows[0], connection);
    }

    private static Invoice MapInvoice(DataRow row, SqlConnection connection)
    {
        int orderId = Convert.ToInt32(row["OrderId"]);
        var linesTable = new DataTable();
        using (var command = new SqlCommand("""
            SELECT m.Name AS ProductName, m.Code AS ProductCode, d.Quantity, d.UnitPrice,
                   COALESCE(d.Note,'') AS Note
            FROM SaleOrderDetail d
            INNER JOIN MenuItem m ON m.MenuItemId=d.MenuItemId
            WHERE d.OrderId=@orderId
            ORDER BY d.OrderDetailId
            """, connection))
        {
            command.Parameters.Add("@orderId", SqlDbType.Int).Value = orderId;
            using var reader = command.ExecuteReader();
            linesTable.Load(reader);
        }

        var lines = linesTable.AsEnumerable().Select(line => new OrderLine(
            (string)line["ProductName"], Convert.ToInt32(line["Quantity"]), Convert.ToDecimal(line["UnitPrice"]),
            (string)line["ProductCode"], (string)line["Note"])).ToArray();
        var order = new Order((string)row["OrderCode"], Convert.ToDateTime(row["CreatedAt"]).ToString("HH:mm"),
            1, lines, (string)row["VoucherCode"], 1, Convert.ToDecimal(row["DiscountAmount"]));
        string? tableCode = row["TableCode"] == DBNull.Value ? null : (string)row["TableCode"];
        string method = row["Method"]?.ToString() switch
        {
            "Cash" => "Tiền mặt",
            "Transfer" => "Chuyển khoản",
            "Card" => "Thẻ POS",
            _ => row["Method"]?.ToString() ?? string.Empty
        };

        return new Invoice((string)row["InvoiceCode"], order,
            tableCode is null ? "Mang về" : $"Tại quán · Bàn {tableCode}", method,
            Convert.ToDecimal(row["AmountReceived"]), Convert.ToDateTime(row["PaidAt"]),
            row["CashierName"]?.ToString() ?? string.Empty);
    }
}
