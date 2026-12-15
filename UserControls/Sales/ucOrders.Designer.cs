using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

partial class ucOrders
{
    private void InitializeComponent()
    {
        tlpPage = new TableLayoutPanel();
        tlpHeader = new TableLayoutPanel();
        lblTitle = new Label();
        btnRefresh = new RoundedButton();
        btnCreateOrder = new RoundedButton();
        tlpFilters = new TableLayoutPanel();
        txtSearch = new RoundedTextBox();
        pnlServiceFilter = new RoundedPanel();
        cboService = new ComboBox();
        lblServiceFilter = new Label();
        pnlPaymentFilter = new RoundedPanel();
        cboPayment = new ComboBox();
        lblPaymentFilter = new Label();
        pnlKitchenFilter = new RoundedPanel();
        cboKitchen = new ComboBox();
        lblKitchenFilter = new Label();
        lblSummary = new Label();
        tlpBody = new TableLayoutPanel();
        dgvOrders = new DataGridView();
        tlpDetail = new TableLayoutPanel();
        lblDetail = new Label();
        dgvItems = new DataGridView();
        tlpActions = new TableLayoutPanel();
        btnAdvance = new RoundedButton();
        btnPrintKitchen = new RoundedButton();
        btnAddItems = new RoundedButton();
        btnCancel = new RoundedButton();
        tlpPage.SuspendLayout();
        tlpHeader.SuspendLayout();
        tlpFilters.SuspendLayout();
        pnlServiceFilter.SuspendLayout();
        pnlPaymentFilter.SuspendLayout();
        pnlKitchenFilter.SuspendLayout();
        tlpBody.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
        tlpDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        tlpActions.SuspendLayout();
        SuspendLayout();
        // 
        // tlpPage
        // 
        tlpPage.ColumnCount = 1;
        tlpPage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPage.Controls.Add(tlpHeader, 0, 0);
        tlpPage.Controls.Add(tlpFilters, 0, 1);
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
        tlpPage.Size = new Size(960, 700);
        tlpPage.TabIndex = 0;
        // 
        // tlpHeader
        // 
        tlpHeader.ColumnCount = 3;
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tlpHeader.Controls.Add(lblTitle, 0, 0);
        tlpHeader.Controls.Add(btnRefresh, 1, 0);
        tlpHeader.Controls.Add(btnCreateOrder, 2, 0);
        tlpHeader.Dock = DockStyle.Fill;
        tlpHeader.Location = new Point(0, 0);
        tlpHeader.Margin = new Padding(0);
        tlpHeader.Name = "tlpHeader";
        tlpHeader.RowCount = 1;
        tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHeader.Size = new Size(960, 68);
        tlpHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(3, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(644, 68);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Quản lý đơn hàng";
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
        btnRefresh.Location = new Point(653, 12);
        btnRefresh.Margin = new Padding(3, 12, 3, 10);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnRefresh.Size = new Size(124, 46);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        // 
        // btnCreateOrder
        // 
        btnCreateOrder.BackColor = Color.Transparent;
        btnCreateOrder.BorderColor = Color.Transparent;
        btnCreateOrder.BorderRadius = 8;
        btnCreateOrder.BorderWidth = 0;
        btnCreateOrder.CustomIcon = null;
        btnCreateOrder.Dock = DockStyle.Fill;
        btnCreateOrder.DownBackColor = Color.FromArgb(74, 50, 34);
        btnCreateOrder.FlatAppearance.BorderSize = 0;
        btnCreateOrder.FlatStyle = FlatStyle.Flat;
        btnCreateOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCreateOrder.ForeColor = Color.FromArgb(255, 255, 255);
        btnCreateOrder.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnCreateOrder.HoverColor = Color.FromArgb(91, 63, 43);
        btnCreateOrder.IsOutlined = false;
        btnCreateOrder.Location = new Point(783, 12);
        btnCreateOrder.Margin = new Padding(3, 12, 3, 10);
        btnCreateOrder.Name = "btnCreateOrder";
        btnCreateOrder.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnCreateOrder.Size = new Size(174, 46);
        btnCreateOrder.TabIndex = 2;
        btnCreateOrder.Text = "Tạo đơn tại quầy";
        btnCreateOrder.UseVisualStyleBackColor = false;
        // 
        // tlpFilters
        // 
        tlpFilters.ColumnCount = 5;
        tlpFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
        tlpFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
        tlpFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 284F));
        tlpFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
        tlpFilters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilters.Controls.Add(txtSearch, 0, 0);
        tlpFilters.Controls.Add(pnlServiceFilter, 1, 0);
        tlpFilters.Controls.Add(pnlPaymentFilter, 2, 0);
        tlpFilters.Controls.Add(pnlKitchenFilter, 3, 0);
        tlpFilters.Dock = DockStyle.Fill;
        tlpFilters.Location = new Point(0, 68);
        tlpFilters.Margin = new Padding(0);
        tlpFilters.Name = "tlpFilters";
        tlpFilters.RowCount = 1;
        tlpFilters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilters.Size = new Size(960, 58);
        tlpFilters.TabIndex = 1;
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.FromArgb(255, 255, 255);
        txtSearch.BorderColor = Color.FromArgb(232, 223, 213);
        txtSearch.BorderRadius = 8;
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.FocusBorderColor = Color.FromArgb(111, 78, 55);
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.Location = new Point(0, 7);
        txtSearch.Margin = new Padding(0, 7, 10, 7);
        txtSearch.Name = "txtSearch";
        txtSearch.Padding = new Padding(12, 10, 12, 10);
        txtSearch.PlaceholderColor = Color.FromArgb(141, 131, 123);
        txtSearch.PlaceholderText = "🔍 Tìm mã đơn, bàn...";
        txtSearch.PrefixIcon = null;
        txtSearch.ReadOnly = false;
        txtSearch.Size = new Size(330, 44);
        txtSearch.TabIndex = 0;
        txtSearch.TextAlign = HorizontalAlignment.Left;
        txtSearch.TextBackgroundColor = Color.FromArgb(255, 255, 255);
        // 
        // pnlServiceFilter
        // 
        pnlServiceFilter.BackColor = Color.Transparent;
        pnlServiceFilter.BorderColor = Color.FromArgb(232, 223, 213);
        pnlServiceFilter.BorderRadius = 8;
        pnlServiceFilter.BorderWidth = 1;
        pnlServiceFilter.Controls.Add(cboService);
        pnlServiceFilter.Controls.Add(lblServiceFilter);
        pnlServiceFilter.Dock = DockStyle.Fill;
        pnlServiceFilter.FillColor = Color.FromArgb(255, 255, 255);
        pnlServiceFilter.Location = new Point(340, 7);
        pnlServiceFilter.Margin = new Padding(0, 7, 10, 7);
        pnlServiceFilter.Name = "pnlServiceFilter";
        pnlServiceFilter.Padding = new Padding(12);
        pnlServiceFilter.Size = new Size(250, 44);
        pnlServiceFilter.TabIndex = 1;
        // 
        // cboService
        // 
        cboService.BackColor = Color.FromArgb(255, 255, 255);
        cboService.DropDownStyle = ComboBoxStyle.DropDownList;
        cboService.DropDownWidth = 180;
        cboService.FlatStyle = FlatStyle.Flat;
        cboService.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboService.ForeColor = Color.FromArgb(44, 30, 20);
        cboService.FormattingEnabled = true;
        cboService.Location = new Point(112, 9);
        cboService.Name = "cboService";
        cboService.Size = new Size(130, 28);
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
        // pnlPaymentFilter
        // 
        pnlPaymentFilter.BackColor = Color.Transparent;
        pnlPaymentFilter.BorderColor = Color.FromArgb(232, 223, 213);
        pnlPaymentFilter.BorderRadius = 8;
        pnlPaymentFilter.BorderWidth = 1;
        pnlPaymentFilter.Controls.Add(cboPayment);
        pnlPaymentFilter.Controls.Add(lblPaymentFilter);
        pnlPaymentFilter.Dock = DockStyle.Fill;
        pnlPaymentFilter.FillColor = Color.FromArgb(255, 255, 255);
        pnlPaymentFilter.Location = new Point(600, 7);
        pnlPaymentFilter.Margin = new Padding(0, 7, 10, 7);
        pnlPaymentFilter.Name = "pnlPaymentFilter";
        pnlPaymentFilter.Padding = new Padding(12);
        pnlPaymentFilter.Size = new Size(274, 44);
        pnlPaymentFilter.TabIndex = 2;
        // 
        // cboPayment
        // 
        cboPayment.BackColor = Color.FromArgb(255, 255, 255);
        cboPayment.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPayment.DropDownWidth = 180;
        cboPayment.FlatStyle = FlatStyle.Flat;
        cboPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboPayment.ForeColor = Color.FromArgb(44, 30, 20);
        cboPayment.FormattingEnabled = true;
        cboPayment.Location = new Point(126, 9);
        cboPayment.Name = "cboPayment";
        cboPayment.Size = new Size(140, 28);
        cboPayment.TabIndex = 1;
        // 
        // lblPaymentFilter
        // 
        lblPaymentFilter.AutoSize = true;
        lblPaymentFilter.BackColor = Color.Transparent;
        lblPaymentFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPaymentFilter.ForeColor = Color.FromArgb(141, 131, 123);
        lblPaymentFilter.Location = new Point(12, 14);
        lblPaymentFilter.Name = "lblPaymentFilter";
        lblPaymentFilter.Size = new Size(106, 20);
        lblPaymentFilter.TabIndex = 0;
        lblPaymentFilter.Text = "TRẠNG THÁI:";
        // 
        // pnlKitchenFilter
        // 
        pnlKitchenFilter.BackColor = Color.Transparent;
        pnlKitchenFilter.BorderColor = Color.FromArgb(232, 223, 213);
        pnlKitchenFilter.BorderRadius = 8;
        pnlKitchenFilter.BorderWidth = 1;
        pnlKitchenFilter.Controls.Add(cboKitchen);
        pnlKitchenFilter.Controls.Add(lblKitchenFilter);
        pnlKitchenFilter.Dock = DockStyle.Fill;
        pnlKitchenFilter.FillColor = Color.FromArgb(255, 255, 255);
        pnlKitchenFilter.Location = new Point(884, 7);
        pnlKitchenFilter.Margin = new Padding(0, 7, 10, 7);
        pnlKitchenFilter.Name = "pnlKitchenFilter";
        pnlKitchenFilter.Padding = new Padding(12);
        pnlKitchenFilter.Size = new Size(220, 44);
        pnlKitchenFilter.TabIndex = 3;
        // 
        // cboKitchen
        // 
        cboKitchen.BackColor = Color.FromArgb(255, 255, 255);
        cboKitchen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKitchen.DropDownWidth = 180;
        cboKitchen.FlatStyle = FlatStyle.Flat;
        cboKitchen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cboKitchen.ForeColor = Color.FromArgb(44, 30, 20);
        cboKitchen.FormattingEnabled = true;
        cboKitchen.Location = new Point(92, 9);
        cboKitchen.Name = "cboKitchen";
        cboKitchen.Size = new Size(120, 28);
        cboKitchen.TabIndex = 1;
        // 
        // lblKitchenFilter
        // 
        lblKitchenFilter.AutoSize = true;
        lblKitchenFilter.BackColor = Color.Transparent;
        lblKitchenFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblKitchenFilter.ForeColor = Color.FromArgb(141, 131, 123);
        lblKitchenFilter.Location = new Point(12, 14);
        lblKitchenFilter.Name = "lblKitchenFilter";
        lblKitchenFilter.Size = new Size(73, 20);
        lblKitchenFilter.TabIndex = 0;
        lblKitchenFilter.Text = "TIẾN ĐỘ:";
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(3, 126);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(954, 44);
        lblSummary.TabIndex = 2;
        lblSummary.Text = "Đơn đang xử lý";
        lblSummary.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpBody
        // 
        tlpBody.ColumnCount = 2;
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tlpBody.Controls.Add(dgvOrders, 0, 0);
        tlpBody.Controls.Add(tlpDetail, 1, 0);
        tlpBody.Dock = DockStyle.Fill;
        tlpBody.Location = new Point(0, 170);
        tlpBody.Margin = new Padding(0);
        tlpBody.Name = "tlpBody";
        tlpBody.RowCount = 1;
        tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBody.Size = new Size(960, 530);
        tlpBody.TabIndex = 3;
        // 
        // dgvOrders
        // 
        dgvOrders.AllowUserToAddRows = false;
        dgvOrders.AllowUserToDeleteRows = false;
        dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrders.BackgroundColor = Color.White;
        dgvOrders.BorderStyle = BorderStyle.None;
        dgvOrders.ColumnHeadersHeight = 29;
        dgvOrders.Dock = DockStyle.Fill;
        dgvOrders.Location = new Point(3, 3);
        dgvOrders.MultiSelect = false;
        dgvOrders.Name = "dgvOrders";
        dgvOrders.ReadOnly = true;
        dgvOrders.RowHeadersVisible = false;
        dgvOrders.RowHeadersWidth = 51;
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrders.Size = new Size(608, 524);
        dgvOrders.TabIndex = 0;
        // 
        // tlpDetail
        // 
        tlpDetail.ColumnCount = 1;
        tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDetail.Controls.Add(lblDetail, 0, 0);
        tlpDetail.Controls.Add(dgvItems, 0, 1);
        tlpDetail.Controls.Add(tlpActions, 0, 2);
        tlpDetail.Dock = DockStyle.Fill;
        tlpDetail.Location = new Point(614, 0);
        tlpDetail.Margin = new Padding(0);
        tlpDetail.Name = "tlpDetail";
        tlpDetail.RowCount = 3;
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        tlpDetail.Size = new Size(346, 530);
        tlpDetail.TabIndex = 1;
        // 
        // lblDetail
        // 
        lblDetail.Dock = DockStyle.Fill;
        lblDetail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetail.Location = new Point(3, 0);
        lblDetail.Name = "lblDetail";
        lblDetail.Size = new Size(340, 46);
        lblDetail.TabIndex = 0;
        lblDetail.Text = "Chi tiết đơn";
        lblDetail.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvItems
        // 
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.BackgroundColor = Color.White;
        dgvItems.BorderStyle = BorderStyle.None;
        dgvItems.ColumnHeadersHeight = 29;
        dgvItems.Dock = DockStyle.Fill;
        dgvItems.Location = new Point(3, 49);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.RowHeadersWidth = 51;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(340, 370);
        dgvItems.TabIndex = 1;
        // 
        // tlpActions
        // 
        tlpActions.ColumnCount = 2;
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpActions.Controls.Add(btnAdvance, 0, 0);
        tlpActions.Controls.Add(btnPrintKitchen, 1, 0);
        tlpActions.Controls.Add(btnAddItems, 0, 1);
        tlpActions.Controls.Add(btnCancel, 1, 1);
        tlpActions.Dock = DockStyle.Fill;
        tlpActions.Location = new Point(0, 422);
        tlpActions.Margin = new Padding(0);
        tlpActions.Name = "tlpActions";
        tlpActions.RowCount = 2;
        tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpActions.Size = new Size(346, 108);
        tlpActions.TabIndex = 2;
        // 
        // btnAdvance
        // 
        btnAdvance.BackColor = Color.Transparent;
        btnAdvance.BorderColor = Color.Transparent;
        btnAdvance.BorderRadius = 8;
        btnAdvance.BorderWidth = 0;
        btnAdvance.CustomIcon = null;
        btnAdvance.Dock = DockStyle.Fill;
        btnAdvance.DownBackColor = Color.FromArgb(74, 50, 34);
        btnAdvance.FlatAppearance.BorderSize = 0;
        btnAdvance.FlatStyle = FlatStyle.Flat;
        btnAdvance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAdvance.ForeColor = Color.FromArgb(255, 255, 255);
        btnAdvance.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnAdvance.HoverColor = Color.FromArgb(91, 63, 43);
        btnAdvance.IsOutlined = false;
        btnAdvance.Location = new Point(4, 4);
        btnAdvance.Margin = new Padding(4);
        btnAdvance.Name = "btnAdvance";
        btnAdvance.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnAdvance.Size = new Size(165, 46);
        btnAdvance.TabIndex = 0;
        btnAdvance.Text = "Bắt đầu chuẩn bị";
        btnAdvance.UseVisualStyleBackColor = false;
        // 
        // btnPrintKitchen
        // 
        btnPrintKitchen.BackColor = Color.Transparent;
        btnPrintKitchen.BorderColor = Color.Transparent;
        btnPrintKitchen.BorderRadius = 8;
        btnPrintKitchen.BorderWidth = 0;
        btnPrintKitchen.CustomIcon = null;
        btnPrintKitchen.Dock = DockStyle.Fill;
        btnPrintKitchen.DownBackColor = Color.FromArgb(74, 50, 34);
        btnPrintKitchen.FlatAppearance.BorderSize = 0;
        btnPrintKitchen.FlatStyle = FlatStyle.Flat;
        btnPrintKitchen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPrintKitchen.ForeColor = Color.FromArgb(255, 255, 255);
        btnPrintKitchen.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnPrintKitchen.HoverColor = Color.FromArgb(91, 63, 43);
        btnPrintKitchen.IsOutlined = false;
        btnPrintKitchen.Location = new Point(177, 4);
        btnPrintKitchen.Margin = new Padding(4);
        btnPrintKitchen.Name = "btnPrintKitchen";
        btnPrintKitchen.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnPrintKitchen.Size = new Size(165, 46);
        btnPrintKitchen.TabIndex = 1;
        btnPrintKitchen.Text = "In danh sách bếp";
        btnPrintKitchen.UseVisualStyleBackColor = false;
        // 
        // btnAddItems
        // 
        btnAddItems.BackColor = Color.Transparent;
        btnAddItems.BorderColor = Color.Transparent;
        btnAddItems.BorderRadius = 8;
        btnAddItems.BorderWidth = 0;
        btnAddItems.CustomIcon = null;
        btnAddItems.Dock = DockStyle.Fill;
        btnAddItems.DownBackColor = Color.FromArgb(74, 50, 34);
        btnAddItems.FlatAppearance.BorderSize = 0;
        btnAddItems.FlatStyle = FlatStyle.Flat;
        btnAddItems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAddItems.ForeColor = Color.FromArgb(255, 255, 255);
        btnAddItems.HoverBackColor = Color.FromArgb(91, 63, 43);
        btnAddItems.HoverColor = Color.FromArgb(91, 63, 43);
        btnAddItems.IsOutlined = false;
        btnAddItems.Location = new Point(4, 58);
        btnAddItems.Margin = new Padding(4);
        btnAddItems.Name = "btnAddItems";
        btnAddItems.NormalBackColor = Color.FromArgb(111, 78, 55);
        btnAddItems.Size = new Size(165, 46);
        btnAddItems.TabIndex = 2;
        btnAddItems.Text = "Gọi thêm món";
        btnAddItems.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.Transparent;
        btnCancel.BorderColor = Color.FromArgb(208, 197, 184);
        btnCancel.BorderRadius = 8;
        btnCancel.BorderWidth = 1;
        btnCancel.CustomIcon = null;
        btnCancel.Dock = DockStyle.Fill;
        btnCancel.DownBackColor = Color.FromArgb(239, 229, 219);
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(111, 78, 55);
        btnCancel.HoverBackColor = Color.FromArgb(247, 239, 231);
        btnCancel.HoverColor = Color.FromArgb(247, 239, 231);
        btnCancel.IsOutlined = true;
        btnCancel.Location = new Point(177, 58);
        btnCancel.Margin = new Padding(4);
        btnCancel.Name = "btnCancel";
        btnCancel.NormalBackColor = Color.FromArgb(255, 255, 255);
        btnCancel.Size = new Size(165, 46);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Hủy đơn";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // ucOrders
        // 
        BackColor = Color.FromArgb(252, 246, 242);
        Controls.Add(tlpPage);
        Name = "ucOrders";
        Padding = new Padding(10);
        Size = new Size(980, 720);
        tlpPage.ResumeLayout(false);
        tlpHeader.ResumeLayout(false);
        tlpFilters.ResumeLayout(false);
        pnlServiceFilter.ResumeLayout(false);
        pnlServiceFilter.PerformLayout();
        pnlPaymentFilter.ResumeLayout(false);
        pnlPaymentFilter.PerformLayout();
        pnlKitchenFilter.ResumeLayout(false);
        pnlKitchenFilter.PerformLayout();
        tlpBody.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        tlpDetail.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        tlpActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpPage = null!;
    private TableLayoutPanel tlpHeader = null!;
    private Label lblTitle = null!;
    private RoundedButton btnRefresh = null!;
    private RoundedButton btnCreateOrder = null!;
    private TableLayoutPanel tlpFilters = null!;
    private RoundedTextBox txtSearch = null!;
    private RoundedPanel pnlServiceFilter = null!;
    private Label lblServiceFilter = null!;
    private ComboBox cboService = null!;
    private RoundedPanel pnlPaymentFilter = null!;
    private Label lblPaymentFilter = null!;
    private ComboBox cboPayment = null!;
    private RoundedPanel pnlKitchenFilter = null!;
    private Label lblKitchenFilter = null!;
    private ComboBox cboKitchen = null!;
    private Label lblSummary = null!;
    private TableLayoutPanel tlpBody = null!;
    private DataGridView dgvOrders = null!;
    private TableLayoutPanel tlpDetail = null!;
    private Label lblDetail = null!;
    private DataGridView dgvItems = null!;
    private TableLayoutPanel tlpActions = null!;
    private RoundedButton btnAdvance = null!;
    private RoundedButton btnPrintKitchen = null!;
    private RoundedButton btnAddItems = null!;
    private RoundedButton btnCancel = null!;
}
