using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.BLL;

internal sealed class InvoiceBLL
{
    private readonly InvoiceDAL _invoiceDal = new();

    internal IReadOnlyList<Invoice> LoadInvoices(DateTime fromDate, DateTime toDate)
    {
        if (fromDate.Date > toDate.Date)
            throw new ArgumentException("Ngày kết thúc phải từ ngày bắt đầu trở đi.", nameof(toDate));
        return _invoiceDal.GetInvoices(fromDate, toDate);
    }

    internal Invoice? GetInvoiceByCode(string invoiceCode)
    {
        if (string.IsNullOrWhiteSpace(invoiceCode))
            return null;
        return _invoiceDal.GetByCode(invoiceCode);
    }
}

internal sealed class PaymentBLL
{
    private readonly PaymentDAL _paymentDal = new();

    internal static decimal CalculateChange(decimal amountDue, decimal amountReceived)
    {
        if (amountDue < 0 || amountReceived < 0)
            return 0;
        return Math.Max(0, amountReceived - amountDue);
    }

    internal bool CompletePayment(Order order, string? tableCode, string paymentMethod,
        decimal amountReceived, out PaymentRecord? payment, out string errorMessage)
    {
        payment = null;
        errorMessage = string.Empty;
        if (order.Total <= 0)
        {
            errorMessage = "Tổng thanh toán phải lớn hơn 0.";
            return false;
        }
        if (amountReceived < order.Total)
        {
            errorMessage = "Số tiền khách đưa chưa đủ thanh toán.";
            return false;
        }

        string databaseMethod = paymentMethod switch
        {
            "Tiền mặt" => "Cash",
            "Chuyển khoản" => "Transfer",
            "Thẻ POS" => "Card",
            _ => string.Empty
        };
        if (databaseMethod.Length == 0)
        {
            errorMessage = "Phương thức thanh toán không hợp lệ.";
            return false;
        }

        try
        {
            payment = _paymentDal.ProcessPayment(order, tableCode, databaseMethod, amountReceived);
            return true;
        }
        catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException or InvalidOperationException)
        {
            errorMessage = "Không thể hoàn tất thanh toán: " + DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex);
            return false;
        }
    }
}
