using System.Text.RegularExpressions;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucPersonalInfo : UserControl
    {
        private readonly AccountBLL _accountBll = new();
        private int _employeeId;
        private string fullName = string.Empty;
        private string username = string.Empty;
        private string role = string.Empty;
        private string phone = string.Empty;
        private string email = string.Empty;
        private string shift = string.Empty;
        private string employeeCode = string.Empty;
        private string joinDate = string.Empty;

        public string DisplayName => fullName;

        public event Action<string, string>? ProfileUpdated; // (fullName, email)

        public ucPersonalInfo()
        {
            InitializeComponent();
            BackColor = UIHelper.BgMain;
            Padding = new Padding(16);
            pnlRight.BackColor = UIHelper.CardWhite;
            lblPageTitle.Font = UIHelper.FontTitleLarge;
            lblPageTitle.Text = "Thông tin cá nhân";
            lblPageTitle.ForeColor = UIHelper.TextMain;
            lblPageSubtitle.ForeColor = UIHelper.TextMuted;
            btnSave.Text = "Lưu thay đổi";
            btnChangePassword.Text = "Đổi mật khẩu";
            SalesStyle.ActionButton(btnSave, true);
            SalesStyle.ActionButton(btnCancel);
            SalesStyle.ActionButton(btnChangePassword);
            pnlLeft.Paint += pnlLeft_Paint;
            picAvatar.Paint += picAvatar_Paint;
            picAvatar.Image = Properties.Resources.Background__1_;
            LoadData();
        }

        private void pnlLeft_Paint(object? sender, PaintEventArgs e)
        {
            using var header = new SolidBrush(Color.FromArgb(125, 91, 66));
            e.Graphics.FillRectangle(header, 0, 0, pnlLeft.Width, 110);
            using var pen = new Pen(Color.FromArgb(230, 224, 218));
            e.Graphics.DrawRectangle(pen, 0, 0, pnlLeft.Width - 1, pnlLeft.Height - 1);
        }

        private void picAvatar_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, picAvatar.Width - 1, picAvatar.Height - 1);
            e.Graphics.SetClip(path);
        }

        // ── Nạp dữ liệu vào form ────────────────────────────────────────
        private void LoadData()
        {
            try
            {
                EmployeeAccount? emp = _accountBll.GetCurrentProfile(out string shiftSummary);
                if (emp != null)
                {
                    _employeeId = emp.EmployeeId;
                    employeeCode = emp.Code;
                    fullName = emp.FullName;
                    username = emp.Username;
                    role = emp.RoleName;
                    phone = emp.Phone;
                    email = emp.Email;
                    shift = shiftSummary;
                    joinDate = emp.HireDate?.ToString("dd/MM/yyyy") ?? "—";
                    lblStatus.Text = emp.IsActive ? "● Đang làm việc" : "● Tạm khóa";
                }
                else
                {
                    _employeeId = Session.EmployeeId;
                    employeeCode = Session.EmployeeCode;
                    fullName = Session.FullName;
                    username = Session.Username;
                    role = Session.Role;
                    phone = Session.Phone;
                    email = Session.Email;
                    shift = shiftSummary;
                    joinDate = "—";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Không thể tải hồ sơ từ cơ sở dữ liệu: " + ex.Message, isError: true);
            }

            lblName.Text        = fullName;
            lblRole.Text        = role;
            lblEmployeeId.Text  = "Mã NV: " + employeeCode;
            lblJoinDate.Text    = "Ngày vào: " + joinDate;

            txtFullName.Text  = fullName;
            txtUsername.Text  = username;
            txtRole.Text      = role;
            txtPhone.Text     = phone;
            txtEmail.Text     = email;
            txtShift.Text     = shift;
        }

        // ── Lưu thay đổi ────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            string newName  = txtFullName.Text.Trim();
            string newPhone = txtPhone.Text.Trim();
            string newEmail = txtEmail.Text.Trim();

            if (!_accountBll.UpdateProfile(_employeeId, newName, newPhone, newEmail, out string errorMessage))
            {
                ShowMessage(errorMessage, isError: true);
                return;
            }

            fullName = newName;
            phone    = newPhone;
            email    = newEmail;

            lblName.Text     = fullName;
            txtFullName.Text = fullName;
            txtPhone.Text    = phone;
            txtEmail.Text    = email;

            ProfileUpdated?.Invoke(fullName, email);
            ShowMessage("✓ Thông tin đã được lưu thành công.", isError: false);
        }

        // ── Hủy bỏ ──────────────────────────────────────────────────────
        private void btnCancel_Click(object sender, EventArgs e)
        {
            LoadData();
            lblMessage.Text = string.Empty;
        }

        // ── Đổi mật khẩu ────────────────────────────────────────────────
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using var dlg = new dlgChangePassword();
            dlg.ShowDialog(this.FindForm());
        }

        // ── Hiện thông báo ───────────────────────────────────────────────
        private void ShowMessage(string text, bool isError)
        {
            lblMessage.Text      = text;
            lblMessage.ForeColor = isError
                ? Color.Firebrick
                : Color.FromArgb(46, 125, 50);
        }

        private static bool IsValidEmail(string s) =>
            Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
