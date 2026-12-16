using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class PaymentDAL
    {
        private static int ResolveEmployeeId(SqlConnection conn, SqlTransaction tx, int employeeId)
        {
            if (employeeId > 0)
            {
                using var check = new SqlCommand("SELECT COUNT(1) FROM Employee WHERE EmployeeId = @Id", conn, tx);
                check.Parameters.AddWithValue("@Id", employeeId);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0) return employeeId;
            }

            if (!string.IsNullOrWhiteSpace(Session.Username))
            {
                using var byUser = new SqlCommand("SELECT TOP 1 EmployeeId FROM Employee WHERE Username = @U", conn, tx);
                byUser.Parameters.AddWithValue("@U", Session.Username);
                object? res = byUser.ExecuteScalar();
                if (res != null && res != DBNull.Value) return Convert.ToInt32(res);
            }

            using var fallback = new SqlCommand("SELECT TOP 1 EmployeeId FROM Employee ORDER BY EmployeeId", conn, tx);
            object? first = fallback.ExecuteScalar();
            return first != null && first != DBNull.Value ? Convert.ToInt32(first) : 1;
        }

        private static int? ResolveTableId(SqlConnection conn, SqlTransaction tx, string? tableCode)
        {
            if (string.IsNullOrWhiteSpace(tableCode)) return null;

            using var cmd = new SqlCommand("SELECT TOP 1 TableId FROM DiningTable WHERE Code = @Code", conn, tx);
            cmd.Parameters.AddWithValue("@Code", tableCode.Trim());
            object? res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : null;
        }

        private static int? ResolveVoucherId(SqlConnection conn, SqlTransaction tx, string? voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode)) return null;

            using var cmd = new SqlCommand("SELECT TOP 1 VoucherId FROM Voucher WHERE Code = @Code", conn, tx);
            cmd.Parameters.AddWithValue("@Code", voucherCode.Trim());
            object? res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : null;
        }

        private static int? ResolveMenuItemId(SqlConnection conn, SqlTransaction tx, OrderLine line)
        {
            if (!string.IsNullOrWhiteSpace(line.ProductId))
            {
                using var byCode = new SqlCommand("SELECT TOP 1 MenuItemId FROM MenuItem WHERE Code = @Code", conn, tx);
                byCode.Parameters.AddWithValue("@Code", line.ProductId.Trim());
                object? res = byCode.ExecuteScalar();
                if (res != null && res != DBNull.Value) return Convert.ToInt32(res);
            }

            if (!string.IsNullOrWhiteSpace(line.Name))
            {
                using var byName = new SqlCommand("SELECT TOP 1 MenuItemId FROM MenuItem WHERE Name = @Name", conn, tx);
                byName.Parameters.AddWithValue("@Name", line.Name.Trim());
                object? res = byName.ExecuteScalar();
                if (res != null && res != DBNull.Value) return Convert.ToInt32(res);
            }

            return null;
        }

        private static string NextInvoiceCode(SqlConnection conn, SqlTransaction tx, string orderCode)
        {
            string candidate = orderCode.StartsWith("DH", StringComparison.OrdinalIgnoreCase) && orderCode.Length > 2
                ? "HD" + orderCode[2..]
                : $"HD{DateTime.Now:yyMMddHHmmss}";

            using (var check = new SqlCommand("SELECT COUNT(1) FROM Invoice WHERE Code = @Code", conn, tx))
            {
                check.Parameters.AddWithValue("@Code", candidate);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    return candidate;
            }

            object? maxIdObj = new SqlCommand("SELECT ISNULL(MAX(InvoiceId), 0) + 1 FROM Invoice", conn, tx).ExecuteScalar();
            int nextNum = Convert.ToInt32(maxIdObj);
            while (true)
            {
                string code = $"HD{nextNum:D4}";
                using var check = new SqlCommand("SELECT COUNT(1) FROM Invoice WHERE Code = @Code", conn, tx);
                check.Parameters.AddWithValue("@Code", code);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    return code;
                nextNum++;
            }
        }

        internal bool ProcessPayment(
            Order order,
            string? tableCode,
            string dbMethod,
            decimal amountReceived,
            int employeeId,
            out string invoiceCode,
            out DateTime paidAt)
        {
            invoiceCode = string.Empty;
            paidAt = DateTime.Now;

            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int empId = ResolveEmployeeId(conn, tx, employeeId);
                int? tableId = ResolveTableId(conn, tx, tableCode);
                int? voucherId = ResolveVoucherId(conn, tx, order.Voucher);

                // 1. Tạo hoặc cập nhật SaleOrder thành Paid
                int orderId;
                using (var findOrder = new SqlCommand("SELECT TOP 1 OrderId FROM SaleOrder WHERE Code = @Code", conn, tx))
                {
                    findOrder.Parameters.AddWithValue("@Code", order.Code);
                    object? existingOrderId = findOrder.ExecuteScalar();
                    if (existingOrderId != null && existingOrderId != DBNull.Value)
                    {
                        orderId = Convert.ToInt32(existingOrderId);
                        using var updateOrder = new SqlCommand(@"
                            UPDATE SaleOrder
                            SET TableId = @TableId,
                                EmployeeId = @EmpId,
                                VoucherId = @VoucherId,
                                Status = 'Paid',
                                Subtotal = @Subtotal,
                                DiscountAmount = @Discount,
                                TotalAmount = @Total,
                                PaidAt = @PaidAt
                            WHERE OrderId = @OrderId", conn, tx);
                        updateOrder.Parameters.AddWithValue("@TableId", (object?)tableId ?? DBNull.Value);
                        updateOrder.Parameters.AddWithValue("@EmpId", empId);
                        updateOrder.Parameters.AddWithValue("@VoucherId", (object?)voucherId ?? DBNull.Value);
                        updateOrder.Parameters.AddWithValue("@Subtotal", order.Subtotal);
                        updateOrder.Parameters.AddWithValue("@Discount", order.Discount);
                        updateOrder.Parameters.AddWithValue("@Total", order.Total);
                        updateOrder.Parameters.AddWithValue("@PaidAt", paidAt);
                        updateOrder.Parameters.AddWithValue("@OrderId", orderId);
                        updateOrder.ExecuteNonQuery();

                        using var clearDetails = new SqlCommand("DELETE FROM SaleOrderDetail WHERE OrderId = @OrderId", conn, tx);
                        clearDetails.Parameters.AddWithValue("@OrderId", orderId);
                        clearDetails.ExecuteNonQuery();
                    }
                    else
                    {
                        using var insertOrder = new SqlCommand(@"
                            INSERT INTO SaleOrder (Code, TableId, EmployeeId, VoucherId, Status, Subtotal, DiscountAmount, TotalAmount, CreatedAt, PaidAt)
                            VALUES (@Code, @TableId, @EmpId, @VoucherId, 'Paid', @Subtotal, @Discount, @Total, @CreatedAt, @PaidAt);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx);
                        insertOrder.Parameters.AddWithValue("@Code", order.Code);
                        insertOrder.Parameters.AddWithValue("@TableId", (object?)tableId ?? DBNull.Value);
                        insertOrder.Parameters.AddWithValue("@EmpId", empId);
                        insertOrder.Parameters.AddWithValue("@VoucherId", (object?)voucherId ?? DBNull.Value);
                        insertOrder.Parameters.AddWithValue("@Subtotal", order.Subtotal);
                        insertOrder.Parameters.AddWithValue("@Discount", order.Discount);
                        insertOrder.Parameters.AddWithValue("@Total", order.Total);
                        insertOrder.Parameters.AddWithValue("@CreatedAt", paidAt);
                        insertOrder.Parameters.AddWithValue("@PaidAt", paidAt);
                        orderId = Convert.ToInt32(insertOrder.ExecuteScalar());
                    }
                }

                // 2. Lưu chi tiết đơn hàng (SaleOrderDetail)
                foreach (OrderLine line in order.Lines)
                {
                    int? menuItemId = ResolveMenuItemId(conn, tx, line);
                    if (menuItemId == null) continue;

                    using var insertDetail = new SqlCommand(@"
                        INSERT INTO SaleOrderDetail (OrderId, MenuItemId, Quantity, UnitPrice, Note)
                        VALUES (@OrderId, @MenuItemId, @Qty, @UnitPrice, @Note)", conn, tx);
                    insertDetail.Parameters.AddWithValue("@OrderId", orderId);
                    insertDetail.Parameters.AddWithValue("@MenuItemId", menuItemId.Value);
                    insertDetail.Parameters.AddWithValue("@Qty", line.Quantity);
                    insertDetail.Parameters.AddWithValue("@UnitPrice", line.UnitPrice);
                    insertDetail.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(line.Note) ? DBNull.Value : line.Note);
                    insertDetail.ExecuteNonQuery();
                }

                // 3. Lưu bản ghi thanh toán (Payment)
                using (var insertPayment = new SqlCommand(@"
                    INSERT INTO Payment (OrderId, Method, Amount, AmountReceived, PaidAt, EmployeeId)
                    VALUES (@OrderId, @Method, @Amount, @Received, @PaidAt, @EmpId)", conn, tx))
                {
                    insertPayment.Parameters.AddWithValue("@OrderId", orderId);
                    insertPayment.Parameters.AddWithValue("@Method", dbMethod);
                    insertPayment.Parameters.AddWithValue("@Amount", order.Total);
                    insertPayment.Parameters.AddWithValue("@Received", amountReceived);
                    insertPayment.Parameters.AddWithValue("@PaidAt", paidAt);
                    insertPayment.Parameters.AddWithValue("@EmpId", empId);
                    insertPayment.ExecuteNonQuery();
                }

                // 4. Tạo hóa đơn (Invoice) nếu chưa có
                using (var findInvoice = new SqlCommand("SELECT TOP 1 Code FROM Invoice WHERE OrderId = @OrderId", conn, tx))
                {
                    findInvoice.Parameters.AddWithValue("@OrderId", orderId);
                    object? existingInv = findInvoice.ExecuteScalar();
                    if (existingInv != null && existingInv != DBNull.Value)
                    {
                        invoiceCode = existingInv.ToString() ?? string.Empty;
                    }
                    else
                    {
                        invoiceCode = NextInvoiceCode(conn, tx, order.Code);
                        using var insertInvoice = new SqlCommand(@"
                            INSERT INTO Invoice (Code, OrderId, IssuedAt)
                            VALUES (@Code, @OrderId, @IssuedAt)", conn, tx);
                        insertInvoice.Parameters.AddWithValue("@Code", invoiceCode);
                        insertInvoice.Parameters.AddWithValue("@OrderId", orderId);
                        insertInvoice.Parameters.AddWithValue("@IssuedAt", paidAt);
                        insertInvoice.ExecuteNonQuery();
                    }
                }

                // 5. Tăng lượt sử dụng Voucher nếu có áp dụng
                if (voucherId.HasValue)
                {
                    using var updateVoucher = new SqlCommand(
                        "UPDATE Voucher SET UsedCount = UsedCount + 1 WHERE VoucherId = @VoucherId",
                        conn, tx);
                    updateVoucher.Parameters.AddWithValue("@VoucherId", voucherId.Value);
                    updateVoucher.ExecuteNonQuery();
                }

                // 6. Trả trạng thái bàn về Available nếu là đơn tại bàn
                if (tableId.HasValue)
                {
                    using var updateTable = new SqlCommand(
                        "UPDATE DiningTable SET Status = 'Available' WHERE TableId = @TableId",
                        conn, tx);
                    updateTable.Parameters.AddWithValue("@TableId", tableId.Value);
                    updateTable.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<PaymentRecord> GetPayments(DateTime fromDate, DateTime toDate)
        {
            const string sql = @"
                SELECT p.PaymentId, p.OrderId, o.Code AS OrderCode, p.Method,
                       p.Amount, ISNULL(p.AmountReceived, p.Amount) AS AmountReceived,
                       p.PaidAt, p.EmployeeId, e.FullName AS CashierName
                FROM Payment p
                INNER JOIN SaleOrder o ON p.OrderId = o.OrderId
                INNER JOIN Employee e ON p.EmployeeId = e.EmployeeId
                WHERE p.PaidAt >= @From AND p.PaidAt < @To
                ORDER BY p.PaidAt DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@From", fromDate.Date),
                new SqlParameter("@To", toDate.Date.AddDays(1))
            });

            var list = new List<PaymentRecord>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new PaymentRecord
                {
                    PaymentId = Convert.ToInt32(r["PaymentId"]),
                    OrderId = Convert.ToInt32(r["OrderId"]),
                    OrderCode = r["OrderCode"]?.ToString() ?? string.Empty,
                    Method = r["Method"]?.ToString() ?? "Cash",
                    Amount = Convert.ToDecimal(r["Amount"]),
                    AmountReceived = Convert.ToDecimal(r["AmountReceived"]),
                    PaidAt = Convert.ToDateTime(r["PaidAt"]),
                    EmployeeId = Convert.ToInt32(r["EmployeeId"]),
                    CashierName = r["CashierName"]?.ToString() ?? string.Empty
                });
            }
            return list;
        }
    }
}
