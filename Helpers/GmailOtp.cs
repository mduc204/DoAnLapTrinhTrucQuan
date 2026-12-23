using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace DoAnLapTrinhTrucQuan.Helpers;

internal static class GmailOtp
{
    internal static async Task SendAsync(string recipient, string code, int minutes)
    {
        var (from, password) = ReadSettings();

        using var mail = new MailMessage
        {
            From = new MailAddress(from.Address, "Mộc Cafe"),
            Subject = "Mộc Cafe · Mã đặt lại mật khẩu",
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true,
            Body = $"""
                <div style="max-width:480px;margin:auto;padding:28px;background:#fff8ee;color:#553722;font-family:Arial,sans-serif">
                  <h2>Mộc Cafe</h2>
                  <p>Nhập mã sau vào ứng dụng để đặt lại mật khẩu. Mã có hiệu lực trong {minutes} phút.</p>
                  <p style="background:white;padding:20px;text-align:center;font-size:30px;letter-spacing:6px"><b>{code}</b></p>
                  <p>Không chia sẻ mã này với bất kỳ ai. Nếu bạn không yêu cầu đặt lại mật khẩu, hãy bỏ qua email này.</p>
                </div>
                """
        };
        mail.To.Add(new MailAddress(recipient));
        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(from.Address, password),
            DeliveryMethod = SmtpDeliveryMethod.Network
        };
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
        await smtp.SendMailAsync(mail, timeout.Token).ConfigureAwait(false);
    }

    private static (MailAddress From, string Password) ReadSettings()
    {
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MocCafe", "gmail.dat");
        try
        {
            byte[] data = ProtectedData.Unprotect(File.ReadAllBytes(path), null, DataProtectionScope.CurrentUser);
            try
            {
                string[] values = Encoding.UTF8.GetString(data).Split('\n');
                if (values.Length == 2 && MailAddress.TryCreate(values[0], out var address) && values[1].Length == 16)
                    return (address, values[1]);
            }
            finally { CryptographicOperations.ZeroMemory(data); }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            throw new InvalidOperationException("Không đọc được cấu hình Gmail.", ex);
        }
        throw new InvalidOperationException("Cấu hình Gmail không hợp lệ.");
    }
}
