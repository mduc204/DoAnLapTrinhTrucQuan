using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.Forms
{
    partial class dlgAddEmployee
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
            pnlCard = new RoundedPanel();
            pnlCard.SuspendLayout();
            lbTieudeIcon = new Label();
            divider1 = new Panel();
            divider2 = new Panel();
            pnlFooter = new Panel();
            button1 = new RoundedButton();
            btnHuy = new RoundedButton();
            pnlHeader = new Panel();
            lbPhu = new Label();
            lbTieude = new Label();
            pnlBody = new Panel();
            tlpForm = new TableLayoutPanel();
            lbNgaynhanviec = new Label();
            lbManv = new Label();
            tbManv = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            pnlHoten = new Panel();
            tbHoten = new TextBox();
            label2 = new Label();
            tbSDT = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            lbVaitro = new Label();
            cbVaitro = new ComboBox();
            lbTaikhoanbaomat = new Label();
            label4 = new Label();
            label5 = new Label();
            pnlUsername = new Panel();
            tbTendangnhap = new TextBox();
            pnlPassword = new Panel();
            tbMatkhau = new TextBox();
            pnlSDT = new Panel();
            pnlEmail = new Panel();
            pnlFooter.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            tlpForm.SuspendLayout();
            pnlHoten.SuspendLayout();
            pnlUsername.SuspendLayout();
            pnlPassword.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(button1);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(12, 486);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(580, 70);
            pnlFooter.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(111, 78, 55);
            button1.BorderColor = Color.FromArgb(111, 78, 55);
            button1.BorderWidth = 1;
            button1.Cursor = Cursors.Hand;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.HoverColor = Color.FromArgb(91, 63, 43);
            button1.Location = new Point(422, 18);
            button1.Name = "button1";
            button1.Size = new Size(150, 38);
            button1.TabIndex = 4;
            button1.Text = "💾 Lưu nhân viên";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(240, 236, 232);
            btnHuy.BorderColor = Color.FromArgb(200, 190, 180);
            btnHuy.BorderWidth = 1;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(111, 78, 55);
            btnHuy.HoverColor = Color.FromArgb(225, 218, 210);
            btnHuy.Location = new Point(302, 18);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 38);
            btnHuy.TabIndex = 3;
            btnHuy.Text = "Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lbPhu);
            pnlHeader.Controls.Add(lbTieude);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(12, 12);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(580, 58);
            pnlHeader.TabIndex = 1;
            // 
            // lbPhu
            // 
            lbPhu.AutoSize = true;
            lbPhu.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbPhu.ForeColor = Color.FromArgb(126, 110, 101);
            lbPhu.Location = new Point(9, 31);
            lbPhu.Name = "lbPhu";
            lbPhu.Size = new Size(287, 20);
            lbPhu.TabIndex = 1;
            lbPhu.Text = "Điền thông tin để thêm hồ sơ và tài khoản";
            // 
            // lbTieude
            // 
            lbTieude.AutoSize = true;
            lbTieude.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lbTieude.ForeColor = Color.FromArgb(44, 30, 20);
            lbTieude.Location = new Point(36, 4);
            lbTieude.Name = "lbTieude";
            lbTieude.Size = new Size(238, 32);
            lbTieude.TabIndex = 0;
            lbTieude.Text = "Thêm nhân viên mới";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(tlpForm);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(12, 70);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(5, 6, 5, 6);
            pnlBody.Size = new Size(580, 416);
            pnlBody.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.AutoScroll = true;
            tlpForm.ColumnCount = 2;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpForm.Controls.Add(lbNgaynhanviec, 1, 0);
            tlpForm.Controls.Add(lbManv, 0, 0);
            tlpForm.Controls.Add(tbManv, 0, 1);
            tlpForm.Controls.Add(dateTimePicker1, 1, 1);
            tlpForm.Controls.Add(label1, 0, 2);
            tlpForm.Controls.Add(pnlHoten, 0, 3);
            tlpForm.Controls.Add(label2, 0, 4);
            tlpForm.Controls.Add(tbSDT, 0, 5);
            tlpForm.Controls.Add(label3, 0, 6);
            tlpForm.Controls.Add(textBox1, 0, 7);
            tlpForm.Controls.Add(lbVaitro, 0, 8);
            tlpForm.Controls.Add(cbVaitro, 0, 9);
            tlpForm.Controls.Add(lbTaikhoanbaomat, 0, 10);
            tlpForm.Controls.Add(label4, 0, 11);
            tlpForm.Controls.Add(label5, 1, 11);
            tlpForm.Controls.Add(pnlUsername, 0, 12);
            tlpForm.Controls.Add(pnlPassword, 1, 12);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Font = new Font("Segoe UI", 10F);
            tlpForm.Location = new Point(5, 6);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 13;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.Size = new Size(570, 404);
            tlpForm.TabIndex = 0;
            // 
            // lbNgaynhanviec
            // 
            lbNgaynhanviec.AutoSize = true;
            lbNgaynhanviec.Dock = DockStyle.Fill;
            lbNgaynhanviec.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbNgaynhanviec.ForeColor = Color.FromArgb(44, 30, 20);
            lbNgaynhanviec.Location = new Point(291, 0);
            lbNgaynhanviec.Name = "lbNgaynhanviec";
            lbNgaynhanviec.Size = new Size(282, 42);
            lbNgaynhanviec.TabIndex = 3;
            lbNgaynhanviec.Text = "Ngày nhận việc";
            lbNgaynhanviec.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lbManv
            // 
            lbManv.AutoSize = true;
            lbManv.Dock = DockStyle.Fill;
            lbManv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbManv.ForeColor = Color.FromArgb(44, 30, 20);
            lbManv.Location = new Point(3, 0);
            lbManv.Name = "lbManv";
            lbManv.Size = new Size(282, 42);
            lbManv.TabIndex = 2;
            lbManv.Text = "Mã nhân viên";
            lbManv.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tbManv
            // 
            tbManv.BackColor = Color.FromArgb(250, 246, 240);
            tbManv.Dock = DockStyle.Fill;
            tbManv.Font = new Font("Segoe UI", 10F);
            tbManv.ForeColor = Color.FromArgb(44, 22, 14);
            tbManv.Location = new Point(3, 45);
            tbManv.Name = "tbManv";
            tbManv.ReadOnly = true;
            tbManv.Size = new Size(282, 32);
            tbManv.TabIndex = 7;
            tbManv.TabStop = false;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            dateTimePicker1.Dock = DockStyle.Fill;
            dateTimePicker1.Font = new Font("Segoe UI Semibold", 10F);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(291, 45);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(282, 30);
            dateTimePicker1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(44, 30, 20);
            label1.Location = new Point(3, 94);
            label1.Name = "label1";
            label1.Size = new Size(282, 42);
            label1.TabIndex = 4;
            label1.Text = "Họ và tên nhân viên (*)";
            label1.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlHoten
            // 
            pnlHoten.BackColor = Color.White;
            tlpForm.SetColumnSpan(pnlHoten, 2);
            pnlHoten.Controls.Add(tbHoten);
            pnlHoten.Dock = DockStyle.Fill;
            pnlHoten.Location = new Point(3, 138);
            pnlHoten.Margin = new Padding(3, 2, 3, 2);
            pnlHoten.Name = "pnlHoten";
            pnlHoten.Size = new Size(570, 36);
            pnlHoten.TabIndex = 9;
            // 
            // tbHoten
            // 
            tbHoten.BackColor = SystemColors.Window;
            tbHoten.Dock = DockStyle.Fill;
            tbHoten.Font = new Font("Segoe UI", 10F);
            tbHoten.Location = new Point(0, 0);
            tbHoten.Margin = new Padding(0);
            tbHoten.Name = "tbHoten";
            tbHoten.PlaceholderText = "Nhập họ và tên";
            tbHoten.Size = new Size(570, 36);
            tbHoten.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(44, 30, 20);
            label2.Location = new Point(3, 176);
            label2.Name = "label2";
            label2.Size = new Size(282, 42);
            label2.TabIndex = 5;
            label2.Text = "Số điện thoại (*)";
            label2.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tbSDT
            // 
            tbSDT.BackColor = SystemColors.Window;
            tlpForm.SetColumnSpan(tbSDT, 2);
            tbSDT.Dock = DockStyle.Fill;
            tbSDT.Font = new Font("Segoe UI", 10F);
            tbSDT.Location = new Point(3, 222);
            tbSDT.Margin = new Padding(3, 4, 3, 4);
            tbSDT.Name = "tbSDT";
            tbSDT.PlaceholderText = "09xx xxx xxx";
            tbSDT.Size = new Size(570, 32);
            tbSDT.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(44, 30, 20);
            label3.Location = new Point(3, 258);
            label3.Name = "label3";
            label3.Size = new Size(282, 42);
            label3.TabIndex = 6;
            label3.Text = "Email công việc";
            label3.TextAlign = ContentAlignment.BottomLeft;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Window;
            tlpForm.SetColumnSpan(textBox1, 2);
            textBox1.Dock = DockStyle.Fill;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(3, 304);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "ten@moccafe.vn";
            textBox1.Size = new Size(570, 32);
            textBox1.TabIndex = 11;
            // 
            // lbVaitro
            // 
            lbVaitro.AutoSize = true;
            lbVaitro.Dock = DockStyle.Fill;
            lbVaitro.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbVaitro.ForeColor = Color.FromArgb(44, 30, 20);
            lbVaitro.Location = new Point(3, 340);
            lbVaitro.Name = "lbVaitro";
            lbVaitro.Size = new Size(282, 42);
            lbVaitro.TabIndex = 12;
            lbVaitro.Text = "Vai trò (*)";
            lbVaitro.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbVaitro
            // 
            tlpForm.SetColumnSpan(cbVaitro, 2);
            cbVaitro.Dock = DockStyle.Fill;
            cbVaitro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVaitro.FormattingEnabled = true;
            cbVaitro.Items.AddRange(new object[] { "Phục vụ", "Thu ngân", "Quản kho", "Pha chế", "Quản lý" });
            cbVaitro.Location = new Point(3, 385);
            cbVaitro.Name = "cbVaitro";
            cbVaitro.Size = new Size(570, 36);
            cbVaitro.TabIndex = 13;
            // 
            // lbTaikhoanbaomat
            // 
            lbTaikhoanbaomat.AutoSize = true;
            lbTaikhoanbaomat.Dock = DockStyle.Fill;
            lbTaikhoanbaomat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbTaikhoanbaomat.ForeColor = Color.FromArgb(44, 30, 20);
            lbTaikhoanbaomat.Location = new Point(3, 434);
            lbTaikhoanbaomat.Name = "lbTaikhoanbaomat";
            lbTaikhoanbaomat.Size = new Size(282, 45);
            lbTaikhoanbaomat.TabIndex = 14;
            lbTaikhoanbaomat.Text = "Tài khoản và bảo mật";
            lbTaikhoanbaomat.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(44, 30, 20);
            label4.Location = new Point(3, 479);
            label4.Name = "label4";
            label4.Size = new Size(282, 45);
            label4.TabIndex = 15;
            label4.Text = "Tên đăng nhập (*)";
            label4.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(44, 30, 20);
            label5.Location = new Point(291, 479);
            label5.Name = "label5";
            label5.Size = new Size(282, 45);
            label5.TabIndex = 16;
            label5.Text = "Mật khẩu (*)";
            label5.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlUsername
            // 
            pnlUsername.BackColor = Color.White;
            pnlUsername.Controls.Add(tbTendangnhap);
            pnlUsername.Dock = DockStyle.Fill;
            pnlUsername.Location = new Point(3, 528);
            pnlUsername.Margin = new Padding(3, 4, 3, 4);
            pnlUsername.Name = "pnlUsername";
            pnlUsername.Size = new Size(282, 65);
            pnlUsername.TabIndex = 17;
            // 
            // tbTendangnhap
            // 
            tbTendangnhap.BackColor = SystemColors.Window;
            tbTendangnhap.Dock = DockStyle.Fill;
            tbTendangnhap.Font = new Font("Segoe UI", 10F);
            tbTendangnhap.Location = new Point(0, 0);
            tbTendangnhap.Margin = new Padding(0);
            tbTendangnhap.Name = "tbTendangnhap";
            tbTendangnhap.PlaceholderText = "vd: hung.nv";
            tbTendangnhap.Size = new Size(282, 32);
            tbTendangnhap.TabIndex = 17;
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.White;
            pnlPassword.Controls.Add(tbMatkhau);
            pnlPassword.Dock = DockStyle.Fill;
            pnlPassword.Location = new Point(291, 528);
            pnlPassword.Margin = new Padding(3, 4, 3, 4);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(282, 65);
            pnlPassword.TabIndex = 18;
            // 
            // tbMatkhau
            // 
            tbMatkhau.BackColor = SystemColors.Window;
            tbMatkhau.Dock = DockStyle.Fill;
            tbMatkhau.Font = new Font("Segoe UI", 10F);
            tbMatkhau.Location = new Point(0, 0);
            tbMatkhau.Margin = new Padding(0);
            tbMatkhau.Name = "tbMatkhau";
            tbMatkhau.PasswordChar = '●';
            tbMatkhau.PlaceholderText = "Tối thiểu 6 ký tự";
            tbMatkhau.Size = new Size(282, 32);
            tbMatkhau.TabIndex = 18;
            // 
            // pnlSDT
            // 
            pnlSDT.BackColor = Color.White;
            pnlSDT.Dock = DockStyle.Fill;
            pnlSDT.Location = new Point(3, 223);
            pnlSDT.Margin = new Padding(3, 4, 3, 4);
            pnlSDT.Name = "pnlSDT";
            pnlSDT.Size = new Size(570, 32);
            pnlSDT.TabIndex = 10;
            // 
            // pnlEmail
            // 
            pnlEmail.BackColor = Color.White;
            pnlEmail.Dock = DockStyle.Fill;
            pnlEmail.Location = new Point(3, 305);
            pnlEmail.Margin = new Padding(3, 4, 3, 4);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Size = new Size(570, 30);
            pnlEmail.TabIndex = 11;
            // 
            // FrmThemNhanVien
            // 
            Padding = new Padding(16);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(12);
            Controls.Add(pnlCard);
            lbTieudeIcon.Font = new Font("Segoe MDL2 Assets", 13F);
            lbTieudeIcon.ForeColor = Color.FromArgb(44, 30, 20);
            lbTieudeIcon.Location = new Point(8, 4);
            lbTieudeIcon.Size = new Size(25, 25);
            lbTieudeIcon.Text = "\uE8FA";
            lbTieudeIcon.TextAlign = ContentAlignment.MiddleCenter;
            pnlHeader.Controls.Add(lbTieudeIcon);
            divider1.BackColor = Color.FromArgb(232, 223, 213);
            divider1.Location = new Point(8, 56);
            divider1.Size = new Size(564, 1);
            pnlHeader.Controls.Add(divider1);
            divider2.BackColor = Color.FromArgb(232, 223, 213);
            divider2.Location = new Point(8, 0);
            divider2.Size = new Size(564, 1);
            pnlFooter.Controls.Add(divider2);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 246, 240);
            ClientSize = new Size(636, 600);
            pnlCard.Controls.Add(pnlBody);
            pnlCard.Controls.Add(pnlHeader);
            pnlCard.Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmThemNhanVien";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm nhân viên mới";
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            pnlHoten.ResumeLayout(false);
            pnlHoten.PerformLayout();
            pnlUsername.ResumeLayout(false);
            pnlUsername.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFooter;
        private Panel pnlHeader;
        private Label lbTieude;
        private Panel pnlBody;
        private Label lbPhu;
        private RoundedButton button1;
        private RoundedButton btnHuy;
        private TableLayoutPanel tlpForm;
        private Label lbNgaynhanviec;
        private Label lbManv;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox tbManv;
        private DateTimePicker dateTimePicker1;
        private TextBox tbHoten;
        private TextBox tbSDT;
        private TextBox textBox1;
        private Label lbVaitro;
        private ComboBox cbVaitro;
        private Label lbTaikhoanbaomat;
        private Label label4;
        private Label label5;
        private TextBox tbTendangnhap;
        private TextBox tbMatkhau;
        private Panel pnlHoten;
        private Panel pnlSDT;
        private Panel pnlEmail;
        private Panel pnlUsername;
        private Panel pnlPassword;
        private RoundedPanel pnlCard;
        private Label lbTieudeIcon;
        private Panel divider1;
        private Panel divider2;
    }
}
