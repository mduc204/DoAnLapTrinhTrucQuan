using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;

namespace DoAnLapTrinhTrucQuan
{
    public partial class dlgForgotPassword : Form
    {
        private PasswordReset reset = new();
        private bool busy;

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
            reset = new PasswordReset();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
            AcceptButton = btnSendOTP;
            stepOne.Visible = true;
            stepTwo.Visible = false;
        }

        private void ShowStep2()
        {
            AcceptButton = btnChangePassword;
            stepOne.Visible = false;
            stepTwo.Visible = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }

        private async void btnSendOTP_Click(object sender, EventArgs e)
        {
            if (busy) return;
            string username = txtFPUsername.Text.Trim();
            string email = txtFPContact.Text.Trim();
            if (username.Length == 0 || email.Length == 0)
            {
                MessageBox.Show(this, "Vui lòng nhập tên đăng nhập và email đã đăng ký.");
                return;
            }

            busy = true;
            stepOne.Enabled = false;
            string label = btnSendOTP.Text;
            btnSendOTP.Text = "Đang gửi…";
            string? error;
            try { error = await reset.RequestAsync(username, email); }
            finally
            {
                busy = false;
                stepOne.Enabled = true;
                btnSendOTP.Text = label;
            }
            if (error != null)
            {
                MessageBox.Show(this, error, "Gửi mã OTP");
                return;
            }

            using var otp = new dlgOTP(reset, username, email);
            if (otp.ShowDialog(this) == DialogResult.OK)
            {
                ShowStep2();
                txtNewPassword.Focus();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ShowStep1();
        }

        private async void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (busy) return;
            busy = true;
            stepTwo.Enabled = false;
            string? error;
            try { error = await reset.CompleteAsync(txtNewPassword.Text.Trim(), txtConfirmPassword.Text.Trim()); }
            finally
            {
                busy = false;
                stepTwo.Enabled = true;
            }
            if (error != null)
            {
                MessageBox.Show(this, error, "Đặt lại mật khẩu");
                if (reset.SecondsLeft == 0) ShowStep1();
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
