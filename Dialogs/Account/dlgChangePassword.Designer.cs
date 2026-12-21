namespace DoAnLapTrinhTrucQuan
{
    partial class dlgChangePassword
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controls ─────────────────────────────────────────────────────
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblInfoText;

        // Current password row
        private System.Windows.Forms.Panel pnlRowCurrent;
        private System.Windows.Forms.Label lblCurrentPwd;
        private System.Windows.Forms.LinkLabel lnkForgot;
        private System.Windows.Forms.Panel pnlCurrentInput;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Button btnEye1;
        private System.Windows.Forms.Label lblErrorCurrent;

        // New password row
        private System.Windows.Forms.Label lblNewPwd;
        private System.Windows.Forms.Panel pnlNewInput;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnEye2;
        private System.Windows.Forms.Label lblErrorNew;

        // Confirm row
        private System.Windows.Forms.Label lblConfirmPwd;
        private System.Windows.Forms.Panel pnlConfirmInput;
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnClose = new Button();
            pnlInfo = new Panel();
            lblInfoText = new Label();
            pnlRowCurrent = new Panel();
            lnkForgot = new LinkLabel();
            lblCurrentPwd = new Label();
            pnlCurrentInput = new Panel();
            txtCurrentPassword = new TextBox();
            btnEye1 = new Button();
            lblErrorCurrent = new Label();
            lblNewPwd = new Label();
            pnlNewInput = new Panel();
            txtNewPassword = new TextBox();
            btnEye2 = new Button();
            lblErrorNew = new Label();
            lblConfirmPwd = new Label();
            pnlConfirmInput = new Panel();
            txtConfirmPassword = new TextBox();
            btnEye3 = new Button();
            lblErrorConfirm = new Label();
            lblMatchMessage = new Label();
            btnCancelChange = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            btnConfirmChange = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            pnlHeader.SuspendLayout();
            pnlInfo.SuspendLayout();
            pnlRowCurrent.SuspendLayout();
            pnlCurrentInput.SuspendLayout();
            pnlNewInput.SuspendLayout();
            pnlConfirmInput.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 0, 8, 0);
            pnlHeader.Size = new Size(520, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(60, 40, 20);
            lblTitle.Location = new Point(20, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(452, 56);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Đổi mật khẩu tài khoản";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(100, 80, 60);
            btnClose.Location = new Point(472, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 56);
            btnClose.TabIndex = 1;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlInfo
            // 
            pnlInfo.BackColor = Color.FromArgb(240, 249, 255);
            pnlInfo.Controls.Add(lblInfoText);
            pnlInfo.Location = new Point(20, 64);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new Size(476, 52);
            pnlInfo.TabIndex = 1;
            // 
            // lblInfoText
            // 
            lblInfoText.Dock = DockStyle.Fill;
            lblInfoText.Font = new Font("Segoe UI", 9F);
            lblInfoText.ForeColor = Color.FromArgb(30, 100, 160);
            lblInfoText.Location = new Point(0, 0);
            lblInfoText.Name = "lblInfoText";
            lblInfoText.Padding = new Padding(8, 0, 8, 0);
            lblInfoText.Size = new Size(476, 52);
            lblInfoText.TabIndex = 0;
            lblInfoText.Text = "⚹  Mật khẩu mới phải có tối thiểu 8 ký tự, bao gồm chữ hoa, chữ thường và chữ số.";
            lblInfoText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRowCurrent
            // 
            pnlRowCurrent.Controls.Add(lnkForgot);
            pnlRowCurrent.Controls.Add(lblCurrentPwd);
            pnlRowCurrent.Location = new Point(20, 128);
            pnlRowCurrent.Name = "pnlRowCurrent";
            pnlRowCurrent.Size = new Size(476, 22);
            pnlRowCurrent.TabIndex = 2;
            // 
            // lnkForgot
            // 
            lnkForgot.Dock = DockStyle.Fill;
            lnkForgot.Font = new Font("Segoe UI", 9F);
            lnkForgot.LinkColor = Color.FromArgb(100, 70, 40);
            lnkForgot.Location = new Point(240, 0);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(236, 22);
            lnkForgot.TabIndex = 1;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Quên mật khẩu?";
            lnkForgot.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCurrentPwd
            // 
            lblCurrentPwd.Dock = DockStyle.Left;
            lblCurrentPwd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCurrentPwd.ForeColor = Color.FromArgb(60, 40, 20);
            lblCurrentPwd.Location = new Point(0, 0);
            lblCurrentPwd.Name = "lblCurrentPwd";
            lblCurrentPwd.Size = new Size(240, 22);
            lblCurrentPwd.TabIndex = 0;
            lblCurrentPwd.Text = "Mật khẩu hiện tại *";
            lblCurrentPwd.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCurrentInput
            // 
            pnlCurrentInput.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentInput.Controls.Add(txtCurrentPassword);
            pnlCurrentInput.Controls.Add(btnEye1);
            pnlCurrentInput.Location = new Point(20, 156);
            pnlCurrentInput.Name = "pnlCurrentInput";
            pnlCurrentInput.Size = new Size(476, 36);
            pnlCurrentInput.TabIndex = 3;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.BorderStyle = BorderStyle.None;
            txtCurrentPassword.Dock = DockStyle.Fill;
            txtCurrentPassword.Font = new Font("Segoe UI", 10.5F);
            txtCurrentPassword.Location = new Point(0, 0);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(438, 19);
            txtCurrentPassword.TabIndex = 0;
            txtCurrentPassword.UseSystemPasswordChar = true;
            // 
            // btnEye1
            // 
            btnEye1.BackColor = Color.White;
            btnEye1.Cursor = Cursors.Hand;
            btnEye1.Dock = DockStyle.Right;
            btnEye1.FlatAppearance.BorderSize = 0;
            btnEye1.FlatStyle = FlatStyle.Flat;
            btnEye1.Location = new Point(438, 0);
            btnEye1.Name = "btnEye1";
            btnEye1.Size = new Size(36, 34);
            btnEye1.TabIndex = 1;
            btnEye1.Text = "👁";
            btnEye1.UseVisualStyleBackColor = false;
            btnEye1.Click += btnEye1_Click;
            // 
            // lblErrorCurrent
            // 
            lblErrorCurrent.Font = new Font("Segoe UI", 8.5F);
            lblErrorCurrent.ForeColor = Color.Firebrick;
            lblErrorCurrent.Location = new Point(20, 200);
            lblErrorCurrent.Name = "lblErrorCurrent";
            lblErrorCurrent.Size = new Size(476, 18);
            lblErrorCurrent.TabIndex = 4;
            lblErrorCurrent.Visible = false;
            // 
            // lblNewPwd
            // 
            lblNewPwd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNewPwd.ForeColor = Color.FromArgb(60, 40, 20);
            lblNewPwd.Location = new Point(20, 228);
            lblNewPwd.Name = "lblNewPwd";
            lblNewPwd.Size = new Size(476, 22);
            lblNewPwd.TabIndex = 5;
            lblNewPwd.Text = "Mật khẩu mới *";
            // 
            // pnlNewInput
            // 
            pnlNewInput.BorderStyle = BorderStyle.FixedSingle;
            pnlNewInput.Controls.Add(txtNewPassword);
            pnlNewInput.Controls.Add(btnEye2);
            pnlNewInput.Location = new Point(20, 256);
            pnlNewInput.Name = "pnlNewInput";
            pnlNewInput.Size = new Size(476, 36);
            pnlNewInput.TabIndex = 6;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Dock = DockStyle.Fill;
            txtNewPassword.Font = new Font("Segoe UI", 10.5F);
            txtNewPassword.Location = new Point(0, 0);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(438, 19);
            txtNewPassword.TabIndex = 0;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // btnEye2
            // 
            btnEye2.BackColor = Color.White;
            btnEye2.Cursor = Cursors.Hand;
            btnEye2.Dock = DockStyle.Right;
            btnEye2.FlatAppearance.BorderSize = 0;
            btnEye2.FlatStyle = FlatStyle.Flat;
            btnEye2.Location = new Point(438, 0);
            btnEye2.Name = "btnEye2";
            btnEye2.Size = new Size(36, 34);
            btnEye2.TabIndex = 1;
            btnEye2.Text = "👁";
            btnEye2.UseVisualStyleBackColor = false;
            btnEye2.Click += btnEye2_Click;
            // 
            // lblErrorNew
            // 
            lblErrorNew.Font = new Font("Segoe UI", 8.5F);
            lblErrorNew.ForeColor = Color.Firebrick;
            lblErrorNew.Location = new Point(20, 300);
            lblErrorNew.Name = "lblErrorNew";
            lblErrorNew.Size = new Size(476, 18);
            lblErrorNew.TabIndex = 7;
            lblErrorNew.Visible = false;
            // 
            // lblConfirmPwd
            // 
            lblConfirmPwd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPwd.ForeColor = Color.FromArgb(60, 40, 20);
            lblConfirmPwd.Location = new Point(20, 328);
            lblConfirmPwd.Name = "lblConfirmPwd";
            lblConfirmPwd.Size = new Size(476, 22);
            lblConfirmPwd.TabIndex = 8;
            lblConfirmPwd.Text = "Nhập lại mật khẩu mới *";
            // 
            // pnlConfirmInput
            // 
            pnlConfirmInput.BorderStyle = BorderStyle.FixedSingle;
            pnlConfirmInput.Controls.Add(txtConfirmPassword);
            pnlConfirmInput.Controls.Add(btnEye3);
            pnlConfirmInput.Location = new Point(20, 356);
            pnlConfirmInput.Name = "pnlConfirmInput";
            pnlConfirmInput.Size = new Size(476, 36);
            pnlConfirmInput.TabIndex = 9;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.None;
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
            txtConfirmPassword.Location = new Point(0, 0);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(438, 19);
            txtConfirmPassword.TabIndex = 0;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;
            // 
            // btnEye3
            // 
            btnEye3.BackColor = Color.White;
            btnEye3.Cursor = Cursors.Hand;
            btnEye3.Dock = DockStyle.Right;
            btnEye3.FlatAppearance.BorderSize = 0;
            btnEye3.FlatStyle = FlatStyle.Flat;
            btnEye3.Location = new Point(438, 0);
            btnEye3.Name = "btnEye3";
            btnEye3.Size = new Size(36, 34);
            btnEye3.TabIndex = 1;
            btnEye3.Text = "👁";
            btnEye3.UseVisualStyleBackColor = false;
            btnEye3.Click += btnEye3_Click;
            // 
            // lblErrorConfirm
            // 
            lblErrorConfirm.Font = new Font("Segoe UI", 8.5F);
            lblErrorConfirm.ForeColor = Color.Firebrick;
            lblErrorConfirm.Location = new Point(20, 400);
            lblErrorConfirm.Name = "lblErrorConfirm";
            lblErrorConfirm.Size = new Size(476, 18);
            lblErrorConfirm.TabIndex = 10;
            lblErrorConfirm.Visible = false;
            // 
            // lblMatchMessage
            // 
            lblMatchMessage.Font = new Font("Segoe UI", 8.5F);
            lblMatchMessage.ForeColor = Color.FromArgb(27, 134, 100);
            lblMatchMessage.Location = new Point(20, 400);
            lblMatchMessage.Name = "lblMatchMessage";
            lblMatchMessage.Size = new Size(476, 18);
            lblMatchMessage.TabIndex = 11;
            lblMatchMessage.Text = "✓ Mật khẩu xác nhận khớp";
            lblMatchMessage.Visible = false;
            // 
            // btnCancelChange
            // 
            btnCancelChange.BackColor = Color.White;
            btnCancelChange.BorderColor = Color.Transparent;
            btnCancelChange.BorderRadius = 8;
            btnCancelChange.BorderWidth = 0;
            btnCancelChange.Cursor = Cursors.Hand;
            btnCancelChange.CustomIcon = null;
            btnCancelChange.DownBackColor = Color.FromArgb(225, 215, 203);
            btnCancelChange.FlatAppearance.BorderColor = Color.FromArgb(180, 155, 130);
            btnCancelChange.FlatStyle = FlatStyle.Flat;
            btnCancelChange.Font = new Font("Segoe UI", 9.5F);
            btnCancelChange.ForeColor = Color.FromArgb(85, 55, 34);
            btnCancelChange.HoverBackColor = Color.FromArgb(238, 230, 220);
            btnCancelChange.HoverColor = Color.FromArgb(238, 230, 220);
            btnCancelChange.IsOutlined = false;
            btnCancelChange.Location = new Point(20, 430);
            btnCancelChange.Name = "btnCancelChange";
            btnCancelChange.NormalBackColor = Color.White;
            btnCancelChange.Size = new Size(140, 36);
            btnCancelChange.TabIndex = 12;
            btnCancelChange.Text = "× Hủy bỏ";
            btnCancelChange.UseVisualStyleBackColor = false;
            btnCancelChange.Click += btnCancelChange_Click;
            // 
            // btnConfirmChange
            // 
            btnConfirmChange.BackColor = Color.FromArgb(85, 55, 34);
            btnConfirmChange.BorderColor = Color.Transparent;
            btnConfirmChange.BorderRadius = 8;
            btnConfirmChange.BorderWidth = 0;
            btnConfirmChange.Cursor = Cursors.Hand;
            btnConfirmChange.CustomIcon = null;
            btnConfirmChange.DownBackColor = Color.FromArgb(74, 50, 34);
            btnConfirmChange.FlatAppearance.BorderSize = 0;
            btnConfirmChange.FlatStyle = FlatStyle.Flat;
            btnConfirmChange.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirmChange.ForeColor = Color.White;
            btnConfirmChange.HoverBackColor = Color.FromArgb(91, 63, 43);
            btnConfirmChange.HoverColor = Color.FromArgb(91, 63, 43);
            btnConfirmChange.IsOutlined = false;
            btnConfirmChange.Location = new Point(296, 430);
            btnConfirmChange.Name = "btnConfirmChange";
            btnConfirmChange.NormalBackColor = Color.FromArgb(85, 55, 34);
            btnConfirmChange.Size = new Size(220, 36);
            btnConfirmChange.TabIndex = 13;
            btnConfirmChange.Text = "✓ Xác nhận đổi mật khẩu";
            btnConfirmChange.UseVisualStyleBackColor = false;
            btnConfirmChange.Click += btnConfirmChange_Click;
            // 
            // dlgChangePassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(520, 480);
            Controls.Add(pnlHeader);
            Controls.Add(pnlInfo);
            Controls.Add(pnlRowCurrent);
            Controls.Add(pnlCurrentInput);
            Controls.Add(lblErrorCurrent);
            Controls.Add(lblNewPwd);
            Controls.Add(pnlNewInput);
            Controls.Add(lblErrorNew);
            Controls.Add(lblConfirmPwd);
            Controls.Add(pnlConfirmInput);
            Controls.Add(lblErrorConfirm);
            Controls.Add(lblMatchMessage);
            Controls.Add(btnCancelChange);
            Controls.Add(btnConfirmChange);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "dlgChangePassword";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
            pnlHeader.ResumeLayout(false);
            pnlInfo.ResumeLayout(false);
            pnlRowCurrent.ResumeLayout(false);
            pnlCurrentInput.ResumeLayout(false);
            pnlCurrentInput.PerformLayout();
            pnlNewInput.ResumeLayout(false);
            pnlNewInput.PerformLayout();
            pnlConfirmInput.ResumeLayout(false);
            pnlConfirmInput.PerformLayout();
            ResumeLayout(false);
        }
    }
}
