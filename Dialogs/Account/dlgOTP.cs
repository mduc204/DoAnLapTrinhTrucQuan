using System;
using System.Linq;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;

namespace DoAnLapTrinhTrucQuan
{
    public partial class dlgOTP : Form
    {
        private readonly PasswordReset reset;
        private readonly string username;
        private readonly string email;
        private readonly System.Windows.Forms.Timer timer = new() { Interval = 500 };
        private readonly TextBox[] otpBoxes;
        private bool busy;

        public dlgOTP() : this(new PasswordReset(), "", "") { }

        internal dlgOTP(PasswordReset reset, string username, string email)
        {
            InitializeComponent();
            this.reset = reset;
            this.username = username;
            this.email = email;
            otpBoxes = [otpBox0, otpBox1, otpBox2, otpBox3, otpBox4, otpBox5];
            int at = email.IndexOf('@');
            if (at > 0)
                lblOTPSubtitle.Text = $"Mã gồm 6 số đã được gửi đến {email[0]}***{email[at..]}";
            CancelButton = btnCancel;
            AcceptButton = btnConfirm;
            timer.Tick += (_, _) => UpdateCountdown();
            Disposed += (_, _) => timer.Dispose();
            UpdateCountdown();
            timer.Start();
            Shown += (_, _) => otpBox0.Focus();
        }

        private void UpdateCountdown()
        {
            int left = reset.SecondsLeft;
            int wait = reset.ResendIn;
            lblCountdown.Text = left == 0 ? "Mã không còn hiệu lực" :
                $"Mã hết hạn sau {left / 60:D2}:{left % 60:D2}";
            btnConfirm.Enabled = !busy && left > 0;
            lnkResend.Enabled = !busy && wait == 0;
            lnkResend.Text = wait == 0 ? "Gửi lại mã" : $"Gửi lại sau {wait}s";
        }

        private void OtpBox_TextChanged(object sender, EventArgs e)
        {
            var box = (System.Windows.Forms.TextBox)sender;
            int index = Array.IndexOf(otpBoxes, box);

            if (box.Text.Length > 1)
            {
                box.Text = box.Text.Substring(0, 1);
                box.SelectionStart = 1;
            }

            if (box.Text.Length == 1 && !char.IsAsciiDigit(box.Text[0]))
            {
                box.Clear();
                return;
            }

            if (box.Text.Length == 1 && index < 5)
            {
                otpBoxes[index + 1].Focus();
            }
        }

        private void OtpBox_KeyDown(object sender, KeyEventArgs e)
        {
            var box = (System.Windows.Forms.TextBox)sender;
            int index = Array.IndexOf(otpBoxes, box);

            if (e.KeyCode == Keys.Back && box.Text.Length == 0 && index > 0)
            {
                otpBoxes[index - 1].Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;

        private void SetBusy(bool value)
        {
            busy = value;
            btnCancel.Enabled = !value;
            foreach (var box in otpBoxes) box.Enabled = !value;
            UpdateCountdown();
        }

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (busy) return;
            SetBusy(true);
            string? error;
            try { error = await reset.VerifyAsync(string.Concat(otpBoxes.Select(t => t.Text))); }
            finally { SetBusy(false); }
            if (error == null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            MessageBox.Show(this, error, "Xác thực OTP");
            ClearBoxes();
        }

        private async void lnkResend_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (busy || reset.ResendIn > 0) return;
            SetBusy(true);
            string confirmLabel = btnConfirm.Text;
            btnConfirm.Text = "Đang gửi…";
            string? error;
            try { error = await reset.RequestAsync(username, email); }
            finally
            {
                btnConfirm.Text = confirmLabel;
                SetBusy(false);
            }
            MessageBox.Show(this, error ?? "Đã gửi mã mới đến email đã đăng ký.", "Gửi lại mã");
            ClearBoxes();
        }

        private void ClearBoxes()
        {
            foreach (var box in otpBoxes) box.Clear();
            otpBox0.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (busy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            if (!e.Cancel) timer.Stop();
        }
    }
}
