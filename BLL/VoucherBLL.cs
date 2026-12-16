using System;
using System.Collections.Generic;
using System.Linq;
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

        public List<Voucher> LoadVouchers()
        {
            return _voucherDAL.GetAll();
        }

        public Voucher? GetVoucherByCode(string voucherCode)
        {
            if (string.IsNullOrWhiteSpace(voucherCode)) return null;
            return _voucherDAL.GetByCode(voucherCode);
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

        public bool ApplyVoucher(
            string voucherCode,
            decimal subtotal,
            out Voucher? appliedVoucher,
            out decimal discountAmount,
            out string errorMessage)
        {
            appliedVoucher = null;
            discountAmount = 0;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(voucherCode))
                return true; // Xóa voucher khỏi đơn

            string code = voucherCode.Trim().ToUpperInvariant();
            Voucher? voucher;
            try
            {
                voucher = _voucherDAL.GetByCode(code);
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể kiểm tra voucher từ cơ sở dữ liệu: " + ex.Message;
                return false;
            }

            if (voucher == null)
            {
                errorMessage = $"Mã voucher '{code}' không tồn tại.";
                return false;
            }

            if (!voucher.IsActive)
            {
                errorMessage = $"Mã voucher '{code}' hiện đang tạm dừng.";
                return false;
            }

            DateTime now = DateTime.Now;
            if (now < voucher.StartDate)
            {
                errorMessage = $"Mã voucher '{code}' chưa đến thời gian áp dụng (bắt đầu {voucher.StartDate:dd/MM/yyyy}).";
                return false;
            }

            if (now > voucher.EndDate)
            {
                errorMessage = $"Mã voucher '{code}' đã hết hạn sử dụng.";
                return false;
            }

            if (voucher.TotalUsage > 0 && voucher.UsedCount >= voucher.TotalUsage)
            {
                errorMessage = $"Mã voucher '{code}' đã hết lượt phát hành.";
                return false;
            }

            if (subtotal < voucher.MinOrder)
            {
                errorMessage = $"Đơn hàng tối thiểu {voucher.MinOrder:N0} đ để áp dụng mã '{code}'.";
                return false;
            }

            discountAmount = CalculateDiscount(voucher, subtotal);
            appliedVoucher = voucher;
            return true;
        }

        public static decimal CalculateDiscount(Voucher voucher, decimal subtotal)
        {
            if (subtotal <= 0) return 0;

            decimal discount;
            if (voucher.DiscountType.Equals("PhanTram", StringComparison.OrdinalIgnoreCase) ||
                voucher.DiscountType.Equals("Percent", StringComparison.OrdinalIgnoreCase))
            {
                discount = Math.Round(subtotal * (voucher.DiscountValue / 100m), 0, MidpointRounding.AwayFromZero);
                if (voucher.MaxDiscount > 0)
                    discount = Math.Min(discount, voucher.MaxDiscount);
            }
            else
            {
                discount = voucher.DiscountValue;
            }

            return Math.Clamp(discount, 0, subtotal);
        }
    }
}
