using System;

namespace DoAnLapTrinhTrucQuan.Models.Account
{
    public class PasswordResetOtp
    {
        public int OtpId { get; set; }
        public int EmployeeId { get; set; }
        public string OtpCode { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public int AttemptCount { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
