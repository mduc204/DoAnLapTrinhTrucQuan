using System.Net.Mail;
using System.Security.Cryptography;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.BLL;

// One instance belongs to one recovery dialog. The UI never receives the generated code.
internal sealed class PasswordReset
{
    private const int Minutes = 5, Cooldown = 60, Limit = 5;
    private const string Invalid = "Mã đã hết hạn hoặc không còn hiệu lực. Vui lòng yêu cầu mã mới.";
    private readonly Func<string, string, int, Task> send;
    private EmployeeAccount? account;
    private int otpId;
    private long started;
    private bool verified;

    internal PasswordReset() : this(GmailOtp.SendAsync) { }
    internal PasswordReset(Func<string, string, int, Task> send) => this.send = send;

    private int Elapsed => (int)((Environment.TickCount64 - started) / 1000);
    internal int SecondsLeft => otpId == 0 ? 0 : Math.Max(0, Minutes * 60 - Elapsed);
    internal int ResendIn => account == null ? 0 : Math.Max(0, Cooldown - Elapsed);

    internal Task<string?> RequestAsync(string username, string email) => Task.Run(async () =>
    {
        if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
            return "Vui lòng nhập địa chỉ email hợp lệ.";
        try
        {
            var employee = new AccountDAL().GetByUsername(username);
            if (employee == null || !employee.IsActive ||
                !string.Equals(employee.Email, email, StringComparison.OrdinalIgnoreCase))
                return "Vui lòng kiểm tra tên đăng nhập và email đã đăng ký hoặc liên hệ quản lý.";

            string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
            string hash = PasswordHelper.HashPassword(code);
            long start = Environment.TickCount64;
            int id = PasswordResetDAL.Reserve(employee, hash, Cooldown, Minutes);
            if (id < 0) return "Vui lòng đợi đủ 60 giây kể từ lần yêu cầu gần nhất.";
            if (id == 0) return "Thông tin tài khoản đã thay đổi. Vui lòng thử lại.";
            verified = false;
            account = employee;
            started = start;
            otpId = 0;
            try
            {
                await send(employee.Email, code, Minutes);
                otpId = id;
                return null;
            }
            catch (Exception ex) when (ex is SmtpException or OperationCanceledException or InvalidOperationException or IOException or FormatException)
            {
                PasswordResetDAL.Cancel(id);
                return ex is InvalidOperationException
                    ? "Chưa cấu hình Gmail gửi OTP. Vui lòng liên hệ quản lý."
                    : "Gửi email thất bại. Kiểm tra kết nối và cấu hình Gmail, sau đó thử lại.";
            }
        }
        catch (SqlException) { return "Không thể tạo mã. Vui lòng kiểm tra kết nối cơ sở dữ liệu."; }
    });

    internal Task<string?> VerifyAsync(string code) => Task.Run(() =>
    {
        if (code.Length != 6 || !code.All(char.IsAsciiDigit)) return "Vui lòng nhập đủ 6 chữ số.";
        if (SecondsLeft == 0 || verified) return Invalid;
        try
        {
            string? hash = PasswordResetDAL.ReadHash(otpId, Limit);
            if (hash == null) { otpId = 0; return Invalid; }
            bool correct = PasswordHelper.VerifyPassword(code, hash);
            int? count = PasswordResetDAL.RecordAttempt(otpId, correct, Limit);
            if (count == null) { otpId = 0; return Invalid; }
            if (correct)
            {
                verified = true;
                return null;
            }
            if (count < Limit) return $"Mã không chính xác. Còn {Limit - count} lần thử.";
            otpId = 0;
            return "Đã nhập sai 5 lần. Vui lòng yêu cầu mã mới.";
        }
        catch (SqlException) { return "Không thể xác thực mã. Vui lòng thử lại."; }
    });

    internal Task<string?> CompleteAsync(string password, string confirmation) => Task.Run(() =>
    {
        if (!verified || account == null || SecondsLeft == 0) return Invalid;
        if (!AccountBLL.ValidateNewPassword(password, confirmation, false, out string error)) return error;
        try
        {
            bool changed = PasswordResetDAL.Complete(account, otpId, PasswordHelper.HashPassword(password));
            verified = false;
            otpId = 0;
            return changed ? null : Invalid;
        }
        catch (SqlException) { return "Không thể cập nhật mật khẩu. Vui lòng thử lại."; }
    });
}
