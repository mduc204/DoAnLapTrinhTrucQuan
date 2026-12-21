using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    partial class dlgOTP
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Controls
        private System.Windows.Forms.Label lblOTPTitle;
        private System.Windows.Forms.Label lblOTPSubtitle;
        private System.Windows.Forms.Panel pnlOTPBoxes;
        private System.Windows.Forms.TextBox otpBox0;
        private System.Windows.Forms.TextBox otpBox1;
        private System.Windows.Forms.TextBox otpBox2;
        private System.Windows.Forms.TextBox otpBox3;
        private System.Windows.Forms.TextBox otpBox4;
        private System.Windows.Forms.TextBox otpBox5;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.LinkLabel lnkResend;
        private System.Windows.Forms.Panel pnlButtons;
        private RoundedButton btnCancel;
        private RoundedButton btnConfirm;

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
            pnlCard = new RoundedPanel();
            pnlCard.SuspendLayout();
            lblOTPTitleIcon = new Label();
            divider1 = new Panel();
            divider2 = new Panel();
            this.components = new System.ComponentModel.Container();
            this.lblOTPTitle = new System.Windows.Forms.Label();
            this.lblOTPSubtitle = new System.Windows.Forms.Label();
            this.pnlOTPBoxes = new System.Windows.Forms.Panel();
            this.otpBox0 = new System.Windows.Forms.TextBox();
            this.otpBox1 = new System.Windows.Forms.TextBox();
            this.otpBox2 = new System.Windows.Forms.TextBox();
            this.otpBox3 = new System.Windows.Forms.TextBox();
            this.otpBox4 = new System.Windows.Forms.TextBox();
            this.otpBox5 = new System.Windows.Forms.TextBox();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.lnkResend = new System.Windows.Forms.LinkLabel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new RoundedButton();
            this.btnConfirm = new RoundedButton();

            this.pnlOTPBoxes.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblOTPTitle
            // 
            this.lblOTPTitle.AutoSize = true;
            this.lblOTPTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblOTPTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 20);
            this.lblOTPTitle.Location = new Point(48, 16);
            this.lblOTPTitle.Name = "lblOTPTitle";
            this.lblOTPTitle.Size = new System.Drawing.Size(150, 30);
            this.lblOTPTitle.TabIndex = 0;
            this.lblOTPTitle.Text = "Nhập mã OTP";

            // 
            // lblOTPSubtitle
            // 
            this.lblOTPSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOTPSubtitle.ForeColor = System.Drawing.Color.FromArgb(126, 110, 101);
            this.lblOTPSubtitle.Location = new System.Drawing.Point(20, 43);
            this.lblOTPSubtitle.Name = "lblOTPSubtitle";
            this.lblOTPSubtitle.Size = new System.Drawing.Size(392, 32);
            this.lblOTPSubtitle.TabIndex = 1;
            this.lblOTPSubtitle.Text = "Mã gồm 6 số đã được gửi đến\nemail đã đăng ký";

            // 
            // pnlOTPBoxes
            // 
            this.pnlOTPBoxes.BackColor = System.Drawing.Color.Transparent;
            this.pnlOTPBoxes.Controls.Add(this.otpBox0);
            this.pnlOTPBoxes.Controls.Add(this.otpBox1);
            this.pnlOTPBoxes.Controls.Add(this.otpBox2);
            this.pnlOTPBoxes.Controls.Add(this.otpBox3);
            this.pnlOTPBoxes.Controls.Add(this.otpBox4);
            this.pnlOTPBoxes.Controls.Add(this.otpBox5);
            this.pnlOTPBoxes.Location = new System.Drawing.Point(20, 99);
            this.pnlOTPBoxes.Name = "pnlOTPBoxes";
            this.pnlOTPBoxes.Size = new System.Drawing.Size(392, 54);
            this.pnlOTPBoxes.TabIndex = 2;

            // 
            // otpBox0
            // 
            this.otpBox0.BackColor = System.Drawing.Color.White;
            this.otpBox0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox0.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox0.Location = new System.Drawing.Point(18, 2);
            this.otpBox0.MaxLength = 1;
            this.otpBox0.Name = "otpBox0";
            this.otpBox0.Size = new System.Drawing.Size(48, 48);
            this.otpBox0.TabIndex = 0;
            this.otpBox0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox0.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox0.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // otpBox1
            // 
            this.otpBox1.BackColor = System.Drawing.Color.White;
            this.otpBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox1.Location = new System.Drawing.Point(78, 2);
            this.otpBox1.MaxLength = 1;
            this.otpBox1.Name = "otpBox1";
            this.otpBox1.Size = new System.Drawing.Size(48, 48);
            this.otpBox1.TabIndex = 1;
            this.otpBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox1.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // otpBox2
            // 
            this.otpBox2.BackColor = System.Drawing.Color.White;
            this.otpBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox2.Location = new System.Drawing.Point(138, 2);
            this.otpBox2.MaxLength = 1;
            this.otpBox2.Name = "otpBox2";
            this.otpBox2.Size = new System.Drawing.Size(48, 48);
            this.otpBox2.TabIndex = 2;
            this.otpBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox2.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // otpBox3
            // 
            this.otpBox3.BackColor = System.Drawing.Color.White;
            this.otpBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox3.Location = new System.Drawing.Point(198, 2);
            this.otpBox3.MaxLength = 1;
            this.otpBox3.Name = "otpBox3";
            this.otpBox3.Size = new System.Drawing.Size(48, 48);
            this.otpBox3.TabIndex = 3;
            this.otpBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox3.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // otpBox4
            // 
            this.otpBox4.BackColor = System.Drawing.Color.White;
            this.otpBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox4.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox4.Location = new System.Drawing.Point(258, 2);
            this.otpBox4.MaxLength = 1;
            this.otpBox4.Name = "otpBox4";
            this.otpBox4.Size = new System.Drawing.Size(48, 48);
            this.otpBox4.TabIndex = 4;
            this.otpBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox4.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // otpBox5
            // 
            this.otpBox5.BackColor = System.Drawing.Color.White;
            this.otpBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.otpBox5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.otpBox5.Location = new System.Drawing.Point(318, 2);
            this.otpBox5.MaxLength = 1;
            this.otpBox5.Name = "otpBox5";
            this.otpBox5.Size = new System.Drawing.Size(48, 48);
            this.otpBox5.TabIndex = 5;
            this.otpBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.otpBox5.TextChanged += new System.EventHandler(this.OtpBox_TextChanged);
            this.otpBox5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OtpBox_KeyDown);

            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCountdown.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblCountdown.Location = new System.Drawing.Point(20, 161);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(120, 15);
            this.lblCountdown.TabIndex = 3;
            this.lblCountdown.Text = "Mã hết hạn sau 05:00";

            // 
            // lnkResend
            // 
            this.lnkResend.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lnkResend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkResend.LinkColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lnkResend.Location = new System.Drawing.Point(242, 161);
            this.lnkResend.Name = "lnkResend";
            this.lnkResend.Size = new System.Drawing.Size(170, 24);
            this.lnkResend.TabIndex = 4;
            this.lnkResend.TabStop = true;
            this.lnkResend.Text = "Gửi lại mã";
            this.lnkResend.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkResend_LinkClicked);

            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnConfirm);
            this.pnlButtons.Location = new System.Drawing.Point(20, 212);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(392, 42);
            this.pnlButtons.TabIndex = 5;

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
            btnCancel.Location = new Point(132, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(111, 78, 55);
            btnConfirm.BorderColor = Color.FromArgb(111, 78, 55);
            btnConfirm.BorderWidth = 1;
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.HoverColor = Color.FromArgb(91, 63, 43);
            btnConfirm.Location = new Point(252, 0);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(140, 38);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "✓ Xác nhận";
            btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);

            // 
            // A02_2OTP
            // 
            Padding = new Padding(16);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(12);
            Controls.Add(pnlCard);
            lblOTPTitleIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lblOTPTitleIcon.ForeColor = Color.FromArgb(44, 30, 20);
            lblOTPTitleIcon.Location = new Point(20, 16);
            lblOTPTitleIcon.Size = new Size(25, 25);
            lblOTPTitleIcon.Text = "\uE72E";
            lblOTPTitleIcon.TextAlign = ContentAlignment.MiddleCenter;
            pnlCard.Controls.Add(lblOTPTitleIcon);
            divider1.BackColor = Color.FromArgb(232, 223, 213);
            divider1.Location = new Point(20, 82);
            divider1.Size = new Size(392, 1);
            pnlCard.Controls.Add(divider1);
            divider2.BackColor = Color.FromArgb(232, 223, 213);
            divider2.Location = new Point(20, 194);
            divider2.Size = new Size(392, 1);
            pnlCard.Controls.Add(divider2);
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 246, 240);
            this.ClientSize = new System.Drawing.Size(464, 308);
            pnlCard.Controls.Add(this.lblOTPTitle);
            pnlCard.Controls.Add(this.lblOTPSubtitle);
            pnlCard.Controls.Add(this.pnlOTPBoxes);
            pnlCard.Controls.Add(this.lblCountdown);
            pnlCard.Controls.Add(this.lnkResend);
            pnlCard.Controls.Add(this.pnlButtons);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "A02_2OTP";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xác nhận OTP";

            this.pnlOTPBoxes.ResumeLayout(false);
            this.pnlOTPBoxes.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private RoundedPanel pnlCard;
        private Label lblOTPTitleIcon;
        private Panel divider1;
        private Panel divider2;
    }
}
