namespace DoAnLapTrinhTrucQuan.Models;

internal sealed record PaymentRecord(
    int PaymentId,
    int OrderId,
    string InvoiceCode,
    string OrderCode,
    string Method,
    decimal Amount,
    decimal AmountReceived,
    decimal ChangeAmount,
    DateTime PaidAt,
    int EmployeeId,
    string CashierName);
