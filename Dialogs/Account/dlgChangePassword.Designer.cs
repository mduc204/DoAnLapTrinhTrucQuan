using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    partial class dlgChangePassword
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controls ─────────────────────────────────────────────────────
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Label lblInfoText;

        // Current password row
        private System.Windows.Forms.Panel pnlRowCurrent;
        private System.Windows.Forms.Label lblCurrentPwd;
        private System.Windows.Forms.LinkLabel lnkForgot;
        private RoundedPanel pnlCurrentInput;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Button btnEye1;
        private System.Windows.Forms.Label lblErrorCurrent;

        // New password row
        private System.Windows.Forms.Label lblNewPwd;
        private RoundedPanel pnlNewInput;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnEye2;
        private System.Windows.Forms.Label lblErrorNew;

        // Confirm row
        private System.Windows.Forms.Label lblConfirmPwd;
        private RoundedPanel pnlConfirmInput;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnEye3;
        private System.Windows.Forms.Label lblErrorConfirm;
        private System.Windows.Forms.Label lblMatchMessage;

        // Action buttons
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnCancelChange;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnConfirmChange;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new RoundedPanel();
            pnlCard.SuspendLayout();
            titleIcon = new Label();
            divider1 = new Panel();
            divider2 = new Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInfoText = new System.Windows.Forms.Label();
            this.pnlRowCurrent = new System.Windows.Forms.Panel();
            this.lblCurrentPwd = new System.Windows.Forms.Label();
            this.lnkForgot = new System.Windows.Forms.LinkLabel();
            this.pnlCurrentInput = new RoundedPanel();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.btnEye1 = new System.Windows.Forms.Button();
            this.lblErrorCurrent = new System.Windows.Forms.Label();
            this.lblNewPwd = new System.Windows.Forms.Label();
            this.pnlNewInput = new RoundedPanel();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.btnEye2 = new System.Windows.Forms.Button();
            this.lblErrorNew = new System.Windows.Forms.Label();
            this.lblConfirmPwd = new System.Windows.Forms.Label();
            this.pnlConfirmInput = new RoundedPanel();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnEye3 = new System.Windows.Forms.Button();
            this.lblErrorConfirm = new System.Windows.Forms.Label();
            this.lblMatchMessage = new System.Windows.Forms.Label();
            this.btnCancelChange = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            this.btnConfirmChange = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();

            this.pnlRowCurrent.SuspendLayout();
            this.pnlCurrentInput.SuspendLayout();
            this.pnlNewInput.SuspendLayout();
            this.pnlConfirmInput.SuspendLayout();
            this.SuspendLayout();

            //

            // 
            // lblTitle
            // 
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblInfoText);
            titleIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            titleIcon.Location = new Point(20, 16);
            titleIcon.Size = new Size(25, 25);
            titleIcon.Text = "\uE72E";
            titleIcon.TextAlign = ContentAlignment.MiddleCenter;
            pnlCard.Controls.Add(titleIcon);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 20);
            this.lblTitle.Location = new System.Drawing.Point(48, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(448, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đổi mật khẩu tài khoản";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //

            //

            // 
            // lblInfoText
            // 
            this.lblInfoText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfoText.ForeColor = System.Drawing.Color.FromArgb(126, 110, 101);
            this.lblInfoText.Location = new System.Drawing.Point(21, 43);
            this.lblInfoText.Name = "lblInfoText";
            this.lblInfoText.Size = new System.Drawing.Size(476, 18);
            this.lblInfoText.TabIndex = 0;
            this.lblInfoText.Text = "Mật khẩu mới cần ít nhất 8 ký tự, gồm chữ hoa và số.";
            this.lblInfoText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlRowCurrent
            // 
            this.pnlRowCurrent.Controls.Add(this.lnkForgot);
            this.pnlRowCurrent.Controls.Add(this.lblCurrentPwd);
            this.pnlRowCurrent.Location = new System.Drawing.Point(20, 84);
            this.pnlRowCurrent.Name = "pnlRowCurrent";
            this.pnlRowCurrent.Size = new System.Drawing.Size(476, 22);
            this.pnlRowCurrent.TabIndex = 2;

            // 
            // lblCurrentPwd
            // 
            this.lblCurrentPwd.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCurrentPwd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPwd.ForeColor = System.Drawing.Color.FromArgb(60, 40, 20);
            this.lblCurrentPwd.Location = new System.Drawing.Point(0, 0);
            this.lblCurrentPwd.Name = "lblCurrentPwd";
            this.lblCurrentPwd.Size = new System.Drawing.Size(240, 22);
            this.lblCurrentPwd.TabIndex = 0;
            this.lblCurrentPwd.Text = "Mật khẩu hiện tại *";
            this.lblCurrentPwd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lnkForgot
            // 
            this.lnkForgot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lnkForgot.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkForgot.LinkColor = System.Drawing.Color.FromArgb(100, 70, 40);
            this.lnkForgot.Location = new System.Drawing.Point(240, 0);
            this.lnkForgot.Name = "lnkForgot";
            this.lnkForgot.Size = new System.Drawing.Size(236, 22);
            this.lnkForgot.TabIndex = 1;
            this.lnkForgot.TabStop = true;
            this.lnkForgot.LinkClicked += lnkForgot_LinkClicked;
            this.lnkForgot.Text = "Quên mật khẩu?";
            this.lnkForgot.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // pnlCurrentInput
            // 
            pnlCurrentInput.BorderColor = Color.FromArgb(200, 190, 180);
            pnlCurrentInput.BorderRadius = 4;
            pnlCurrentInput.Padding = new Padding(8, 6, 4, 6);
            this.pnlCurrentInput.Controls.Add(this.txtCurrentPassword);
            this.pnlCurrentInput.Controls.Add(this.btnEye1);
            this.pnlCurrentInput.Location = new System.Drawing.Point(20, 112);
            this.pnlCurrentInput.Name = "txtCurrentPasswordPanel";
            this.pnlCurrentInput.Size = new System.Drawing.Size(476, 36);
            this.pnlCurrentInput.TabIndex = 3;

            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCurrentPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCurrentPassword.Location = new System.Drawing.Point(0, 0);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.txtCurrentPassword.Size = new System.Drawing.Size(438, 19);
            this.txtCurrentPassword.TabIndex = 0;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            // 
            // btnEye1
            // 
            this.btnEye1.BackColor = System.Drawing.Color.White;
            this.btnEye1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEye1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEye1.FlatAppearance.BorderSize = 0;
            this.btnEye1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEye1.Location = new System.Drawing.Point(438, 0);
            this.btnEye1.Name = "btnEye1";
            this.btnEye1.Size = new System.Drawing.Size(36, 34);
            this.btnEye1.TabIndex = 1;
            btnEye1.Font = new Font("Segoe MDL2 Assets", 12F);
            btnEye1.AccessibleName = "Hiện mật khẩu";
            btnEye1.Text = "\uE7B3";
            this.btnEye1.UseVisualStyleBackColor = false;
            this.btnEye1.Click += new System.EventHandler(this.btnEye1_Click);

            // 
            // lblErrorCurrent
            // 
            this.lblErrorCurrent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblErrorCurrent.ForeColor = System.Drawing.Color.Firebrick;
            this.lblErrorCurrent.Location = new System.Drawing.Point(20, 156);
            this.lblErrorCurrent.Name = "lblErrorCurrent";
            this.lblErrorCurrent.Size = new System.Drawing.Size(476, 18);
            this.lblErrorCurrent.TabIndex = 4;
            this.lblErrorCurrent.Visible = false;

            // 
            // lblNewPwd
            // 
            this.lblNewPwd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNewPwd.ForeColor = System.Drawing.Color.FromArgb(60, 40, 20);
            this.lblNewPwd.Location = new System.Drawing.Point(20, 184);
            this.lblNewPwd.Name = "lblNewPwd";
            this.lblNewPwd.Size = new System.Drawing.Size(476, 22);
            this.lblNewPwd.TabIndex = 5;
            this.lblNewPwd.Text = "Mật khẩu mới *";

            // 
            // pnlNewInput
            // 
            pnlNewInput.BorderColor = Color.FromArgb(200, 190, 180);
            pnlNewInput.BorderRadius = 4;
            pnlNewInput.Padding = new Padding(8, 6, 4, 6);
            this.pnlNewInput.Controls.Add(this.txtNewPassword);
            this.pnlNewInput.Controls.Add(this.btnEye2);
            this.pnlNewInput.Location = new System.Drawing.Point(20, 212);
            this.pnlNewInput.Name = "txtNewPasswordPanel";
            this.pnlNewInput.Size = new System.Drawing.Size(476, 36);
            this.pnlNewInput.TabIndex = 6;

            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNewPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewPassword.Location = new System.Drawing.Point(0, 0);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.txtNewPassword.Size = new System.Drawing.Size(438, 19);
            this.txtNewPassword.TabIndex = 0;
            this.txtNewPassword.UseSystemPasswordChar = true;

            // 
            // btnEye2
            // 
            this.btnEye2.BackColor = System.Drawing.Color.White;
            this.btnEye2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEye2.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEye2.FlatAppearance.BorderSize = 0;
            this.btnEye2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEye2.Location = new System.Drawing.Point(438, 0);
            this.btnEye2.Name = "btnEye2";
            this.btnEye2.Size = new System.Drawing.Size(36, 34);
            this.btnEye2.TabIndex = 1;
            btnEye2.Font = new Font("Segoe MDL2 Assets", 12F);
            btnEye2.AccessibleName = "Hiện mật khẩu";
            btnEye2.Text = "\uE7B3";
            this.btnEye2.UseVisualStyleBackColor = false;
            this.btnEye2.Click += new System.EventHandler(this.btnEye2_Click);

            // 
            // lblErrorNew
            // 
            this.lblErrorNew.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblErrorNew.ForeColor = System.Drawing.Color.Firebrick;
            this.lblErrorNew.Location = new System.Drawing.Point(20, 256);
            this.lblErrorNew.Name = "lblErrorNew";
            this.lblErrorNew.Size = new System.Drawing.Size(476, 18);
            this.lblErrorNew.TabIndex = 7;
            this.lblErrorNew.Visible = false;

            // 
            // lblConfirmPwd
            // 
            this.lblConfirmPwd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPwd.ForeColor = System.Drawing.Color.FromArgb(60, 40, 20);
            this.lblConfirmPwd.Location = new System.Drawing.Point(20, 284);
            this.lblConfirmPwd.Name = "lblConfirmPwd";
            this.lblConfirmPwd.Size = new System.Drawing.Size(476, 22);
            this.lblConfirmPwd.TabIndex = 8;
            this.lblConfirmPwd.Text = "Nhập lại mật khẩu mới *";

            // 
            // pnlConfirmInput
            // 
            pnlConfirmInput.BorderColor = Color.FromArgb(200, 190, 180);
            pnlConfirmInput.BorderRadius = 4;
            pnlConfirmInput.Padding = new Padding(8, 6, 4, 6);
            this.pnlConfirmInput.Controls.Add(this.txtConfirmPassword);
            this.pnlConfirmInput.Controls.Add(this.btnEye3);
            this.pnlConfirmInput.Location = new System.Drawing.Point(20, 312);
            this.pnlConfirmInput.Name = "txtConfirmPasswordPanel";
            this.pnlConfirmInput.Size = new System.Drawing.Size(476, 36);
            this.pnlConfirmInput.TabIndex = 9;

            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(0, 0);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.txtConfirmPassword.Size = new System.Drawing.Size(438, 19);
            this.txtConfirmPassword.TabIndex = 0;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.txtConfirmPassword_TextChanged);

            // 
            // btnEye3
            // 
            this.btnEye3.BackColor = System.Drawing.Color.White;
            this.btnEye3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEye3.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEye3.FlatAppearance.BorderSize = 0;
            this.btnEye3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEye3.Location = new System.Drawing.Point(438, 0);
            this.btnEye3.Name = "btnEye3";
            this.btnEye3.Size = new System.Drawing.Size(36, 34);
            this.btnEye3.TabIndex = 1;
            btnEye3.Font = new Font("Segoe MDL2 Assets", 12F);
            btnEye3.AccessibleName = "Hiện mật khẩu";
            btnEye3.Text = "\uE7B3";
            this.btnEye3.UseVisualStyleBackColor = false;
            this.btnEye3.Click += new System.EventHandler(this.btnEye3_Click);

            // 
            // lblErrorConfirm
            // 
            this.lblErrorConfirm.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblErrorConfirm.ForeColor = System.Drawing.Color.Firebrick;
            this.lblErrorConfirm.Location = new System.Drawing.Point(20, 356);
            this.lblErrorConfirm.Name = "lblErrorConfirm";
            this.lblErrorConfirm.Size = new System.Drawing.Size(476, 18);
            this.lblErrorConfirm.TabIndex = 10;
            this.lblErrorConfirm.Visible = false;

            // 
            // lblMatchMessage
            // 
            this.lblMatchMessage.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMatchMessage.ForeColor = System.Drawing.Color.FromArgb(27, 134, 100);
            this.lblMatchMessage.Location = new System.Drawing.Point(20, 356);
            this.lblMatchMessage.Name = "lblMatchMessage";
            this.lblMatchMessage.Size = new System.Drawing.Size(476, 18);
            this.lblMatchMessage.TabIndex = 11;
            this.lblMatchMessage.Text = "✓ Mật khẩu xác nhận khớp";
            this.lblMatchMessage.Visible = false;

            // 
            // btnCancelChange
            // 
            btnCancelChange.BackColor = Color.FromArgb(240, 236, 232);
            btnCancelChange.BorderColor = Color.FromArgb(200, 190, 180);
            btnCancelChange.BorderWidth = 1;
            btnCancelChange.Cursor = Cursors.Hand;
            btnCancelChange.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancelChange.ForeColor = Color.FromArgb(111, 78, 55);
            btnCancelChange.HoverColor = Color.FromArgb(225, 218, 210);
            btnCancelChange.Location = new Point(216, 412);
            btnCancelChange.Name = "btnCancelChange";
            btnCancelChange.Size = new Size(110, 38);
            btnCancelChange.TabIndex = 12;
            btnCancelChange.Text = "Hủy bỏ";
            btnCancelChange.UseVisualStyleBackColor = false;
            this.btnCancelChange.Click += new System.EventHandler(this.btnCancelChange_Click);

            // 
            // btnConfirmChange
            // 
            btnConfirmChange.BackColor = Color.FromArgb(111, 78, 55);
            btnConfirmChange.BorderColor = Color.FromArgb(111, 78, 55);
            btnConfirmChange.BorderWidth = 1;
            btnConfirmChange.Cursor = Cursors.Hand;
            btnConfirmChange.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirmChange.ForeColor = Color.White;
            btnConfirmChange.HoverColor = Color.FromArgb(91, 63, 43);
            btnConfirmChange.Location = new Point(336, 412);
            btnConfirmChange.Name = "btnConfirmChange";
            btnConfirmChange.Size = new Size(160, 38);
            btnConfirmChange.TabIndex = 13;
            btnConfirmChange.Text = "✓ Đổi mật khẩu";
            btnConfirmChange.UseVisualStyleBackColor = false;
            this.btnConfirmChange.Click += new System.EventHandler(this.btnConfirmChange_Click);

            // 
            // A04ChangePassword
            // 
            Padding = new Padding(16);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(12);
            Controls.Add(pnlCard);
            divider1.BackColor = Color.FromArgb(232, 223, 213);
            divider1.Location = new Point(20, 68);
            divider1.Size = new Size(476, 1);
            pnlCard.Controls.Add(divider1);
            divider2.BackColor = Color.FromArgb(232, 223, 213);
            divider2.Location = new Point(20, 394);
            divider2.Size = new Size(476, 1);
            pnlCard.Controls.Add(divider2);
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = UIHelper.BgMain;
            this.ForeColor = UIHelper.TextMain;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.ClientSize = new System.Drawing.Size(548, 508);
            pnlCard.Controls.Add(this.pnlRowCurrent);
            pnlCard.Controls.Add(this.pnlCurrentInput);
            pnlCard.Controls.Add(this.lblErrorCurrent);
            pnlCard.Controls.Add(this.lblNewPwd);
            pnlCard.Controls.Add(this.pnlNewInput);
            pnlCard.Controls.Add(this.lblErrorNew);
            pnlCard.Controls.Add(this.lblConfirmPwd);
            pnlCard.Controls.Add(this.pnlConfirmInput);
            pnlCard.Controls.Add(this.lblErrorConfirm);
            pnlCard.Controls.Add(this.lblMatchMessage);
            pnlCard.Controls.Add(this.btnCancelChange);
            pnlCard.Controls.Add(this.btnConfirmChange);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "A04ChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";

            this.pnlRowCurrent.ResumeLayout(false);
            this.pnlCurrentInput.ResumeLayout(false);
            this.pnlCurrentInput.PerformLayout();
            this.pnlNewInput.ResumeLayout(false);
            this.pnlNewInput.PerformLayout();
            this.pnlConfirmInput.ResumeLayout(false);
            this.pnlConfirmInput.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }
        private RoundedPanel pnlCard;
        private Label titleIcon;
        private Panel divider1;
        private Panel divider2;
    }
}
