using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Catalog;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class VoucherDAL
    {
        public DataTable GetUsage(DateTime start, DateTime end)
        {
            return DbHelper.ExecuteQuery("""
                SELECT o.PaidAt, o.Code AS OrderCode, v.Code AS VoucherCode, o.DiscountAmount
                FROM dbo.SaleOrder o
                JOIN dbo.Voucher v ON v.VoucherId = o.VoucherId
                WHERE o.Status = 'Paid' AND o.PaidAt >= @start AND o.PaidAt < @end
                ORDER BY o.PaidAt DESC, o.OrderId DESC
                """, [new SqlParameter("@start", start), new SqlParameter("@end", end)]);
        }

        private static string ComputeStatus(bool isActive, int totalUsage, int usedCount, DateTime startDate, DateTime endDate)
        {
            if (!isActive) return "Tạm dừng";
            if (totalUsage > 0 && usedCount >= totalUsage) return "Hết lượt";
            DateTime now = DateTime.Now;
            if (now > endDate) return "Hết hạn";
            if (now < startDate) return "Sắp diễn ra";
            return "Đang hiệu lực";
        }

        internal static Voucher MapVoucher(DataRow r)
        {
            string dbType = r["DiscountType"]?.ToString() ?? "Percent";
            string discountType = dbType.Equals("Amount", StringComparison.OrdinalIgnoreCase) ? "TienMat" : "PhanTram";
            DateTime startDate = Convert.ToDateTime(r["StartDate"]);
            DateTime endDate = Convert.ToDateTime(r["EndDate"]);
            int totalUsage = r["UsageLimit"] == DBNull.Value ? 0 : Convert.ToInt32(r["UsageLimit"]);
            int usedCount = Convert.ToInt32(r["UsedCount"]);
            bool isActive = Convert.ToBoolean(r["IsActive"]);

            return new Voucher
            {
                VoucherCode = r["Code"]?.ToString() ?? string.Empty,
                ProgramName = r["Name"]?.ToString() ?? string.Empty,
                ScheduleText = $"{startDate:dd/MM HH:mm} - {endDate:dd/MM/yyyy HH:mm}",
                DiscountType = discountType,
                DiscountValue = Convert.ToDecimal(r["DiscountValue"]),
                MaxDiscount = r["MaxDiscount"] == DBNull.Value ? 0 : Convert.ToDecimal(r["MaxDiscount"]),
                MinOrder = Convert.ToDecimal(r["MinOrderAmount"]),
                Scope = r["Scope"] == DBNull.Value ? "Tất cả" : r["Scope"]?.ToString() ?? "Tất cả",
                StartDate = startDate,
                EndDate = endDate,
                TotalUsage = totalUsage,
                UsedCount = usedCount,
                LimitPerOrder = r["LimitPerOrder"] == DBNull.Value ? 1 : Convert.ToInt32(r["LimitPerOrder"]),
                Status = ComputeStatus(isActive, totalUsage, usedCount, startDate, endDate),
                IsActive = isActive,
                Note = r["Note"] == DBNull.Value ? string.Empty : r["Note"]?.ToString() ?? string.Empty
            };
        }

        public List<Voucher> GetAll()
        {
            const string sql = @"
                SELECT Code, Name, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount,
                       Scope, StartDate, EndDate, UsageLimit, UsedCount, LimitPerOrder, IsActive, Note
                FROM Voucher
                ORDER BY VoucherId DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql);
            var list = new List<Voucher>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapVoucher(row));
            }
            return list;
        }

        public Voucher? GetByCode(string voucherCode)
        {
            const string sql = @"
                SELECT Code, Name, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount,
                       Scope, StartDate, EndDate, UsageLimit, UsedCount, LimitPerOrder, IsActive, Note
                FROM Voucher
                WHERE Code = @Code";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[] { new SqlParameter("@Code", voucherCode) });
            return dt.Rows.Count > 0 ? MapVoucher(dt.Rows[0]) : null;
        }

        public bool Insert(Voucher voucher)
        {
            if (GetByCode(voucher.VoucherCode) != null) return false;

            string dbType = voucher.DiscountType == "TienMat" ? "Amount" : "Percent";
            const string sql = @"
                INSERT INTO Voucher
                    (Code, Name, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount,
                     Scope, StartDate, EndDate, UsageLimit, UsedCount, LimitPerOrder, IsActive, Note)
                VALUES
                    (@Code, @Name, @DiscountType, @DiscountValue, @MaxDiscount, @MinOrderAmount,
                     @Scope, @StartDate, @EndDate, @UsageLimit, @UsedCount, @LimitPerOrder, @IsActive, @Note)";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Code", voucher.VoucherCode),
                new SqlParameter("@Name", voucher.ProgramName),
                new SqlParameter("@DiscountType", dbType),
                new SqlParameter("@DiscountValue", voucher.DiscountValue),
                new SqlParameter("@MaxDiscount", voucher.MaxDiscount > 0 ? voucher.MaxDiscount : DBNull.Value),
                new SqlParameter("@MinOrderAmount", voucher.MinOrder),
                new SqlParameter("@Scope", string.IsNullOrWhiteSpace(voucher.Scope) ? "Tất cả" : voucher.Scope),
                new SqlParameter("@StartDate", voucher.StartDate),
                new SqlParameter("@EndDate", voucher.EndDate),
                new SqlParameter("@UsageLimit", voucher.TotalUsage > 0 ? voucher.TotalUsage : DBNull.Value),
                new SqlParameter("@UsedCount", voucher.UsedCount),
                new SqlParameter("@LimitPerOrder", voucher.LimitPerOrder > 0 ? voucher.LimitPerOrder : 1),
                new SqlParameter("@IsActive", voucher.IsActive),
                new SqlParameter("@Note", string.IsNullOrWhiteSpace(voucher.Note) ? DBNull.Value : voucher.Note)
            });
            return rows > 0;
        }

        public bool Update(Voucher voucher)
        {
            string dbType = voucher.DiscountType == "TienMat" ? "Amount" : "Percent";
            const string sql = @"
                UPDATE Voucher
                SET Name = @Name,
                    DiscountType = @DiscountType,
                    DiscountValue = @DiscountValue,
                    MaxDiscount = @MaxDiscount,
                    MinOrderAmount = @MinOrderAmount,
                    Scope = @Scope,
                    StartDate = @StartDate,
                    EndDate = @EndDate,
                    UsageLimit = @UsageLimit,
                    UsedCount = @UsedCount,
                    LimitPerOrder = @LimitPerOrder,
                    IsActive = @IsActive,
                    Note = @Note
                WHERE Code = @Code";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Code", voucher.VoucherCode),
                new SqlParameter("@Name", voucher.ProgramName),
                new SqlParameter("@DiscountType", dbType),
                new SqlParameter("@DiscountValue", voucher.DiscountValue),
                new SqlParameter("@MaxDiscount", voucher.MaxDiscount > 0 ? voucher.MaxDiscount : DBNull.Value),
                new SqlParameter("@MinOrderAmount", voucher.MinOrder),
                new SqlParameter("@Scope", string.IsNullOrWhiteSpace(voucher.Scope) ? "Tất cả" : voucher.Scope),
                new SqlParameter("@StartDate", voucher.StartDate),
                new SqlParameter("@EndDate", voucher.EndDate),
                new SqlParameter("@UsageLimit", voucher.TotalUsage > 0 ? voucher.TotalUsage : DBNull.Value),
                new SqlParameter("@UsedCount", voucher.UsedCount),
                new SqlParameter("@LimitPerOrder", voucher.LimitPerOrder > 0 ? voucher.LimitPerOrder : 1),
                new SqlParameter("@IsActive", voucher.IsActive),
                new SqlParameter("@Note", string.IsNullOrWhiteSpace(voucher.Note) ? DBNull.Value : voucher.Note)
            });
            return rows > 0;
        }

        public bool Delete(string voucherCode)
        {
            const string sql = "DELETE FROM Voucher WHERE Code = @Code";
            return DbHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@Code", voucherCode) }) > 0;
        }
    }
}
