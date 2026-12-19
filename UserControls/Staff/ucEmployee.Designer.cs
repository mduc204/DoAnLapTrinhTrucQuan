using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    partial class ucEmployee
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lbQuanlynhanvien = new Label();
            btnThemnhanvien = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            btnXuatexcelnhanvien = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            pnlDanhsachnhanvien = new Panel();
            dgvNhanvien = new DataGridView();
            MaNV = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            VaiTro = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            pnlSearchnhanvien = new Panel();
            tlpFilter = new TableLayoutPanel();
            tbSearch = new RoundedTextBox();
            pnlVaitro = new RoundedPanel();
            cbVaitro = new ComboBox();
            lbVaitro = new Label();
            pnlTrangthai = new RoundedPanel();
            cbTrangthai = new ComboBox();
            lbTrangthai = new Label();
            pnlChinhsua = new Panel();
            tbUsername = new TextBox();
            btnHuy = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            btnKhoa = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            btnLuu = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            btnDatlaimatkhau = new DoAnLapTrinhTrucQuan.Helpers.RoundedButton();
            lbTendangnhap = new Label();
            lbTaikhoanvabaomat = new Label();
            tbVaitro = new ComboBox();
            lbVaitrochinhsua = new Label();
            tbEmail = new TextBox();
            lbEmail = new Label();
            textBox2 = new TextBox();
            lbSDT = new Label();
            tbHoten = new TextBox();
            lbHoten = new Label();
            dateTimePicker1 = new DateTimePicker();
            tbManhanvien = new TextBox();
            lvNgaynhanviec = new Label();
            lbManv = new Label();
            pnlHeaderchinhsua = new Panel();
            picAvt = new PictureBox();
            LbTennvmain = new Label();
            lbManvmain = new Label();
            pnlTongnhanvien = new Panel();
            picTongnhanvien = new PictureBox();
            lbNhanvientong = new Label();
            lbSoluongtongnhanvien = new Label();
            lbTongnhanvien = new Label();
            pnlDanglamviec = new Panel();
            picDanglamviec = new PictureBox();
            lbNhanvienlamviec = new Label();
            label1 = new Label();
            lbDanglamviec = new Label();
            pnlTrong = new Panel();
            pnlDanhsachnhanvien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanvien).BeginInit();
            pnlSearchnhanvien.SuspendLayout();
            tlpFilter.SuspendLayout();
            pnlVaitro.SuspendLayout();
            pnlTrangthai.SuspendLayout();
            pnlChinhsua.SuspendLayout();
            pnlHeaderchinhsua.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvt).BeginInit();
            pnlTongnhanvien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTongnhanvien).BeginInit();
            pnlDanglamviec.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDanglamviec).BeginInit();
            SuspendLayout();
            // 
            // lbQuanlynhanvien
            // 
            lbQuanlynhanvien.AutoSize = true;
            lbQuanlynhanvien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lbQuanlynhanvien.ForeColor = Color.FromArgb(39, 19, 16);
            lbQuanlynhanvien.Location = new Point(18, 25);
            lbQuanlynhanvien.Name = "lbQuanlynhanvien";
            lbQuanlynhanvien.Size = new Size(245, 37);
            lbQuanlynhanvien.TabIndex = 4;
            lbQuanlynhanvien.Text = "Quản lý nhân viên";
            // 
            // btnThemnhanvien
            // 
            btnThemnhanvien.BackColor = Color.FromArgb(62, 39, 35);
            btnThemnhanvien.FlatAppearance.BorderSize = 0;
            btnThemnhanvien.FlatStyle = FlatStyle.Flat;
            btnThemnhanvien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThemnhanvien.ForeColor = Color.White;
            btnThemnhanvien.Image = Properties.Resources.icThemnhanvien;
            btnThemnhanvien.Location = new Point(1259, 25);
            btnThemnhanvien.Name = "btnThemnhanvien";
            btnThemnhanvien.Size = new Size(205, 43);
            btnThemnhanvien.TabIndex = 5;
            btnThemnhanvien.Text = "Thêm nhân viên";
            btnThemnhanvien.TextAlign = ContentAlignment.MiddleRight;
            btnThemnhanvien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThemnhanvien.UseVisualStyleBackColor = false;
            btnThemnhanvien.Click += btnThemnhanvien_Click;
            // 
            // btnXuatexcelnhanvien
            // 
            btnXuatexcelnhanvien.BackColor = Color.FromArgb(255, 233, 227);
            btnXuatexcelnhanvien.FlatAppearance.BorderSize = 0;
            btnXuatexcelnhanvien.FlatStyle = FlatStyle.Flat;
            btnXuatexcelnhanvien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnXuatexcelnhanvien.ForeColor = Color.FromArgb(44, 22, 14);
            btnXuatexcelnhanvien.Image = Properties.Resources.icTaive;
            btnXuatexcelnhanvien.ImageAlign = ContentAlignment.MiddleRight;
            btnXuatexcelnhanvien.Location = new Point(1483, 26);
            btnXuatexcelnhanvien.Name = "btnXuatexcelnhanvien";
            btnXuatexcelnhanvien.Size = new Size(138, 43);
            btnXuatexcelnhanvien.TabIndex = 6;
            btnXuatexcelnhanvien.Text = "Xuất excel";
            btnXuatexcelnhanvien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXuatexcelnhanvien.UseVisualStyleBackColor = false;
            // 
            // pnlDanhsachnhanvien
            // 
            pnlDanhsachnhanvien.BackColor = Color.White;
            pnlDanhsachnhanvien.Controls.Add(dgvNhanvien);
            pnlDanhsachnhanvien.Controls.Add(pnlSearchnhanvien);
            pnlDanhsachnhanvien.Location = new Point(18, 95);
            pnlDanhsachnhanvien.Name = "pnlDanhsachnhanvien";
            pnlDanhsachnhanvien.Padding = new Padding(20);
            pnlDanhsachnhanvien.Size = new Size(1124, 641);
            pnlDanhsachnhanvien.TabIndex = 7;
            // 
            // dgvNhanvien
            // 
            dgvNhanvien.AllowUserToAddRows = false;
            dgvNhanvien.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(44, 22, 14);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(255, 217, 194);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(44, 22, 14);
            dgvNhanvien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvNhanvien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanvien.BackgroundColor = Color.White;
            dgvNhanvien.BorderStyle = BorderStyle.None;
            dgvNhanvien.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvNhanvien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 226, 218);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 22, 14);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 226, 218);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 22, 14);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvNhanvien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvNhanvien.ColumnHeadersHeight = 44;
            dgvNhanvien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNhanvien.Columns.AddRange(new DataGridViewColumn[] { MaNV, HoTen, SDT, VaiTro, TrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(255, 241, 237);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(44, 22, 14);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 217, 194);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(44, 22, 14);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvNhanvien.DefaultCellStyle = dataGridViewCellStyle3;
            dgvNhanvien.Dock = DockStyle.Fill;
            dgvNhanvien.EnableHeadersVisualStyles = false;
            dgvNhanvien.Location = new Point(20, 84);
            dgvNhanvien.MultiSelect = false;
            dgvNhanvien.Name = "dgvNhanvien";
            dgvNhanvien.ReadOnly = true;
            dgvNhanvien.RowHeadersVisible = false;
            dgvNhanvien.RowHeadersWidth = 51;
            dgvNhanvien.RowTemplate.Height = 56;
            dgvNhanvien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanvien.Size = new Size(1084, 537);
            dgvNhanvien.TabIndex = 1;
            // 
            // MaNV
            // 
            MaNV.HeaderText = "MÃ NV";
            MaNV.MinimumWidth = 6;
            MaNV.Name = "MaNV";
            MaNV.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.HeaderText = "HỌ VÀ TÊN";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // SDT
            // 
            SDT.HeaderText = "SỐ ĐIỆN THOẠI";
            SDT.MinimumWidth = 6;
            SDT.Name = "SDT";
            SDT.ReadOnly = true;
            // 
            // VaiTro
            // 
            VaiTro.HeaderText = "VAI TRÒ";
            VaiTro.MinimumWidth = 6;
            VaiTro.Name = "VaiTro";
            VaiTro.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "TRẠNG THÁI";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // pnlSearchnhanvien
            // 
            pnlSearchnhanvien.BackColor = UIHelper.BgMain;
            pnlSearchnhanvien.Controls.Add(tlpFilter);
            pnlSearchnhanvien.Dock = DockStyle.Top;
            pnlSearchnhanvien.Location = new Point(20, 20);
            pnlSearchnhanvien.Name = "pnlSearchnhanvien";
            pnlSearchnhanvien.Padding = new Padding(8);
            pnlSearchnhanvien.Size = new Size(1084, 64);
            pnlSearchnhanvien.TabIndex = 0;
            // 
            // tlpFilter
            // 
            tlpFilter.ColumnCount = 3;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 275F));
            tlpFilter.Controls.Add(tbSearch, 0, 0);
            tlpFilter.Controls.Add(pnlVaitro, 1, 0);
            tlpFilter.Controls.Add(pnlTrangthai, 2, 0);
            tlpFilter.Dock = DockStyle.Fill;
            tlpFilter.Location = new Point(10, 10);
            tlpFilter.Name = "tlpFilter";
            tlpFilter.RowCount = 1;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFilter.Size = new Size(1064, 48);
            tlpFilter.TabIndex = 0;
            // 
            // tbSearch
            // 
            tbSearch.BackColor = Color.Transparent;
            tbSearch.BorderColor = UIHelper.BorderColor;
            tbSearch.BorderRadius = 8;
            tbSearch.Dock = DockStyle.Fill;
            tbSearch.FocusBorderColor = UIHelper.PrimaryCoffee;
            tbSearch.Margin = new Padding(3, 0, 10, 0);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderColor = Color.FromArgb(165, 153, 144);
            tbSearch.PlaceholderText = "🔍 Tìm theo tên, SĐT, mã NV...";
            tbSearch.PrefixIcon = null;
            tbSearch.ReadOnly = false;
            tbSearch.Size = new Size(572, 48);
            tbSearch.TabIndex = 1;
            tbSearch.TextAlign = HorizontalAlignment.Left;
            tbSearch.TextBackgroundColor = Color.White;
            // 
            // pnlVaitro
            // 
            pnlVaitro.BackColor = Color.Transparent;
            pnlVaitro.BorderColor = UIHelper.BorderColor;
            pnlVaitro.BorderRadius = 8;
            pnlVaitro.BorderWidth = 1;
            pnlVaitro.Controls.Add(cbVaitro);
            pnlVaitro.Controls.Add(lbVaitro);
            pnlVaitro.Dock = DockStyle.Fill;
            pnlVaitro.FillColor = Color.White;
            pnlVaitro.Location = new Point(585, 0);
            pnlVaitro.Margin = new Padding(3, 0, 10, 0);
            pnlVaitro.Name = "pnlVaitro";
            pnlVaitro.Padding = new Padding(12);
            pnlVaitro.Size = new Size(212, 48);
            pnlVaitro.TabIndex = 1;
            // 
            // cbVaitro
            // 
            cbVaitro.BackColor = Color.White;
            cbVaitro.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVaitro.FlatStyle = FlatStyle.Flat;
            cbVaitro.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbVaitro.ForeColor = UIHelper.TextMain;
            cbVaitro.FormattingEnabled = true;
            cbVaitro.Items.AddRange(new object[] { "Tất cả", "Nhân viên", "Quản lý" });
            cbVaitro.Location = new Point(78, 8);
            cbVaitro.Name = "cbVaitro";
            cbVaitro.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbVaitro.Size = new Size(122, 28);
            cbVaitro.TabIndex = 9;
            // 
            // lbVaitro
            // 
            lbVaitro.AutoSize = true;
            lbVaitro.BackColor = Color.Transparent;
            lbVaitro.Font = UIHelper.FontSmallBold;
            lbVaitro.ForeColor = UIHelper.BadgeGrayText;
            lbVaitro.Location = new Point(11, 14);
            lbVaitro.Name = "lbVaitro";
            lbVaitro.Size = new Size(64, 20);
            lbVaitro.TabIndex = 8;
            lbVaitro.Text = "VAI TRÒ:";
            // 
            // pnlTrangthai
            // 
            pnlTrangthai.BackColor = Color.Transparent;
            pnlTrangthai.BorderColor = UIHelper.BorderColor;
            pnlTrangthai.BorderRadius = 8;
            pnlTrangthai.BorderWidth = 1;
            pnlTrangthai.Controls.Add(cbTrangthai);
            pnlTrangthai.Controls.Add(lbTrangthai);
            pnlTrangthai.Dock = DockStyle.Fill;
            pnlTrangthai.FillColor = Color.White;
            pnlTrangthai.Location = new Point(808, 0);
            pnlTrangthai.Margin = new Padding(3, 0, 0, 0);
            pnlTrangthai.Name = "pnlTrangthai";
            pnlTrangthai.Padding = new Padding(12);
            pnlTrangthai.Size = new Size(248, 48);
            pnlTrangthai.TabIndex = 2;
            // 
            // cbTrangthai
            // 
            cbTrangthai.BackColor = Color.White;
            cbTrangthai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangthai.FlatStyle = FlatStyle.Flat;
            cbTrangthai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cbTrangthai.ForeColor = UIHelper.TextMain;
            cbTrangthai.FormattingEnabled = true;
            cbTrangthai.Items.AddRange(new object[] { "Đang làm việc", "Đã nghỉ việc", "Tạm khóa" });
            cbTrangthai.Location = new Point(108, 8);
            cbTrangthai.Name = "cbTrangthai";
            cbTrangthai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbTrangthai.Size = new Size(128, 28);
            cbTrangthai.TabIndex = 10;
            // 
            // lbTrangthai
            // 
            lbTrangthai.AutoSize = true;
            lbTrangthai.BackColor = Color.Transparent;
            lbTrangthai.Font = UIHelper.FontSmallBold;
            lbTrangthai.ForeColor = UIHelper.BadgeGrayText;
            lbTrangthai.Location = new Point(11, 14);
            lbTrangthai.Name = "lbTrangthai";
            lbTrangthai.Size = new Size(94, 20);
            lbTrangthai.TabIndex = 9;
            lbTrangthai.Text = "TRẠNG THÁI:";
            // 
            // pnlChinhsua
            // 
            pnlChinhsua.BackColor = Color.White;
            pnlChinhsua.Controls.Add(tbUsername);
            pnlChinhsua.Controls.Add(btnHuy);
            pnlChinhsua.Controls.Add(btnKhoa);
            pnlChinhsua.Controls.Add(btnLuu);
            pnlChinhsua.Controls.Add(btnDatlaimatkhau);
            pnlChinhsua.Controls.Add(lbTendangnhap);
            pnlChinhsua.Controls.Add(lbTaikhoanvabaomat);
            pnlChinhsua.Controls.Add(tbVaitro);
            pnlChinhsua.Controls.Add(lbVaitrochinhsua);
            pnlChinhsua.Controls.Add(tbEmail);
            pnlChinhsua.Controls.Add(lbEmail);
            pnlChinhsua.Controls.Add(textBox2);
            pnlChinhsua.Controls.Add(lbSDT);
            pnlChinhsua.Controls.Add(tbHoten);
            pnlChinhsua.Controls.Add(lbHoten);
            pnlChinhsua.Controls.Add(dateTimePicker1);
            pnlChinhsua.Controls.Add(tbManhanvien);
            pnlChinhsua.Controls.Add(lvNgaynhanviec);
            pnlChinhsua.Controls.Add(lbManv);
            pnlChinhsua.Controls.Add(pnlHeaderchinhsua);
            pnlChinhsua.Location = new Point(1174, 95);
            pnlChinhsua.Name = "pnlChinhsua";
            pnlChinhsua.Padding = new Padding(20);
            pnlChinhsua.Size = new Size(447, 779);
            pnlChinhsua.TabIndex = 8;
            // 
            // tbUsername
            // 
            tbUsername.BackColor = Color.FromArgb(255, 241, 237);
            tbUsername.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            tbUsername.ForeColor = Color.FromArgb(44, 22, 14);
            tbUsername.Location = new Point(20, 589);
            tbUsername.Name = "tbUsername";
            tbUsername.ReadOnly = true;
            tbUsername.Size = new Size(408, 32);
            tbUsername.TabIndex = 29;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(255, 233, 227);
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(44, 22, 14);
            btnHuy.ImageAlign = ContentAlignment.MiddleRight;
            btnHuy.Location = new Point(327, 701);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(104, 43);
            btnHuy.TabIndex = 28;
            btnHuy.Text = "Hủy";
            btnHuy.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // btnKhoa
            // 
            btnKhoa.BackColor = Color.FromArgb(255, 218, 214);
            btnKhoa.FlatAppearance.BorderSize = 0;
            btnKhoa.FlatStyle = FlatStyle.Flat;
            btnKhoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnKhoa.ForeColor = Color.FromArgb(147, 0, 10);
            btnKhoa.Image = Properties.Resources.icKhoa;
            btnKhoa.ImageAlign = ContentAlignment.MiddleRight;
            btnKhoa.Location = new Point(215, 701);
            btnKhoa.Name = "btnKhoa";
            btnKhoa.Size = new Size(106, 43);
            btnKhoa.TabIndex = 27;
            btnKhoa.Text = "Khóa";
            btnKhoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhoa.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.Black;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Image = Properties.Resources.Container__13_;
            btnLuu.ImageAlign = ContentAlignment.MiddleRight;
            btnLuu.Location = new Point(20, 701);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(189, 43);
            btnLuu.TabIndex = 26;
            btnLuu.Text = "Lưu thay đổi";
            btnLuu.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnDatlaimatkhau
            // 
            btnDatlaimatkhau.BackColor = Color.FromArgb(144, 77, 0);
            btnDatlaimatkhau.FlatAppearance.BorderSize = 0;
            btnDatlaimatkhau.FlatStyle = FlatStyle.Flat;
            btnDatlaimatkhau.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDatlaimatkhau.ForeColor = Color.White;
            btnDatlaimatkhau.Image = Properties.Resources.icDoimatkhau;
            btnDatlaimatkhau.ImageAlign = ContentAlignment.MiddleRight;
            btnDatlaimatkhau.Location = new Point(20, 637);
            btnDatlaimatkhau.Name = "btnDatlaimatkhau";
            btnDatlaimatkhau.Size = new Size(411, 43);
            btnDatlaimatkhau.TabIndex = 25;
            btnDatlaimatkhau.Text = "Đặt lại mật khẩu cho tài khoản này";
            btnDatlaimatkhau.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDatlaimatkhau.UseVisualStyleBackColor = false;
            // 
            // lbTendangnhap
            // 
            lbTendangnhap.AutoSize = true;
            lbTendangnhap.BackColor = Color.Transparent;
            lbTendangnhap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbTendangnhap.ForeColor = Color.FromArgb(80, 68, 66);
            lbTendangnhap.Location = new Point(20, 551);
            lbTendangnhap.Name = "lbTendangnhap";
            lbTendangnhap.Size = new Size(138, 25);
            lbTendangnhap.TabIndex = 23;
            lbTendangnhap.Text = "Tên đăng nhập";
            lbTendangnhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbTaikhoanvabaomat
            // 
            lbTaikhoanvabaomat.AutoSize = true;
            lbTaikhoanvabaomat.BackColor = Color.Transparent;
            lbTaikhoanvabaomat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbTaikhoanvabaomat.ForeColor = Color.FromArgb(39, 19, 16);
            lbTaikhoanvabaomat.Location = new Point(20, 517);
            lbTaikhoanvabaomat.Name = "lbTaikhoanvabaomat";
            lbTaikhoanvabaomat.Size = new Size(200, 25);
            lbTaikhoanvabaomat.TabIndex = 22;
            lbTaikhoanvabaomat.Text = "Tài khoản và bảo mật";
            lbTaikhoanvabaomat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbVaitro
            // 
            tbVaitro.DropDownStyle = ComboBoxStyle.DropDownList;
            tbVaitro.FlatStyle = FlatStyle.Flat;
            tbVaitro.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            tbVaitro.Items.AddRange(new object[] { "Nhân viên", "Quản lý" });
            tbVaitro.Location = new Point(20, 469);
            tbVaitro.Name = "tbVaitro";
            tbVaitro.Size = new Size(411, 33);
            tbVaitro.TabIndex = 21;
            // 
            // lbVaitrochinhsua
            // 
            lbVaitrochinhsua.AutoSize = true;
            lbVaitrochinhsua.BackColor = Color.Transparent;
            lbVaitrochinhsua.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbVaitrochinhsua.ForeColor = Color.FromArgb(80, 68, 66);
            lbVaitrochinhsua.Location = new Point(20, 441);
            lbVaitrochinhsua.Name = "lbVaitrochinhsua";
            lbVaitrochinhsua.Size = new Size(68, 25);
            lbVaitrochinhsua.TabIndex = 20;
            lbVaitrochinhsua.Text = "Vai trò";
            lbVaitrochinhsua.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbEmail
            // 
            tbEmail.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            tbEmail.Location = new Point(20, 390);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(411, 32);
            tbEmail.TabIndex = 19;
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.BackColor = Color.Transparent;
            lbEmail.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbEmail.ForeColor = Color.FromArgb(80, 68, 66);
            lbEmail.Location = new Point(20, 362);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(59, 25);
            lbEmail.TabIndex = 18;
            lbEmail.Text = "Email";
            lbEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            textBox2.Location = new Point(20, 312);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(411, 32);
            textBox2.TabIndex = 17;
            // 
            // lbSDT
            // 
            lbSDT.AutoSize = true;
            lbSDT.BackColor = Color.Transparent;
            lbSDT.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbSDT.ForeColor = Color.FromArgb(80, 68, 66);
            lbSDT.Location = new Point(20, 284);
            lbSDT.Name = "lbSDT";
            lbSDT.Size = new Size(125, 25);
            lbSDT.TabIndex = 16;
            lbSDT.Text = "Số điện thoại";
            lbSDT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbHoten
            // 
            tbHoten.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            tbHoten.Location = new Point(20, 232);
            tbHoten.Name = "tbHoten";
            tbHoten.Size = new Size(411, 36);
            tbHoten.TabIndex = 15;
            // 
            // lbHoten
            // 
            lbHoten.AutoSize = true;
            lbHoten.BackColor = Color.Transparent;
            lbHoten.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbHoten.ForeColor = Color.FromArgb(80, 68, 66);
            lbHoten.Location = new Point(20, 204);
            lbHoten.Name = "lbHoten";
            lbHoten.Size = new Size(184, 25);
            lbHoten.TabIndex = 14;
            lbHoten.Text = "Họ và tên nhân viên";
            lbHoten.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            dateTimePicker1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(257, 160);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(174, 32);
            dateTimePicker1.TabIndex = 13;
            // 
            // tbManhanvien
            // 
            tbManhanvien.BackColor = Color.FromArgb(255, 241, 237);
            tbManhanvien.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            tbManhanvien.ForeColor = Color.FromArgb(44, 22, 14);
            tbManhanvien.Location = new Point(20, 160);
            tbManhanvien.Name = "tbManhanvien";
            tbManhanvien.ReadOnly = true;
            tbManhanvien.Size = new Size(211, 32);
            tbManhanvien.TabIndex = 12;
            // 
            // lvNgaynhanviec
            // 
            lvNgaynhanviec.AutoSize = true;
            lvNgaynhanviec.BackColor = Color.Transparent;
            lvNgaynhanviec.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lvNgaynhanviec.ForeColor = Color.FromArgb(80, 68, 66);
            lvNgaynhanviec.Location = new Point(257, 132);
            lvNgaynhanviec.Name = "lvNgaynhanviec";
            lvNgaynhanviec.Size = new Size(145, 25);
            lvNgaynhanviec.TabIndex = 11;
            lvNgaynhanviec.Text = "Ngày nhận việc";
            lvNgaynhanviec.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbManv
            // 
            lbManv.AutoSize = true;
            lbManv.BackColor = Color.Transparent;
            lbManv.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lbManv.ForeColor = Color.FromArgb(80, 68, 66);
            lbManv.Location = new Point(20, 132);
            lbManv.Name = "lbManv";
            lbManv.Size = new Size(129, 25);
            lbManv.TabIndex = 10;
            lbManv.Text = "Mã nhân viên";
            lbManv.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderchinhsua
            // 
            pnlHeaderchinhsua.BackColor = Color.FromArgb(255, 241, 237);
            pnlHeaderchinhsua.Controls.Add(picAvt);
            pnlHeaderchinhsua.Controls.Add(LbTennvmain);
            pnlHeaderchinhsua.Controls.Add(lbManvmain);
            pnlHeaderchinhsua.Dock = DockStyle.Top;
            pnlHeaderchinhsua.Location = new Point(20, 20);
            pnlHeaderchinhsua.Name = "pnlHeaderchinhsua";
            pnlHeaderchinhsua.Size = new Size(407, 94);
            pnlHeaderchinhsua.TabIndex = 0;
            // 
            // picAvt
            // 
            picAvt.Image = Properties.Resources.Background__1_;
            picAvt.Location = new Point(20, 15);
            picAvt.Name = "picAvt";
            picAvt.Size = new Size(60, 59);
            picAvt.SizeMode = PictureBoxSizeMode.Zoom;
            picAvt.TabIndex = 5;
            picAvt.TabStop = false;
            // 
            // LbTennvmain
            // 
            LbTennvmain.AutoSize = true;
            LbTennvmain.BackColor = Color.Transparent;
            LbTennvmain.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            LbTennvmain.ForeColor = Color.FromArgb(80, 68, 66);
            LbTennvmain.Location = new Point(86, 45);
            LbTennvmain.Name = "LbTennvmain";
            LbTennvmain.Size = new Size(170, 25);
            LbTennvmain.TabIndex = 9;
            LbTennvmain.Text = "Nguyễn Văn Hưng";
            LbTennvmain.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbManvmain
            // 
            lbManvmain.AutoSize = true;
            lbManvmain.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbManvmain.ForeColor = Color.FromArgb(39, 19, 16);
            lbManvmain.Location = new Point(86, 13);
            lbManvmain.Name = "lbManvmain";
            lbManvmain.Size = new Size(91, 32);
            lbManvmain.TabIndex = 5;
            lbManvmain.Text = "NV001";
            // 
            // pnlTongnhanvien
            // 
            pnlTongnhanvien.BackColor = Color.White;
            pnlTongnhanvien.Controls.Add(picTongnhanvien);
            pnlTongnhanvien.Controls.Add(lbNhanvientong);
            pnlTongnhanvien.Controls.Add(lbSoluongtongnhanvien);
            pnlTongnhanvien.Controls.Add(lbTongnhanvien);
            pnlTongnhanvien.Location = new Point(18, 762);
            pnlTongnhanvien.Name = "pnlTongnhanvien";
            pnlTongnhanvien.Size = new Size(316, 112);
            pnlTongnhanvien.TabIndex = 9;
            // 
            // picTongnhanvien
            // 
            picTongnhanvien.Image = Properties.Resources.icTongnhanvien;
            picTongnhanvien.Location = new Point(227, 31);
            picTongnhanvien.Name = "picTongnhanvien";
            picTongnhanvien.Size = new Size(60, 60);
            picTongnhanvien.SizeMode = PictureBoxSizeMode.Zoom;
            picTongnhanvien.TabIndex = 14;
            picTongnhanvien.TabStop = false;
            // 
            // lbNhanvientong
            // 
            lbNhanvientong.AutoSize = true;
            lbNhanvientong.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNhanvientong.ForeColor = Color.FromArgb(80, 68, 66);
            lbNhanvientong.Location = new Point(66, 66);
            lbNhanvientong.Name = "lbNhanvientong";
            lbNhanvientong.Size = new Size(88, 25);
            lbNhanvientong.TabIndex = 13;
            lbNhanvientong.Text = "nhân viên";
            // 
            // lbSoluongtongnhanvien
            // 
            lbSoluongtongnhanvien.AutoSize = true;
            lbSoluongtongnhanvien.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lbSoluongtongnhanvien.ForeColor = Color.FromArgb(39, 19, 16);
            lbSoluongtongnhanvien.Location = new Point(30, 43);
            lbSoluongtongnhanvien.Name = "lbSoluongtongnhanvien";
            lbSoluongtongnhanvien.Size = new Size(46, 54);
            lbSoluongtongnhanvien.TabIndex = 12;
            lbSoluongtongnhanvien.Text = "8";
            // 
            // lbTongnhanvien
            // 
            lbTongnhanvien.AutoSize = true;
            lbTongnhanvien.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTongnhanvien.ForeColor = Color.FromArgb(80, 68, 66);
            lbTongnhanvien.Location = new Point(20, 12);
            lbTongnhanvien.Name = "lbTongnhanvien";
            lbTongnhanvien.Size = new Size(188, 31);
            lbTongnhanvien.TabIndex = 11;
            lbTongnhanvien.Text = "TỔNG NHÂN SỰ";
            // 
            // pnlDanglamviec
            // 
            pnlDanglamviec.BackColor = Color.White;
            pnlDanglamviec.Controls.Add(picDanglamviec);
            pnlDanglamviec.Controls.Add(lbNhanvienlamviec);
            pnlDanglamviec.Controls.Add(label1);
            pnlDanglamviec.Controls.Add(lbDanglamviec);
            pnlDanglamviec.Location = new Point(370, 762);
            pnlDanglamviec.Name = "pnlDanglamviec";
            pnlDanglamviec.Size = new Size(318, 112);
            pnlDanglamviec.TabIndex = 10;
            // 
            // picDanglamviec
            // 
            picDanglamviec.Image = Properties.Resources.icDanglamviec;
            picDanglamviec.Location = new Point(231, 31);
            picDanglamviec.Name = "picDanglamviec";
            picDanglamviec.Size = new Size(60, 60);
            picDanglamviec.SizeMode = PictureBoxSizeMode.Zoom;
            picDanglamviec.TabIndex = 15;
            picDanglamviec.TabStop = false;
            // 
            // lbNhanvienlamviec
            // 
            lbNhanvienlamviec.AutoSize = true;
            lbNhanvienlamviec.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbNhanvienlamviec.ForeColor = Color.FromArgb(80, 68, 66);
            lbNhanvienlamviec.Location = new Point(70, 66);
            lbNhanvienlamviec.Name = "lbNhanvienlamviec";
            lbNhanvienlamviec.Size = new Size(88, 25);
            lbNhanvienlamviec.TabIndex = 14;
            lbNhanvienlamviec.Text = "nhân viên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(39, 19, 16);
            label1.Location = new Point(29, 43);
            label1.Name = "label1";
            label1.Size = new Size(46, 54);
            label1.TabIndex = 13;
            label1.Text = "6";
            // 
            // lbDanglamviec
            // 
            lbDanglamviec.AutoSize = true;
            lbDanglamviec.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbDanglamviec.ForeColor = Color.FromArgb(80, 68, 66);
            lbDanglamviec.Location = new Point(18, 12);
            lbDanglamviec.Name = "lbDanglamviec";
            lbDanglamviec.Size = new Size(187, 31);
            lbDanglamviec.TabIndex = 12;
            lbDanglamviec.Text = "ĐANG LÀM VIỆC";
            // 
            // pnlTrong
            // 
            pnlTrong.Location = new Point(1174, 95);
            pnlTrong.Name = "pnlTrong";
            pnlTrong.Size = new Size(447, 779);
            pnlTrong.TabIndex = 11;
            // 
            // UcM05
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = UIHelper.BgMain;
            Controls.Add(pnlDanglamviec);
            Controls.Add(pnlTongnhanvien);
            Controls.Add(pnlChinhsua);
            Controls.Add(pnlDanhsachnhanvien);
            Controls.Add(btnXuatexcelnhanvien);
            Controls.Add(btnThemnhanvien);
            Controls.Add(lbQuanlynhanvien);
            Controls.Add(pnlTrong);
            Name = "UcM05";
            Size = new Size(1662, 963);
            pnlDanhsachnhanvien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanvien).EndInit();
            pnlSearchnhanvien.ResumeLayout(false);
            tlpFilter.ResumeLayout(false);
            pnlVaitro.ResumeLayout(false);
            pnlTrangthai.ResumeLayout(false);
            pnlChinhsua.ResumeLayout(false);
            pnlChinhsua.PerformLayout();
            pnlHeaderchinhsua.ResumeLayout(false);
            pnlHeaderchinhsua.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvt).EndInit();
            pnlTongnhanvien.ResumeLayout(false);
            pnlTongnhanvien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTongnhanvien).EndInit();
            pnlDanglamviec.ResumeLayout(false);
            pnlDanglamviec.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDanglamviec).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbQuanlynhanvien;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnThemnhanvien;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnXuatexcelnhanvien;
        private Panel pnlDanhsachnhanvien;
        private Panel pnlSearchnhanvien;
        private TableLayoutPanel tlpFilter;
        private RoundedTextBox tbSearch;
        private RoundedPanel pnlVaitro;
        private ComboBox cbVaitro;
        private Label lbVaitro;
        private Panel pnlChinhsua;
        private Panel pnlHeaderchinhsua;
        private Label LbTennvmain;
        private Label lbManvmain;
        private Label lbManv;
        private PictureBox picAvt;
        private DateTimePicker dateTimePicker1;
        private TextBox tbManhanvien;
        private Label lvNgaynhanviec;
        private TextBox tbHoten;
        private Label lbHoten;
        private Label lbTaikhoanvabaomat;
        private ComboBox tbVaitro;
        private Label lbVaitrochinhsua;
        private TextBox tbEmail;
        private Label lbEmail;
        private TextBox textBox2;
        private Label lbSDT;
        private Label lbTendangnhap;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnLuu;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnDatlaimatkhau;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnKhoa;
        private DoAnLapTrinhTrucQuan.Helpers.RoundedButton btnHuy;
        private RoundedPanel pnlTrangthai;
        private Label lbTrangthai;
        private ComboBox cbTrangthai;
        private DataGridView dgvNhanvien;
        private DataGridViewTextBoxColumn MaNV;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn SDT;
        private DataGridViewTextBoxColumn VaiTro;
        private DataGridViewTextBoxColumn TrangThai;
        private TextBox tbUsername;
        private Panel pnlTongnhanvien;
        private Panel pnlDanglamviec;
        private Label lbSoluongtongnhanvien;
        private Label lbTongnhanvien;
        private Label label1;
        private Label lbDanglamviec;
        private Label lbNhanvientong;
        private Label lbNhanvienlamviec;
        private PictureBox picTongnhanvien;
        private PictureBox picDanglamviec;
        private Panel pnlTrong;
    }
}