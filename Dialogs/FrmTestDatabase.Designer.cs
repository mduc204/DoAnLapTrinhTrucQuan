namespace DoAnLapTrinhTrucQuan.Dialogs
{
    partial class FrmTestDatabase
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblTitle;
        private Label lblConn;
        private TextBox txtConnectionString;
        private Button btnTestConn;
        private Label lblStatus;
        private Label lblSelect;
        private ComboBox cboTable;
        private Button btnLoadData;
        private Label lblRowCount;
        private DataGridView dgvData;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            lblConn = new Label();
            txtConnectionString = new TextBox();
            btnTestConn = new Button();
            lblStatus = new Label();
            lblSelect = new Label();
            cboTable = new ComboBox();
            btnLoadData = new Button();
            lblRowCount = new Label();
            dgvData = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();

            pnlTop.BackColor = Color.FromArgb(250, 246, 240);
            pnlTop.Controls.Add(lblRowCount);
            pnlTop.Controls.Add(btnLoadData);
            pnlTop.Controls.Add(cboTable);
            pnlTop.Controls.Add(lblSelect);
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(btnTestConn);
            pnlTop.Controls.Add(txtConnectionString);
            pnlTop.Controls.Add(lblConn);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(16);
            pnlTop.Size = new Size(960, 155);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(111, 78, 55);
            lblTitle.Location = new Point(16, 12);
            lblTitle.Text = "Kiểm tra kết nối & Dữ liệu MocCafeDB";
            lblTitle.UseMnemonic = false;

            lblConn.AutoSize = true;
            lblConn.Location = new Point(16, 48);
            lblConn.Text = "Chuỗi kết nối:";

            txtConnectionString.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConnectionString.Location = new Point(115, 45);
            txtConnectionString.Size = new Size(685, 27);

            btnTestConn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTestConn.BackColor = Color.FromArgb(111, 78, 55);
            btnTestConn.FlatAppearance.BorderSize = 0;
            btnTestConn.FlatStyle = FlatStyle.Flat;
            btnTestConn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTestConn.ForeColor = Color.White;
            btnTestConn.Location = new Point(810, 43);
            btnTestConn.Size = new Size(134, 30);
            btnTestConn.Text = "Test kết nối";
            btnTestConn.UseVisualStyleBackColor = false;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.Location = new Point(115, 78);
            lblStatus.Text = "Đang kiểm tra kết nối...";

            lblSelect.AutoSize = true;
            lblSelect.Location = new Point(16, 113);
            lblSelect.Text = "Xem dữ liệu:";

            cboTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTable.Location = new Point(115, 110);
            cboTable.Size = new Size(280, 28);

            btnLoadData.BackColor = Color.FromArgb(90, 62, 43);
            btnLoadData.FlatAppearance.BorderSize = 0;
            btnLoadData.FlatStyle = FlatStyle.Flat;
            btnLoadData.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoadData.ForeColor = Color.White;
            btnLoadData.Location = new Point(408, 108);
            btnLoadData.Size = new Size(120, 30);
            btnLoadData.Text = "Tải lại";
            btnLoadData.UseVisualStyleBackColor = false;

            lblRowCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRowCount.AutoSize = true;
            lblRowCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRowCount.ForeColor = Color.FromArgb(111, 78, 55);
            lblRowCount.Location = new Point(810, 114);
            lblRowCount.Text = "Tổng số dòng: 0";

            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.White;
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.Dock = DockStyle.Fill;
            dgvData.Location = new Point(0, 155);
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(960, 425);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(960, 580);
            Controls.Add(dgvData);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FrmTestDatabase";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mộc Café - Chạy thử kết nối SQL Server";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }
    }
}
