using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Models.Catalog;

namespace DoAnLapTrinhTrucQuan.BLL
{
    /// <summary>
    /// Business Logic Layer cho Quản lý Voucher / Khuyến mãi (VoucherBLL)
    /// </summary>
    public class VoucherBLL
    {
        private readonly VoucherDAL _voucherDAL;

        public VoucherBLL()
        {
            _voucherDAL = new VoucherDAL();
        }

        public DataTable GetMonthlyUsage(DateTime month)
        {
            var start = new DateTime(month.Year, month.Month, 1);
            return _voucherDAL.GetUsage(start, start.AddMonths(1));
        }

        public List<Voucher> LoadVouchers()
        {
            return _voucherDAL.GetAll();
        }

        public Voucher? GetVoucherByCode(string voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode)) return null;
            return _voucherDAL.GetByCode(voucherCode.Trim());
        }

        public bool ApplyVoucher(string code, decimal subtotal, bool takeaway, out decimal discount, out string errorMessage)
        {
            discount = 0;
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(code))
            {
                errorMessage = "Vui lòng nhập mã voucher.";
                return false;
            }
            if (subtotal <= 0)
            {
                errorMessage = "Đơn hàng chưa có món để áp dụng voucher.";
                return false;
            }

            try
            {
                var voucher = _voucherDAL.GetByCode(code.Trim().ToUpperInvariant());
                if (voucher is null)
                {
                    errorMessage = "Mã voucher không tồn tại.";
                    return false;
                }
                discount = CalculateDiscount(voucher, subtotal, takeaway);
                return true;
            }
            catch (InvalidOperationException ex)
            {
                errorMessage = ex.Message;
                return false;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                errorMessage = "Không thể kết nối cơ sở dữ liệu voucher: " + ex.Message;
                return false;
            }
        }

        public static decimal CalculateDiscount(Voucher voucher, decimal subtotal, bool takeaway)
        {
            DateTime now = DateTime.Now;
            string scope = takeaway ? "Mang về" : "Tại quán";
            if (!voucher.IsActive || now < voucher.StartDate || now > voucher.EndDate
                || (voucher.TotalUsage > 0 && voucher.UsedCount >= voucher.TotalUsage))
                throw new InvalidOperationException("Voucher chưa có hiệu lực, đã hết hạn hoặc hết lượt sử dụng.");
            if (subtotal < voucher.MinOrder)
                throw new InvalidOperationException($"Đơn hàng tối thiểu {voucher.MinOrder:N0} đ để áp dụng voucher.");
            if (!string.Equals(voucher.Scope, "Tất cả", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(voucher.Scope, scope, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Voucher không áp dụng cho hình thức phục vụ này.");

            decimal amount = voucher.DiscountType == "TienMat"
                ? voucher.DiscountValue
                : subtotal * voucher.DiscountValue / 100m;
            if (voucher.DiscountType == "PhanTram" && voucher.MaxDiscount > 0)
                amount = Math.Min(amount, voucher.MaxDiscount);
            amount = Math.Round(amount, 0, MidpointRounding.AwayFromZero);
            if (amount <= 0 || amount >= subtotal)
                throw new InvalidOperationException("Số tiền giảm phải nhỏ hơn tổng tiền hàng.");
            return amount;
        }

        public bool SaveVoucher(Voucher voucher, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(voucher.VoucherCode))
            {
                errorMessage = "Mã voucher không được để trống!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(voucher.ProgramName))
            {
                errorMessage = "Tên chương trình khuyến mãi không được để trống!";
                return false;
            }

            if (voucher.DiscountValue <= 0)
            {
                errorMessage = "Mức giảm giá phải lớn hơn 0!";
                return false;
            }

            if (voucher.EndDate < voucher.StartDate)
            {
                errorMessage = "Thời gian kết thúc phải sau thời gian bắt đầu!";
                return false;
            }

            var existing = _voucherDAL.GetByCode(voucher.VoucherCode);
            if (existing != null)
            {
                return _voucherDAL.Update(voucher);
            }
            else
            {
                return _voucherDAL.Insert(voucher);
            }
        }

        public bool ToggleVoucherStatus(string voucherCode)
        {
            var voucher = _voucherDAL.GetByCode(voucherCode);
            if (voucher == null) return false;

            if (voucher.Status == "Tạm dừng")
            {
                voucher.Status = "Đang hiệu lực";
                voucher.IsActive = true;
            }
            else
            {
                voucher.Status = "Tạm dừng";
                voucher.IsActive = false;
            }

            return _voucherDAL.Update(voucher);
        }

        public bool DeleteVoucher(string voucherCode)
        {
            return _voucherDAL.Delete(voucherCode);
        }
    }
}
