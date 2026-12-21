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
            ConfigureProfile();
            LoadData();
        }

        private void UpdateSaveState()
        {
            btnSave.Enabled = _employeeId > 0 && (txtFullName.Text != fullName ||
                txtEmail.Text != email || txtPhone.Text != phone);
            btnSave.NormalBackColor = btnSave.Enabled ? UIHelper.PrimaryCoffee : Color.FromArgb(196, 181, 170);
        }

        // ── Nạp dữ liệu vào form ────────────────────────────────────────
        private void LoadData()
        {
            try
            {
                EmployeeAccount? emp = _accountBll.GetCurrentProfile(out string shiftSummary);
                tenure.Text = emp?.HireDate is DateTime hired && hired <= DateTime.Today
                    ? ((DateTime.Today - hired.Date).TotalDays / 365.2425).ToString("0.0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " năm"
                    : "—";
                bool active = emp?.IsActive == true;
                lblStatus.Text = emp == null ? "Chưa rõ trạng thái" : active ? "● Đang làm việc" : "● Tạm khóa";
                lblStatus.BackColor = emp == null ? UIHelper.BadgeGrayBg : active ? UIHelper.BadgeGreenBg : UIHelper.BadgeRedBg;
                lblStatus.ForeColor = emp == null ? UIHelper.TextMuted : active ? UIHelper.BadgeGreenText : UIHelper.BadgeRedText;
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
            lblEmployeeId.Text = employeeCode;
            lblJoinDate.Text = joinDate;

            txtFullName.Text  = fullName;
            txtUsername.Text  = username;
            txtRole.Text      = role;
            txtPhone.Text     = phone;
            txtEmail.Text     = email;
            txtShift.Text     = shift;
            UpdateSaveState();
            camera.Enabled = _employeeId > 0;
            if (_employeeId <= 0) return;
            LoadAvatar();
            monthly.Text = "—";
            try { monthly.Text = _accountBll.CountMonthlyShifts(_employeeId).ToString(); }
            catch (Microsoft.Data.SqlClient.SqlException ex) { System.Diagnostics.Debug.WriteLine(ex); }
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

            UpdateSaveState();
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
