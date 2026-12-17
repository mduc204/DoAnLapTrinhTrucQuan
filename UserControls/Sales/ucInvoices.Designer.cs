using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

partial class ucInvoices
{
    private void InitializeComponent()
    {
        tlpPage = new TableLayoutPanel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        btnRefresh = new RoundedButton();
        btnExportExcel = new RoundedButton();
        pnlFilterBar = new Panel();
        pnlDateTo = new RoundedPanel();
        dtpTo = new DateTimePicker();
        lblDateTo = new Label();
        pnlDateFrom = new RoundedPanel();
        dtpFrom = new DateTimePicker();
        lblDateFrom = new Label();
        pnlMethodFilter = new RoundedPanel();
        cboMethod = new ComboBox();
        lblMethodFilter = new Label();
        pnlServiceFilter = new RoundedPanel();
        cboService = new ComboBox();
        lblServiceFilter = new Label();
        txtSearch = new RoundedTextBox();
        lblSummary = new Label();
        tlpBody = new TableLayoutPanel();
        dgvInvoices = new DataGridView();
        tlpDetail = new TableLayoutPanel();
        lblDetail = new Label();
        txtReceipt = new RichTextBox();
        btnPrint = new RoundedButton();
        tlpPage.SuspendLayout();
        tlpHeader.SuspendLayout();
        pnlFilterBar.SuspendLayout();
        pnlDateTo.SuspendLayout();
        pnlDateFrom.SuspendLayout();
        pnlMethodFilter.SuspendLayout();
        pnlServiceFilter.SuspendLayout();
        tlpBody.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
        tlpDetail.SuspendLayout();
        SuspendLayout();
        // 
        // tlpPage
        // 
        tlpPage.ColumnCount = 1;
        tlpPage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPage.Controls.Add(tlpHeader, 0, 0);
        tlpPage.Controls.Add(pnlFilterBar, 0, 1);
        tlpPage.Controls.Add(lblSummary, 0, 2);
        tlpPage.Controls.Add(tlpBody, 0, 3);
        tlpPage.Dock = DockStyle.Fill;
        tlpPage.Location = new Point(10, 10);
        tlpPage.Margin = new Padding(0);
        tlpPage.Name = "tlpPage";
        tlpPage.RowCount = 4;
        tlpPage.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        tlpPage.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tlpPage.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpPage.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpPage.Size = new Size(1642, 943);
        tlpPage.TabIndex = 0;
        // 
        // tlpHeader
        // 
        tlpHeader.ColumnCount = 3;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        tlpHeader.Controls.Add(btnRefresh, 1, 0);
        tlpHeader.Controls.Add(btnExportExcel, 2, 0);
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.Location = new Point(0, 0);
        tlpHeader.Margin = new Padding(0);
        tlpHeader.Name = "tlpHeader";
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.Size = new Size(1642, 68);
        tlpHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(3, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1346, 68);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Hóa đơn";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = Color.Transparent;
        btnRefresh.BorderColor = Color.Transparent;
        btnRefresh.BorderRadius = 8;
        btnRefresh.BorderWidth = 0;
        btnRefresh.CustomIcon = null;
        btnRefresh.Dock = DockStyle.Fill;
        btnRefresh.DownBackColor = Color.FromArgb(74, 50, 34);
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.FromArgb(255, 255, 255);
        btnRefresh.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnRefresh.HoverColor = Color.FromArgb(91, 63, 43);
        btnRefresh.IsOutlined = false;
        btnRefresh.Location = new Point(1355, 12);
        btnRefresh.Margin = new Padding(3, 12, 3, 10);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnRefresh.Size = new Size(124, 46);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        // 
        // btnExportExcel
        // 
        btnExportExcel.BackColor = Color.Transparent;
        btnExportExcel.BorderColor = Color.FromArgb(208, 197, 184);
        btnExportExcel.BorderRadius = 8;
        btnExportExcel.BorderWidth = 1;
        btnExportExcel.CustomIcon = null;
        btnExportExcel.Dock = DockStyle.Fill;
        btnExportExcel.DownBackColor = Color.FromArgb(239, 229, 219);
        btnExportExcel.FlatAppearance.BorderSize = 0;
        btnExportExcel.FlatStyle = FlatStyle.Flat;
        btnExportExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExportExcel.ForeColor = Color.FromArgb(111, 78, 55);
        btnExportExcel.HoverBackColor = Color.FromArgb(247, 239, 231);
        btnExportExcel.HoverColor = Color.FromArgb(247, 239, 231);
        btnExportExcel.IsOutlined = true;
        btnExportExcel.Location = new Point(1485, 12);
        btnExportExcel.Margin = new Padding(3, 12, 3, 10);
        btnExportExcel.Name = "btnExportExcel";
        btnExportExcel.NormalBackColor = Color.FromArgb(255, 255, 255);
        btnExportExcel.Size = new Size(154, 46);
        btnExportExcel.TabIndex = 2;
        btnExportExcel.Text = "Xuất Excel";
        btnExportExcel.UseVisualStyleBackColor = false;
        // 
        // pnlFilterBar
        // 
        pnlFilterBar.Controls.Add(pnlDateTo);
        pnlFilterBar.Controls.Add(pnlDateFrom);
        pnlFilterBar.Controls.Add(pnlMethodFilter);
        pnlFilterBar.Controls.Add(pnlServiceFilter);
        pnlFilterBar.Controls.Add(txtSearch);
        pnlFilterBar.Dock = DockStyle.Fill;
        pnlFilterBar.Location = new Point(0, 68);
        pnlFilterBar.Margin = new Padding(0);
        pnlFilterBar.Name = "pnlFilterBar";
        pnlFilterBar.Size = new Size(1642, 58);
        pnlFilterBar.TabIndex = 1;
        // 
        // pnlDateTo
        // 
        pnlDateTo.BackColor = Color.Transparent;
        pnlDateTo.BorderColor = Color.FromArgb(232, 223, 213);
        pnlDateTo.BorderRadius = 8;
        pnlDateTo.BorderWidth = 1;
        pnlDateTo.Controls.Add(dtpTo);
        pnlDateTo.Controls.Add(lblDateTo);
        pnlDateTo.FillColor = Color.FromArgb(255, 255, 255);
        pnlDateTo.Location = new Point(1270, 6);
        pnlDateTo.Name = "pnlDateTo";
        pnlDateTo.Padding = new Padding(12);
        pnlDateTo.Size = new Size(250, 44);
        pnlDateTo.TabIndex = 4;
        // 
        // dtpTo
        // 
        dtpTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dtpTo.ForeColor = Color.FromArgb(44, 30, 20);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(106, 9);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(134, 27);
        dtpTo.TabIndex = 1;
        // 
        // lblDateTo
        // 
        lblDateTo.AutoSize = true;
        lblDateTo.BackColor = Color.Transparent;
        lblDateTo.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDateTo.ForeColor = Color.FromArgb(141, 131, 123);
        lblDateTo.Location = new Point(12, 14);
        lblDateTo.Name = "lblDateTo";
        lblDateTo.Size = new Size(90, 20);
        lblDateTo.TabIndex = 0;
        lblDateTo.Text = "ĐẾN NGÀY:";
        // 
        // pnlDateFrom
        // 
        pnlDateFrom.BackColor = Color.Transparent;
        pnlDateFrom.BorderColor = Color.FromArgb(232, 223, 213);
        pnlDateFrom.BorderRadius = 8;
        pnlDateFrom.BorderWidth = 1;
        pnlDateFrom.Controls.Add(dtpFrom);
        pnlDateFrom.Controls.Add(lblDateFrom);
        pnlDateFrom.FillColor = Color.FromArgb(255, 255, 255);
        pnlDateFrom.Location = new Point(1015, 6);
        pnlDateFrom.Name = "pnlDateFrom";
        pnlDateFrom.Padding = new Padding(12);
        pnlDateFrom.Size = new Size(240, 44);
        pnlDateFrom.TabIndex = 3;
        // 
        // dtpFrom
        // 
        dtpFrom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dtpFrom.ForeColor = Color.FromArgb(44, 30, 20);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(96, 9);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(134, 27);
        dtpFrom.TabIndex = 1;
        // 
        // lblDateFrom
        // 
        lblDateFrom.AutoSize = true;
        lblDateFrom.BackColor = Color.Transparent;
        lblDateFrom.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDateFrom.ForeColor = Color.FromArgb(141, 131, 123);
        lblDateFrom.Location = new Point(12, 14);
        lblDateFrom.Name = "lblDateFrom";
        lblDateFrom.Size = new Size(80, 20);
        lblDateFrom.TabIndex = 0;
        lblDateFrom.Text = "TỪ NGÀY:";
        // 
        // pnlMethodFilter
        // 
        pnlMethodFilter.BackColor = Color.Transparent;
        pnlMethodFilter.BorderColor = Color.FromArgb(232, 223, 213);
        pnlMethodFilter.BorderRadius = 8;
        pnlMethodFilter.BorderWidth = 1;
        pnlMethodFilter.Controls.Add(cboMethod);
        pnlMethodFilter.Controls.Add(lblMethodFilter);
        pnlMethodFilter.FillColor = Color.FromArgb(255, 255, 255);
        pnlMethodFilter.Location = new Point(670, 6);
        pnlMethodFilter.Name = "pnlMethodFilter";
        pnlMethodFilter.Padding = new Padding(12);
        pnlMethodFilter.Size = new Size(330, 44);
        pnlMethodFilter.TabIndex = 2;
        // 
        // cboMethod
        // 
        cboMethod.BackColor = Color.FromArgb(255, 255, 255);
        cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMethod.FlatStyle = FlatStyle.Flat;
        cboMethod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboMethod.ForeColor = Color.FromArgb(44, 30, 20);
        cboMethod.FormattingEnabled = true;
        cboMethod.Location = new Point(142, 9);
        cboMethod.Name = "cboMethod";
        cboMethod.Size = new Size(178, 28);
        cboMethod.TabIndex = 1;
        // 
        // lblMethodFilter
        // 
        lblMethodFilter.AutoSize = true;
        lblMethodFilter.BackColor = Color.Transparent;
        lblMethodFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMethodFilter.ForeColor = Color.FromArgb(141, 131, 123);
        lblMethodFilter.Location = new Point(12, 14);
        lblMethodFilter.Name = "lblMethodFilter";
        lblMethodFilter.Size = new Size(125, 20);
        lblMethodFilter.TabIndex = 0;
        lblMethodFilter.Text = "PHƯƠNG THỨC:";
        // 
        // pnlServiceFilter
        // 
        pnlServiceFilter.BackColor = Color.Transparent;
        pnlServiceFilter.BorderColor = Color.FromArgb(232, 223, 213);
        pnlServiceFilter.BorderRadius = 8;
        pnlServiceFilter.BorderWidth = 1;
        pnlServiceFilter.Controls.Add(cboService);
        pnlServiceFilter.Controls.Add(lblServiceFilter);
        pnlServiceFilter.FillColor = Color.FromArgb(255, 255, 255);
        pnlServiceFilter.Location = new Point(355, 6);
        pnlServiceFilter.Name = "pnlServiceFilter";
        pnlServiceFilter.Padding = new Padding(12);
        pnlServiceFilter.Size = new Size(300, 44);
        pnlServiceFilter.TabIndex = 1;
        // 
        // cboService
        // 
        cboService.BackColor = Color.FromArgb(255, 255, 255);
        cboService.DropDownStyle = ComboBoxStyle.DropDownList;
        cboService.FlatStyle = FlatStyle.Flat;
        cboService.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboService.ForeColor = Color.FromArgb(44, 30, 20);
        cboService.FormattingEnabled = true;
        cboService.Location = new Point(112, 9);
        cboService.Name = "cboService";
        cboService.Size = new Size(180, 28);
        cboService.TabIndex = 1;
        // 
        // lblServiceFilter
        // 
        lblServiceFilter.AutoSize = true;
        lblServiceFilter.BackColor = Color.Transparent;
        lblServiceFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblServiceFilter.ForeColor = Color.FromArgb(141, 131, 123);
        lblServiceFilter.Location = new Point(12, 14);
        lblServiceFilter.Name = "lblServiceFilter";
        lblServiceFilter.Size = new Size(97, 20);
        lblServiceFilter.TabIndex = 0;
        lblServiceFilter.Text = "HÌNH THỨC:";
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.FromArgb(255, 255, 255);
        txtSearch.BorderColor = Color.FromArgb(232, 223, 213);
        txtSearch.BorderRadius = 8;
        txtSearch.FocusBorderColor = Color.FromArgb(111, 78, 55);
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(0, 6);
        txtSearch.Name = "txtSearch";
        txtSearch.Padding = new Padding(12, 10, 12, 10);
        txtSearch.PlaceholderColor = Color.FromArgb(141, 131, 123);
        txtSearch.PlaceholderText = "🔍 Tìm hóa đơn, mã đơn, bàn...";
        txtSearch.PrefixIcon = null;
        txtSearch.ReadOnly = false;
        txtSearch.Size = new Size(340, 44);
        txtSearch.TabIndex = 0;
        txtSearch.TextAlign = HorizontalAlignment.Left;
        txtSearch.TextBackgroundColor = Color.FromArgb(255, 255, 255);
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(3, 126);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1636, 44);
        lblSummary.TabIndex = 2;
        lblSummary.Text = "Tổng doanh thu";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpBody
        // 
        tlpBody.ColumnCount = 2;
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpBody.Controls.Add(dgvInvoices, 0, 0);
        tlpBody.Controls.Add(tlpDetail, 1, 0);
        tlpBody.Dock = DockStyle.Fill;
        tlpBody.Location = new Point(0, 170);
        tlpBody.Margin = new Padding(0);
        tlpBody.Name = "tlpBody";
        tlpBody.RowCount = 1;
        tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBody.Size = new Size(1642, 773);
        tlpBody.TabIndex = 3;
        // 
        // dgvInvoices
        // 
        dgvInvoices.AllowUserToAddRows = false;
        dgvInvoices.AllowUserToDeleteRows = false;
        dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvInvoices.BackgroundColor = Color.FromArgb(255, 255, 255);
        dgvInvoices.BorderStyle = BorderStyle.None;
        dgvInvoices.ColumnHeadersHeight = 29;
        dgvInvoices.Dock = DockStyle.Fill;
        dgvInvoices.Location = new Point(3, 3);
        dgvInvoices.MultiSelect = false;
        dgvInvoices.Name = "dgvInvoices";
        dgvInvoices.ReadOnly = true;
        dgvInvoices.RowHeadersVisible = false;
        dgvInvoices.RowHeadersWidth = 51;
        dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInvoices.Size = new Size(1044, 767);
        dgvInvoices.TabIndex = 0;
        // 
        // tlpDetail
        // 
        tlpDetail.ColumnCount = 1;
        tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDetail.Controls.Add(lblDetail, 0, 0);
        tlpDetail.Controls.Add(txtReceipt, 0, 1);
        tlpDetail.Controls.Add(btnPrint, 0, 2);
        tlpDetail.Dock = DockStyle.Fill;
        tlpDetail.Location = new Point(1050, 0);
        tlpDetail.Margin = new Padding(0);
        tlpDetail.Name = "tlpDetail";
        tlpDetail.RowCount = 3;
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tlpDetail.Size = new Size(592, 773);
        tlpDetail.TabIndex = 1;
        // 
        // lblDetail
        // 
        lblDetail.Dock = DockStyle.Fill;
        lblDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetail.Location = new Point(3, 0);
        lblDetail.Name = "lblDetail";
        lblDetail.Size = new Size(586, 44);
        lblDetail.TabIndex = 0;
        lblDetail.Text = "Phiếu thanh toán";
        lblDetail.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtReceipt
        // 
        txtReceipt.BackColor = Color.White;
        txtReceipt.BorderStyle = BorderStyle.None;
        txtReceipt.Dock = DockStyle.Fill;
        txtReceipt.Font = new Font("Consolas", 10F);
        txtReceipt.Location = new Point(3, 47);
        txtReceipt.Name = "txtReceipt";
        txtReceipt.ReadOnly = true;
        txtReceipt.Size = new Size(586, 665);
        txtReceipt.TabIndex = 1;
        txtReceipt.Text = "";
        // 
        // btnPrint
        // 
        btnPrint.BackColor = Color.Transparent;
        btnPrint.BorderColor = Color.Transparent;
        btnPrint.BorderRadius = 8;
        btnPrint.BorderWidth = 0;
        btnPrint.CustomIcon = null;
        btnPrint.Dock = DockStyle.Fill;
        btnPrint.DownBackColor = Color.FromArgb(74, 50, 34);
        btnPrint.FlatAppearance.BorderSize = 0;
        btnPrint.FlatStyle = FlatStyle.Flat;
        btnPrint.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnPrint.ForeColor = Color.FromArgb(255, 255, 255);
        btnPrint.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnPrint.HoverColor = Color.FromArgb(91, 63, 43);
        btnPrint.IsOutlined = false;
        btnPrint.Location = new Point(3, 718);
        btnPrint.Name = "btnPrint";
        btnPrint.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnPrint.Size = new Size(586, 52);
        btnPrint.TabIndex = 2;
        btnPrint.Text = "In lại hóa đơn";
        btnPrint.UseVisualStyleBackColor = false;
        // 
        // ucInvoices
        // 
        BackColor = Color.FromArgb(250, 246, 240);
        Controls.Add(tlpPage);
        Name = "ucInvoices";
        Padding = new Padding(10);
        Size = new Size(1662, 963);
        tlpPage.ResumeLayout(false);
        tlpHeader.ResumeLayout(false);
        pnlFilterBar.ResumeLayout(false);
        pnlDateTo.ResumeLayout(false);
        pnlDateTo.PerformLayout();
        pnlDateFrom.ResumeLayout(false);
        pnlDateFrom.PerformLayout();
        pnlMethodFilter.ResumeLayout(false);
        pnlMethodFilter.PerformLayout();
        pnlServiceFilter.ResumeLayout(false);
        pnlServiceFilter.PerformLayout();
        tlpBody.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
        tlpDetail.ResumeLayout(false);
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpPage = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private RoundedButton btnRefresh = null!;
    private RoundedButton btnExportExcel = null!;
    private Panel pnlFilterBar = null!;
    private RoundedTextBox txtSearch = null!;
    private RoundedPanel pnlServiceFilter = null!;
    private Label lblServiceFilter = null!;
    private ComboBox cboService = null!;
    private RoundedPanel pnlMethodFilter = null!;
    private Label lblMethodFilter = null!;
    private ComboBox cboMethod = null!;
    private RoundedPanel pnlDateFrom = null!;
    private Label lblDateFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private RoundedPanel pnlDateTo = null!;
    private Label lblDateTo = null!;
    private DateTimePicker dtpTo = null!;
    private Label lblSummary = null!;
    private TableLayoutPanel tlpBody = null!;
    private DataGridView dgvInvoices = null!;
    private TableLayoutPanel tlpDetail = null!;
    private Label lblDetail = null!;
    private RichTextBox txtReceipt = null!;
    private RoundedButton btnPrint = null!;
}
