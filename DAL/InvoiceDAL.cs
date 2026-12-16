using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class InvoiceDAL
    {
        private static string MapMethodDisplay(string? dbMethod) => dbMethod switch
        {
            "Transfer" => "Chuyển khoản",
            "Card" => "Thẻ POS",
            _ => "Tiền mặt"
        };

        private static Dictionary<int, List<OrderLine>> LoadOrderDetails(IEnumerable<int> orderIds)
        {
            var result = new Dictionary<int, List<OrderLine>>();
            int[] ids = orderIds.Distinct().ToArray();
            if (ids.Length == 0) return result;

            string paramNames = string.Join(",", ids.Select((_, idx) => $"@id{idx}"));
            string sql = $@"
                SELECT d.OrderId, m.Code AS ProductId, m.Name AS ProductName,
                       d.Quantity, d.UnitPrice, ISNULL(d.Note, N'') AS Note
                FROM SaleOrderDetail d
                INNER JOIN MenuItem m ON d.MenuItemId = m.MenuItemId
                WHERE d.OrderId IN ({paramNames})
                ORDER BY d.OrderDetailId";

            SqlParameter[] parameters = ids
                .Select((id, idx) => new SqlParameter($"@id{idx}", id))
                .ToArray();

            DataTable dt = DbHelper.ExecuteQuery(sql, parameters);
            foreach (DataRow r in dt.Rows)
            {
                int orderId = Convert.ToInt32(r["OrderId"]);
                if (!result.TryGetValue(orderId, out List<OrderLine>? lines))
                {
                    lines = new List<OrderLine>();
                    result[orderId] = lines;
                }

                lines.Add(new OrderLine(
                    r["ProductName"]?.ToString() ?? string.Empty,
                    Convert.ToInt32(r["Quantity"]),
                    Convert.ToDecimal(r["UnitPrice"]),
                    r["ProductId"]?.ToString() ?? string.Empty,
                    r["Note"]?.ToString() ?? string.Empty));
            }

            return result;
        }

        internal List<Invoice> GetInvoices(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT i.InvoiceId, i.Code AS InvoiceCode, i.IssuedAt,
                       o.OrderId, o.Code AS OrderCode, o.CreatedAt, o.PaidAt,
                       o.Subtotal, o.DiscountAmount, o.TotalAmount,
                       ISNULL(v.Code, '') AS VoucherCode,
                       ISNULL(t.Code, '') AS TableCode,
                       ISNULL(p.Method, 'Cash') AS PaymentMethod,
                       ISNULL(p.AmountReceived, o.TotalAmount) AS AmountReceived,
                       e.FullName AS CashierName
                FROM Invoice i
                INNER JOIN SaleOrder o ON i.OrderId = o.OrderId
                INNER JOIN Employee e ON o.EmployeeId = e.EmployeeId
                LEFT JOIN DiningTable t ON o.TableId = t.TableId
                LEFT JOIN Voucher v ON o.VoucherId = v.VoucherId
                OUTER APPLY (
                    SELECT TOP 1 Method, AmountReceived
                    FROM Payment
                    WHERE OrderId = o.OrderId
                    ORDER BY PaidAt DESC, PaymentId DESC
                ) p
                WHERE COALESCE(o.PaidAt, i.IssuedAt) >= @From
                  AND COALESCE(o.PaidAt, i.IssuedAt) < @To
                ORDER BY COALESCE(o.PaidAt, i.IssuedAt) DESC, i.InvoiceId DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To", toDate.Date.AddDays(1))
            });

            var orderIds = dt.AsEnumerable().Select(r => Convert.ToInt32(r["OrderId"])).ToList();
            Dictionary<int, List<OrderLine>> detailsByOrder = LoadOrderDetails(orderIds);

            var list = new List<Invoice>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                int orderId = Convert.ToInt32(r["OrderId"]);
                DateTime createdAt = Convert.ToDateTime(r["CreatedAt"]);
                DateTime paidAt = r["PaidAt"] == DBNull.Value
                    ? Convert.ToDateTime(r["IssuedAt"])
                    : Convert.ToDateTime(r["PaidAt"]);

                OrderLine[] lines = detailsByOrder.TryGetValue(orderId, out List<OrderLine>? orderLines)
                    ? orderLines.ToArray()
                    : Array.Empty<OrderLine>();

                decimal discount = Convert.ToDecimal(r["DiscountAmount"]);
                string voucherCode = r["VoucherCode"]?.ToString() ?? string.Empty;
                var order = new Order(
                    r["OrderCode"]?.ToString() ?? string.Empty,
                    createdAt.ToString("HH:mm"),
                    0,
                    lines,
                    voucherCode,
                    1,
                    discount);

                string tableCode = r["TableCode"]?.ToString() ?? string.Empty;
                string tableDisplay = string.IsNullOrWhiteSpace(tableCode)
                    ? "Mang về"
                    : $"Tại quán · Bàn {tableCode}";

                list.Add(new Invoice(
                    r["InvoiceCode"]?.ToString() ?? string.Empty,
                    order,
                    tableDisplay,
                    MapMethodDisplay(r["PaymentMethod"]?.ToString()),
                    Convert.ToDecimal(r["AmountReceived"]),
                    paidAt,
                    r["CashierName"]?.ToString() ?? string.Empty));
            }

            return list;
        }

        internal Invoice? GetByCode(string invoiceCode)
        {
            if (string.IsNullOrWhiteSpace(invoiceCode)) return null;

            const string sql = @"
                SELECT TOP 1 i.InvoiceId, i.Code AS InvoiceCode, i.IssuedAt,
                       o.OrderId, o.Code AS OrderCode, o.CreatedAt, o.PaidAt,
                       o.Subtotal, o.DiscountAmount, o.TotalAmount,
                       ISNULL(v.Code, '') AS VoucherCode,
                       ISNULL(t.Code, '') AS TableCode,
                       ISNULL(p.Method, 'Cash') AS PaymentMethod,
                       ISNULL(p.AmountReceived, o.TotalAmount) AS AmountReceived,
                       e.FullName AS CashierName
                FROM Invoice i
                INNER JOIN SaleOrder o ON i.OrderId = o.OrderId
                INNER JOIN Employee e ON o.EmployeeId = e.EmployeeId
                LEFT JOIN DiningTable t ON o.TableId = t.TableId
                LEFT JOIN Voucher v ON o.VoucherId = v.VoucherId
                OUTER APPLY (
                    SELECT TOP 1 Method, AmountReceived
                    FROM Payment
                    WHERE OrderId = o.OrderId
                    ORDER BY PaidAt DESC, PaymentId DESC
                ) p
                WHERE i.Code = @Code";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Code", invoiceCode.Trim())
            });

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            int orderId = Convert.ToInt32(r["OrderId"]);
            Dictionary<int, List<OrderLine>> detailsByOrder = LoadOrderDetails(new[] { orderId });
            OrderLine[] lines = detailsByOrder.TryGetValue(orderId, out List<OrderLine>? orderLines)
                ? orderLines.ToArray()
                : Array.Empty<OrderLine>();

            DateTime createdAt = Convert.ToDateTime(r["CreatedAt"]);
            DateTime paidAt = r["PaidAt"] == DBNull.Value
                ? Convert.ToDateTime(r["IssuedAt"])
                : Convert.ToDateTime(r["PaidAt"]);

            var order = new Order(
                r["OrderCode"]?.ToString() ?? string.Empty,
                createdAt.ToString("HH:mm"),
                0,
                lines,
                r["VoucherCode"]?.ToString() ?? string.Empty,
                1,
                Convert.ToDecimal(r["DiscountAmount"]));

            string tableCode = r["TableCode"]?.ToString() ?? string.Empty;
            string tableDisplay = string.IsNullOrWhiteSpace(tableCode)
                ? "Mang về"
                : $"Tại quán · Bàn {tableCode}";

            return new Invoice(
                r["InvoiceCode"]?.ToString() ?? string.Empty,
                order,
                tableDisplay,
                MapMethodDisplay(r["PaymentMethod"]?.ToString()),
                Convert.ToDecimal(r["AmountReceived"]),
                paidAt,
                r["CashierName"]?.ToString() ?? string.Empty);
        }
    }
}
