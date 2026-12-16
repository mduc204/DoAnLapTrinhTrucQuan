using System;

namespace DoAnLapTrinhTrucQuan.Models
{
    public class PaymentRecord
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string Method { get; set; } = "Cash";
        public decimal Amount { get; set; }
        public decimal AmountReceived { get; set; }
        public decimal ChangeAmount => Math.Max(0, AmountReceived - Amount);
        public DateTime PaidAt { get; set; }
        public int EmployeeId { get; set; }
        public string CashierName { get; set; } = string.Empty;
    }
}
