using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;

namespace DoAnLapTrinhTrucQuan
{
    public partial class dlgForgotPassword : Form
    {
        private readonly AccountBLL _accountBll = new();
        private int _resetEmployeeId = 0;
        private bool _isStep2 = false;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public dlgForgotPassword()
        {
            InitializeComponent();
            ShowStep1();

            // Allow dragging the borderless form via pnlMain
            pnlMain.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 2, 0);
                }
            };
        }

        private void ShowStep1()
        {
            _isStep2 = false;
            stepOne.Visible = true;
            stepTwo.Visible = false;
        }

        private void ShowStep2()
        {
            _isStep2 = true;
            stepOne.Visible = false;
            stepTwo.Visible = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSendOTP_Click(object sender, EventArgs e)
        {
            string username = txtFPUsername.Text.Trim();
            string contact = txtFPContact.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFPUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại hoặc email.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFPContact.Focus();
                return;
            }

            if (!_accountBll.RequestPasswordResetOtp(username, contact, out int employeeId, out string generatedOtp, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _resetEmployeeId = employeeId;
            MessageBox.Show($"Mã OTP xác thực của bạn là: {generatedOtp}\n(Hiệu lực trong 5 phút)",
                "Mã OTP khôi phục mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using (dlgOTP formOTP = new dlgOTP(_resetEmployeeId, username, contact))
            {
                DialogResult result;
                Opacity = 0.62;
                try
                {
                    result = formOTP.ShowDialog(this);
                }
                finally
                {
                    Opacity = 1;
                }

                if (result == DialogResult.OK)
                {
                    ShowStep2();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowStep1();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (!_accountBll.ResetPassword(_resetEmployeeId, newPassword, confirmPassword, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Đặt lại mật khẩu thành công! Vui lòng đăng nhập lại bằng mật khẩu mới.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnToggleNewPwd_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.PasswordChar == '\0')
            {
                txtNewPassword.PasswordChar = '•';
            }
            else
            {
                txtNewPassword.PasswordChar = '\0';
            }
        }

        private void btnToggleConfirmPwd_Click(object sender, EventArgs e)
        {
            if (txtConfirmPassword.PasswordChar == '\0')
            {
                txtConfirmPassword.PasswordChar = '•';
            }
            else
            {
                txtConfirmPassword.PasswordChar = '\0';
            }
        }
    }
}
