using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    partial class dlgForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFPTitleIcon = new Label();
            lblRPTitleIcon = new Label();
            divider1 = new Panel();
            divider2 = new Panel();
            divider3 = new Panel();
            divider4 = new Panel();
            pnlMain = new RoundedPanel();
            stepOne = new Panel();
            lblFPTitle = new Label();
            lblFPSubtitle = new Label();
            lblFPUsernameLabel = new Label();
            pnlFPUsername = new RoundedPanel();
            txtFPUsername = new TextBox();
            lblFPContactLabel = new Label();
            pnlFPContact = new RoundedPanel();
            txtFPContact = new TextBox();
            btnCancel = new RoundedButton();
            btnSendOTP = new RoundedButton();
            stepTwo = new Panel();
            lblRPTitle = new Label();
            lblRPSubtitle = new Label();
            lblNewPwdLabel = new Label();
            pnlNewPwd = new RoundedPanel();
            txtNewPassword = new TextBox();
            btnToggleNewPwd = new Button();
            lblConfirmPwdLabel = new Label();
            pnlConfirmPwd = new RoundedPanel();
            txtConfirmPassword = new TextBox();
            btnToggleConfirmPwd = new Button();
            btnBack = new RoundedButton();
            btnChangePassword = new RoundedButton();
            pnlMain.SuspendLayout();
            stepOne.SuspendLayout();
            pnlFPUsername.SuspendLayout();
            pnlFPContact.SuspendLayout();
            stepTwo.SuspendLayout();
            pnlNewPwd.SuspendLayout();
            pnlConfirmPwd.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(16);
            pnlMain.Controls.Add(stepOne);
            pnlMain.Controls.Add(stepTwo);
            pnlMain.Location = new Point(16, 16);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(472, 314);
            pnlMain.TabIndex = 0;
            // 
            // stepOne
            // 
            stepOne.BackColor = Color.White;
            stepOne.Controls.Add(lblFPTitle);
            stepOne.Controls.Add(lblFPSubtitle);
            stepOne.Controls.Add(lblFPUsernameLabel);
            stepOne.Controls.Add(pnlFPUsername);
            stepOne.Controls.Add(lblFPContactLabel);
            stepOne.Controls.Add(pnlFPContact);
            stepOne.Controls.Add(btnCancel);
            stepOne.Controls.Add(btnSendOTP);
            stepOne.Dock = DockStyle.Fill;
            stepOne.Location = new Point(16, 16);
            stepOne.Name = "stepOne";
            stepOne.Size = new Size(440, 282);
            stepOne.TabIndex = 0;
            // 
            // lblFPTitle
            // 
            lblFPTitle.AutoSize = true;
            lblFPTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblFPTitle.ForeColor = Color.FromArgb(44, 30, 20);
            lblFPTitle.Location = new Point(32, 0);
            lblFPTitle.Name = "lblFPTitle";
            lblFPTitle.Size = new Size(420, 72);
            lblFPTitle.TabIndex = 0;
            lblFPTitle.Text = "Quên mật khẩu";
            // 
            // lblFPSubtitle
            // 
            lblFPSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFPSubtitle.ForeColor = Color.FromArgb(126, 110, 101);
            lblFPSubtitle.Location = new Point(5, 27);
            lblFPSubtitle.Name = "lblFPSubtitle";
            lblFPSubtitle.Size = new Size(430, 23);
            lblFPSubtitle.TabIndex = 1;
            lblFPSubtitle.Text = "Nhập tên đăng nhập và email đã đăng ký để nhận mã OTP.";
            // 
            // lblFPUsernameLabel
            // 
            lblFPUsernameLabel.AutoSize = true;
            lblFPUsernameLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFPUsernameLabel.Location = new Point(4, 68);
            lblFPUsernameLabel.Name = "lblFPUsernameLabel";
            lblFPUsernameLabel.Size = new Size(183, 32);
            lblFPUsernameLabel.TabIndex = 2;
            lblFPUsernameLabel.Text = "Tên đăng nhập";
            // 
            // pnlFPUsername
            // 
            pnlFPUsername.BorderColor = Color.FromArgb(200, 190, 180);
            pnlFPUsername.BorderRadius = 4;
            pnlFPUsername.Padding = Padding.Empty;
            pnlFPUsername.Controls.Add(txtFPUsername);
            pnlFPUsername.Location = new Point(4, 92);
            pnlFPUsername.Name = "pnlFPUsername";
            pnlFPUsername.Size = new Size(432, 36);
            pnlFPUsername.TabIndex = 1;
            // 
            // txtFPUsername
            // 
            txtFPUsername.BorderStyle = BorderStyle.None;
            txtFPUsername.Font = new Font("Segoe UI", 10F);
            txtFPUsername.Location = new Point(8, 7);
            txtFPUsername.Name = "txtFPUsername";
            txtFPUsername.PlaceholderText = "Nhập tên đăng nhập";
            txtFPUsername.Size = new Size(412, 20);
            txtFPUsername.TabIndex = 0;
            // 
            // lblFPContactLabel
            // 
            lblFPContactLabel.AutoSize = true;
            lblFPContactLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFPContactLabel.Location = new Point(4, 144);
            lblFPContactLabel.Name = "lblFPContactLabel";
            lblFPContactLabel.Size = new Size(294, 32);
            lblFPContactLabel.TabIndex = 3;
            lblFPContactLabel.Text = "Email đã đăng ký";
            // 
            // pnlFPContact
            // 
            pnlFPContact.BorderColor = Color.FromArgb(200, 190, 180);
            pnlFPContact.BorderRadius = 4;
            pnlFPContact.Padding = Padding.Empty;
            pnlFPContact.Controls.Add(txtFPContact);
            pnlFPContact.Location = new Point(4, 168);
            pnlFPContact.Name = "pnlFPContact";
            pnlFPContact.Size = new Size(432, 36);
            pnlFPContact.TabIndex = 2;
            // 
            // txtFPContact
            // 
            txtFPContact.BorderStyle = BorderStyle.None;
            txtFPContact.Font = new Font("Segoe UI", 10F);
            txtFPContact.Location = new Point(8, 7);
            txtFPContact.Name = "txtFPContact";
            txtFPContact.PlaceholderText = "email@example.com";
            txtFPContact.Size = new Size(412, 20);
            txtFPContact.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(240, 236, 232);
            btnCancel.BorderColor = Color.FromArgb(200, 190, 180);
            btnCancel.BorderWidth = 1;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(111, 78, 55);
            btnCancel.HoverColor = Color.FromArgb(225, 218, 210);
            btnCancel.Location = new Point(170, 244);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSendOTP
            // 
            btnSendOTP.BackColor = Color.FromArgb(111, 78, 55);
            btnSendOTP.BorderColor = Color.FromArgb(111, 78, 55);
            btnSendOTP.BorderWidth = 1;
            btnSendOTP.Cursor = Cursors.Hand;
            btnSendOTP.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSendOTP.ForeColor = Color.White;
            btnSendOTP.HoverColor = Color.FromArgb(91, 63, 43);
            btnSendOTP.Location = new Point(290, 244);
            btnSendOTP.Name = "btnSendOTP";
            btnSendOTP.Size = new Size(146, 38);
            btnSendOTP.TabIndex = 4;
            btnSendOTP.Text = "✉ Gửi mã OTP";
            btnSendOTP.UseVisualStyleBackColor = false;
            btnSendOTP.Click += btnSendOTP_Click;
            // 
            // stepTwo
            // 
            stepTwo.BackColor = Color.White;
            stepTwo.Controls.Add(lblRPTitle);
            stepTwo.Controls.Add(lblRPSubtitle);
            stepTwo.Controls.Add(lblNewPwdLabel);
            stepTwo.Controls.Add(pnlNewPwd);
            stepTwo.Controls.Add(lblConfirmPwdLabel);
            stepTwo.Controls.Add(pnlConfirmPwd);
            stepTwo.Controls.Add(btnBack);
            stepTwo.Controls.Add(btnChangePassword);
            stepTwo.Dock = DockStyle.Fill;
            stepTwo.Location = new Point(16, 16);
            stepTwo.Name = "stepTwo";
            stepTwo.Size = new Size(440, 282);
            stepTwo.TabIndex = 1;
            stepTwo.Visible = false;
            // 
            // lblRPTitle
            // 
            lblRPTitle.AutoSize = true;
            lblRPTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblRPTitle.ForeColor = Color.FromArgb(44, 30, 20);
            lblRPTitle.Location = new Point(32, 0);
            lblRPTitle.Name = "lblRPTitle";
            lblRPTitle.Size = new Size(448, 72);
            lblRPTitle.TabIndex = 0;
            lblRPTitle.Text = "Đặt lại mật khẩu";
            // 
            // lblRPSubtitle
            // 
            lblRPSubtitle.Font = new Font("Segoe UI", 9F);
            lblRPSubtitle.ForeColor = Color.FromArgb(126, 110, 101);
            lblRPSubtitle.Location = new Point(5, 27);
            lblRPSubtitle.Name = "lblRPSubtitle";
            lblRPSubtitle.Size = new Size(430, 23);
            lblRPSubtitle.TabIndex = 1;
            lblRPSubtitle.Text = "Dùng tối thiểu 8 ký tự, gồm chữ hoa và số.";
            // 
            // lblNewPwdLabel
            // 
            lblNewPwdLabel.AutoSize = true;
            lblNewPwdLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNewPwdLabel.Location = new Point(4, 68);
            lblNewPwdLabel.Name = "lblNewPwdLabel";
            lblNewPwdLabel.Size = new Size(172, 32);
            lblNewPwdLabel.TabIndex = 2;
            lblNewPwdLabel.Text = "Mật khẩu mới";
            // 
            // pnlNewPwd
            // 
            pnlNewPwd.BorderColor = Color.FromArgb(200, 190, 180);
            pnlNewPwd.BorderRadius = 4;
            pnlNewPwd.Padding = Padding.Empty;
            pnlNewPwd.Controls.Add(txtNewPassword);
            pnlNewPwd.Controls.Add(btnToggleNewPwd);
            pnlNewPwd.Location = new Point(4, 92);
            pnlNewPwd.Name = "pnlNewPwd";
            pnlNewPwd.Size = new Size(432, 36);
            pnlNewPwd.TabIndex = 1;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderStyle = BorderStyle.None;
            txtNewPassword.Font = new Font("Segoe UI", 10F);
            txtNewPassword.Location = new Point(8, 7);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '•';
            txtNewPassword.Size = new Size(374, 20);
            txtNewPassword.TabIndex = 0;
            // 
            // btnToggleNewPwd
            // 
            btnToggleNewPwd.BackColor = Color.White;
            btnToggleNewPwd.FlatAppearance.BorderSize = 0;
            btnToggleNewPwd.FlatStyle = FlatStyle.Flat;
            btnToggleNewPwd.Location = new Point(390, 1);
            btnToggleNewPwd.Name = "btnToggleNewPwd";
            btnToggleNewPwd.Size = new Size(38, 32);
            btnToggleNewPwd.TabIndex = 1;
            btnToggleNewPwd.Font = new Font("Segoe MDL2 Assets", 12F);
            btnToggleNewPwd.AccessibleName = "Hiện hoặc ẩn mật khẩu";
            btnToggleNewPwd.Text = "\uE7B3";
            btnToggleNewPwd.UseVisualStyleBackColor = false;
            btnToggleNewPwd.Click += btnToggleNewPwd_Click;
            // 
            // lblConfirmPwdLabel
            // 
            lblConfirmPwdLabel.AutoSize = true;
            lblConfirmPwdLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPwdLabel.Location = new Point(4, 144);
            lblConfirmPwdLabel.Name = "lblConfirmPwdLabel";
            lblConfirmPwdLabel.Size = new Size(283, 32);
            lblConfirmPwdLabel.TabIndex = 3;
            lblConfirmPwdLabel.Text = "Xác nhận mật khẩu mới";
            // 
            // pnlConfirmPwd
            // 
            pnlConfirmPwd.BorderColor = Color.FromArgb(200, 190, 180);
            pnlConfirmPwd.BorderRadius = 4;
            pnlConfirmPwd.Padding = Padding.Empty;
            pnlConfirmPwd.Controls.Add(txtConfirmPassword);
            pnlConfirmPwd.Controls.Add(btnToggleConfirmPwd);
            pnlConfirmPwd.Location = new Point(4, 168);
            pnlConfirmPwd.Name = "pnlConfirmPwd";
            pnlConfirmPwd.Size = new Size(432, 36);
            pnlConfirmPwd.TabIndex = 2;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.None;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(8, 7);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '•';
            txtConfirmPassword.Size = new Size(374, 20);
            txtConfirmPassword.TabIndex = 0;
            // 
            // btnToggleConfirmPwd
            // 
            btnToggleConfirmPwd.BackColor = Color.White;
            btnToggleConfirmPwd.FlatAppearance.BorderSize = 0;
            btnToggleConfirmPwd.FlatStyle = FlatStyle.Flat;
            btnToggleConfirmPwd.Location = new Point(390, 1);
            btnToggleConfirmPwd.Name = "btnToggleConfirmPwd";
            btnToggleConfirmPwd.Size = new Size(38, 32);
            btnToggleConfirmPwd.TabIndex = 1;
            btnToggleConfirmPwd.Font = new Font("Segoe MDL2 Assets", 12F);
            btnToggleConfirmPwd.AccessibleName = "Hiện hoặc ẩn mật khẩu";
            btnToggleConfirmPwd.Text = "\uE7B3";
            btnToggleConfirmPwd.UseVisualStyleBackColor = false;
            btnToggleConfirmPwd.Click += btnToggleConfirmPwd_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(240, 236, 232);
            btnBack.BorderColor = Color.FromArgb(200, 190, 180);
            btnBack.BorderWidth = 1;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(111, 78, 55);
            btnBack.HoverColor = Color.FromArgb(225, 218, 210);
            btnBack.Location = new Point(170, 244);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(110, 38);
            btnBack.TabIndex = 3;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(111, 78, 55);
            btnChangePassword.BorderColor = Color.FromArgb(111, 78, 55);
            btnChangePassword.BorderWidth = 1;
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.HoverColor = Color.FromArgb(91, 63, 43);
            btnChangePassword.Location = new Point(290, 244);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(146, 38);
            btnChangePassword.TabIndex = 4;
            btnChangePassword.Text = "✓ Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // A02ForgotPassword
            // 
            lblFPTitleIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblFPTitleIcon.ForeColor = Color.FromArgb(44, 30, 20);
            lblFPTitleIcon.Location = new Point(4, 0);
            lblFPTitleIcon.Size = new Size(25, 25);
            lblFPTitleIcon.Text = "\uE8D7";
            lblFPTitleIcon.TextAlign = ContentAlignment.MiddleCenter;
            stepOne.Controls.Add(lblFPTitleIcon);
            lblRPTitleIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblRPTitleIcon.ForeColor = Color.FromArgb(44, 30, 20);
            lblRPTitleIcon.Location = new Point(4, 0);
            lblRPTitleIcon.Size = new Size(25, 25);
            lblRPTitleIcon.Text = "\uE72E";
            lblRPTitleIcon.TextAlign = ContentAlignment.MiddleCenter;
            stepTwo.Controls.Add(lblRPTitleIcon);
            divider1.BackColor = Color.FromArgb(232, 223, 213);
            divider1.Location = new Point(4, 52);
            divider1.Size = new Size(432, 1);
            stepOne.Controls.Add(divider1);
            divider2.BackColor = Color.FromArgb(232, 223, 213);
            divider2.Location = new Point(4, 226);
            divider2.Size = new Size(432, 1);
            stepOne.Controls.Add(divider2);
            divider3.BackColor = Color.FromArgb(232, 223, 213);
            divider3.Location = new Point(4, 52);
            divider3.Size = new Size(432, 1);
            stepTwo.Controls.Add(divider3);
            divider4.BackColor = Color.FromArgb(232, 223, 213);
            divider4.Location = new Point(4, 226);
            divider4.Size = new Size(432, 1);
            stepTwo.Controls.Add(divider4);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(504, 346);
            Controls.Add(pnlMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(6, 6, 6, 6);
            Name = "A02ForgotPassword";
            Padding = new Padding(16);
            ForeColor = Color.FromArgb(44, 30, 20);
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quên mật khẩu";
            pnlMain.ResumeLayout(false);
            stepOne.ResumeLayout(false);
            stepOne.PerformLayout();
            pnlFPUsername.ResumeLayout(false);
            pnlFPUsername.PerformLayout();
            pnlFPContact.ResumeLayout(false);
            pnlFPContact.PerformLayout();
            stepTwo.ResumeLayout(false);
            stepTwo.PerformLayout();
            pnlNewPwd.ResumeLayout(false);
            pnlNewPwd.PerformLayout();
            pnlConfirmPwd.ResumeLayout(false);
            pnlConfirmPwd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // Field declarations
        private RoundedPanel pnlMain;
        private System.Windows.Forms.Panel stepOne;
        private System.Windows.Forms.Label lblFPTitle;
        private System.Windows.Forms.Label lblFPSubtitle;
        private System.Windows.Forms.Label lblFPUsernameLabel;
        private RoundedPanel pnlFPUsername;
        private System.Windows.Forms.TextBox txtFPUsername;
        private System.Windows.Forms.Label lblFPContactLabel;
        private RoundedPanel pnlFPContact;
        private System.Windows.Forms.TextBox txtFPContact;
        private RoundedButton btnCancel;
        private RoundedButton btnSendOTP;
        private System.Windows.Forms.Panel stepTwo;
        private System.Windows.Forms.Label lblRPTitle;
        private System.Windows.Forms.Label lblRPSubtitle;
        private System.Windows.Forms.Label lblNewPwdLabel;
        private RoundedPanel pnlNewPwd;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button btnToggleNewPwd;
        private System.Windows.Forms.Label lblConfirmPwdLabel;
        private RoundedPanel pnlConfirmPwd;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnToggleConfirmPwd;
        private RoundedButton btnBack;
        private RoundedButton btnChangePassword;
        private Label lblFPTitleIcon;
        private Label lblRPTitleIcon;
        private Panel divider1;
        private Panel divider2;
        private Panel divider3;
        private Panel divider4;
    }
}
