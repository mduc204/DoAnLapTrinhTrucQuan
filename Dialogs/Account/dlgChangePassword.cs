using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    /// <summary>
    /// Form dialog "Đổi mật khẩu tài khoản".
    /// Closes with DialogResult.OK on success.
    /// </summary>
    public partial class dlgChangePassword : Form
    {
        private readonly AccountBLL _accountBll = new();

        public dlgChangePassword()
        {
            InitializeComponent();
            btnConfirmChange.Left = ClientSize.Width - btnConfirmChange.Width - 20;
            SalesStyle.DialogActions(lblTitle, btnCancelChange, btnConfirmChange, 220);
        }

        // ── Toggle eye icons ─────────────────────────────────────────────
        private void ToggleEye(TextBox txt, Button btn)
        {
            txt.UseSystemPasswordChar = !txt.UseSystemPasswordChar;
            btn.Text = txt.UseSystemPasswordChar ? "\uE7B3" : "\uED1A";
            btn.AccessibleName = txt.UseSystemPasswordChar ? "Hiện mật khẩu" : "Ẩn mật khẩu";
        }

        private void btnEye1_Click(object sender, EventArgs e) => ToggleEye(txtCurrentPassword, btnEye1);
        private void btnEye2_Click(object sender, EventArgs e) => ToggleEye(txtNewPassword, btnEye2);
        private void btnEye3_Click(object sender, EventArgs e) => ToggleEye(txtConfirmPassword, btnEye3);

        // ── Live confirm match check ─────────────────────────────────────
        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            bool match = txtConfirmPassword.Text.Length > 0 &&
                         txtConfirmPassword.Text == txtNewPassword.Text;
            lblMatchMessage.Visible   = match;
        }

        private void lnkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var dialog = new dlgForgotPassword();
            if (dialog.ShowDialog(this) == DialogResult.OK)
                DialogResult = DialogResult.OK;
        }

        // ── Hủy bỏ ──────────────────────────────────────────────────────
        private void btnCancelChange_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // ── Xác nhận đổi mật khẩu ───────────────────────────────────────
        private void btnConfirmChange_Click(object sender, EventArgs e)
        {
            lblErrorCurrent.Visible = false;
            lblErrorNew.Visible     = false;
            lblErrorConfirm.Visible = false;

            if (_accountBll.ChangePassword(
                Session.EmployeeId,
                txtCurrentPassword.Text,
                txtNewPassword.Text,
                txtConfirmPassword.Text,
                out int errorField,
                out string errorMessage))
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            switch (errorField)
            {
                case 1:
                    lblErrorCurrent.Text = errorMessage;
                    lblErrorCurrent.Visible = true;
                    break;
                case 2:
                    lblErrorNew.Text = errorMessage;
                    lblErrorNew.Visible = true;
                    break;
                case 3:
                    lblErrorConfirm.Text = errorMessage;
                    lblErrorConfirm.Visible = true;
                    break;
                default:
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
    }
}
