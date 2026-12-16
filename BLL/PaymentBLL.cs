using System;
using System.Collections.Generic;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.BLL
{
    public class PaymentBLL
    {
        private readonly PaymentDAL _paymentDal = new();

        public static string MapMethodToDb(string displayMethod) => displayMethod.Trim() switch
        {
            "Chuyển khoản" => "Transfer",
            "Thẻ POS" => "Card",
            _ => "Cash"
        };

        public static bool CalculateChange(
            decimal totalDue,
            decimal amountReceived,
            bool isCash,
            bool nonCashConfirmed,
            string methodDisplay,
            out decimal changeAmount,
            out decimal missingAmount,
            out bool canConfirm,
            out string statusText)
        {
            changeAmount = 0;
            missingAmount = 0;

            if (!isCash)
            {
                canConfirm = totalDue > 0 && nonCashConfirmed;
                statusText = $"Thanh toán qua {methodDisplay}: {Invoice.Money(totalDue)}";
                return canConfirm;
            }

            if (amountReceived < 0)
            {
                canConfirm = false;
                statusText = "Nhập số tiền bằng chữ số.";
                return false;
            }

            if (amountReceived < totalDue)
            {
                missingAmount = totalDue - amountReceived;
                canConfirm = false;
                statusText = $"Còn thiếu     {Invoice.Money(missingAmount)}";
                return false;
            }

            changeAmount = amountReceived - totalDue;
            canConfirm = totalDue > 0;
            statusText = $"Tiền thừa trả khách     {Invoice.Money(changeAmount)}";
            return canConfirm;
        }

        internal bool CompletePayment(
            Order order,
            string? tableCode,
            string tableDisplay,
            string methodDisplay,
            decimal amountReceived,
            string cashierName,
            out Invoice? invoice,
            out string errorMessage)
        {
            invoice = null;
            errorMessage = string.Empty;

            if (order.Lines.Length == 0 || order.Total <= 0)
            {
                errorMessage = "Đơn hàng chưa có món hoặc tổng tiền không hợp lệ.";
                return false;
            }

            string dbMethod = MapMethodToDb(methodDisplay);
            if (dbMethod == "Cash" && amountReceived < order.Total)
            {
                errorMessage = "Số tiền khách đưa chưa đủ để thanh toán.";
                return false;
            }

            decimal normalizedReceived = dbMethod == "Cash" ? amountReceived : order.Total;

            try
            {
                _paymentDal.ProcessPayment(
                    order,
                    tableCode,
                    dbMethod,
                    normalizedReceived,
                    Session.EmployeeId,
                    out string invoiceCode,
                    out DateTime paidAt);

                string cashier = !string.IsNullOrWhiteSpace(Session.FullName)
                    ? Session.FullName
                    : cashierName;

                invoice = new Invoice(
                    invoiceCode,
                    order,
                    tableDisplay,
                    methodDisplay,
                    normalizedReceived,
                    paidAt,
                    cashier);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể lưu thanh toán và hóa đơn: " + ex.Message;
                return false;
            }
        }

        public List<PaymentRecord> GetPayments(DateTime fromDate, DateTime toDate)
        {
            return _paymentDal.GetPayments(fromDate, toDate);
        }
    }
}
