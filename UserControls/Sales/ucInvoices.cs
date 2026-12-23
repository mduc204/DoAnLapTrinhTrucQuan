using ClosedXML.Excel;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Models;
using DoAnLapTrinhTrucQuan.Dialogs;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

public partial class ucInvoices : UserControl
{
    private readonly InvoiceBLL _invoiceBLL = new();
    private IReadOnlyList<Invoice> _invoices = [];
    private Invoice[] _visible = [];
    private static readonly string[] Headers = ["Mã HĐ", "Mã đơn", "Giờ xuất", "Vị trí / Kênh", "Thu ngân", "Phương thức", "Tổng tiền"];

    private void LayoutFilters()
    {
        int gap = LogicalToDeviceUnits(8);
        int width = tlpPage.ClientSize.Width - gap;
        if (width <= 0) return;

        int dateWidth = LogicalToDeviceUnits(144);
        int separator = gap * 3;
        int datesWidth = dateWidth * 2 + separator;
        bool wrap = width < LogicalToDeviceUnits(1060);
        int fieldsWidth = Math.Min(wrap ? width : width - datesWidth - gap, LogicalToDeviceUnits(3 * SalesStyle.FilterWidth) + 2 * gap);
        int filterWidth = Math.Max(LogicalToDeviceUnits(252), (fieldsWidth - 2 * gap) / 3);
        int searchWidth = fieldsWidth - 2 * (filterWidth + gap);
        int left = gap / 2;
        int height = LogicalToDeviceUnits(36);
        int top = LogicalToDeviceUnits(6);
        int dateTop = wrap ? top + height + gap : top;
        tlpPage.RowStyles[1].Height = dateTop + height + top;

        txtSearch.SetBounds(left, top, searchWidth, height);
        pnlServiceFilter.SetBounds(txtSearch.Right + gap, top, filterWidth, height);
        pnlMethodFilter.SetBounds(pnlServiceFilter.Right + gap, top, filterWidth, height);
        pnlDateFrom.SetBounds(left + width - datesWidth, dateTop, dateWidth, height);
        lblDateSeparator.SetBounds(pnlDateFrom.Right, dateTop, separator, height);
        pnlDateTo.SetBounds(lblDateSeparator.Right, dateTop, dateWidth, height);
    }

    private readonly SalesGridSort _sort = new(2);

    public ucInvoices()
    {
        InitializeComponent();
        SalesStyle.Header(tlpPage, tlpHeader);
        SalesStyle.Filter(cboService, "Hình thức");
        SalesStyle.Filter(cboMethod, "Phương thức");
        SalesStyle.Filter(dtpFrom, "Từ ngày");
        SalesStyle.Filter(dtpTo, "Đến ngày");
        tlpPage.SizeChanged += (_, _) => LayoutFilters();
        LayoutFilters();
        foreach (string header in Headers) dgvInvoices.Columns.Add("col" + dgvInvoices.Columns.Count, header);
        cboService.Items.AddRange(["Mọi hình thức", "Tại quán", "Mang về"]);
        SalesStyle.Page(this, lblTitle, "Hóa đơn");
        SalesStyle.Card(dgvInvoices);
        SalesStyle.Card(tlpDetail);
        SalesStyle.Grid(dgvInvoices, -1, 6);
        _sort.Attach(dgvInvoices, RenderInvoices);
        dgvInvoices.Columns[0].DefaultCellStyle.Font = UIHelper.FontBold;
        dgvInvoices.Columns[6].DefaultCellStyle.Font = UIHelper.FontBold;
        dgvInvoices.Columns[6].DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
        dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvInvoices.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
        dgvInvoices.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvInvoices.RowTemplate.MinimumHeight = 48;
        dgvInvoices.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        dgvInvoices.Columns[3].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        tlpDetail.BackColor = Color.White;
        txtReceipt.BackColor = Color.White;
        txtReceipt.ForeColor = UIHelper.TextMain;
        txtReceipt.BorderStyle = BorderStyle.None;
        txtReceipt.Margin = new Padding(12);
        SalesStyle.Summary(lblSummary);
        SalesStyle.Summary(lblDetail);
        SalesStyle.ActionButton(btnRefresh);
        SalesStyle.ActionButton(btnExportExcel, true);
        SalesStyle.ActionButton(btnPrint);
        cboMethod.Items.AddRange(["Mọi phương thức", "Tiền mặt", "Chuyển khoản", "Thẻ POS"]);
        cboMethod.SelectedIndex = cboService.SelectedIndex = 0;
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today;
        dtpFrom.ValueChanged += (_, _) => LoadInvoices();
        dtpTo.ValueChanged += (_, _) => LoadInvoices();
        cboMethod.SelectedIndexChanged += (_, _) => RenderInvoices();
        cboService.SelectedIndexChanged += (_, _) => RenderInvoices();
        txtSearch.TextChanged += (_, _) => RenderInvoices();
        btnRefresh.Click += (_, _) => LoadInvoices();
        dgvInvoices.SelectionChanged += (_, _) => RenderPreview();
        btnPrint.Click += (_, _) =>
        {
            if (dgvInvoices.CurrentRow?.Tag is Invoice invoice) dlgReceipt.ShowInvoice(this, invoice);
        };
        btnExportExcel.Click += (_, _) => ExportInvoices();
        LoadInvoices();
    }

    internal void LoadInvoices()
    {
        if (dtpFrom.Value.Date > dtpTo.Value.Date)
        {
            _invoices = [];
            RenderInvoices();
            return;
        }

        try
        {
            _invoices = _invoiceBLL.LoadInvoices(dtpFrom.Value, dtpTo.Value);
            RenderInvoices();
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            _invoices = [];
            RenderInvoices();
            MessageBox.Show(this, "Không thể tải hóa đơn từ cơ sở dữ liệu: " + ex.Message,
                "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RenderInvoices()
    {
        string? selected = (dgvInvoices.CurrentRow?.Tag as Invoice)?.Code;
        string query = txtSearch.Text.Trim();
        var filtered = _invoices.Where(i =>
            i.PaidAt.Date >= dtpFrom.Value.Date && i.PaidAt.Date <= dtpTo.Value.Date &&
            (cboMethod.SelectedIndex <= 0 || cboMethod.Text == i.Method) &&
            (cboService.SelectedIndex <= 0 || (i.Table == "Mang về") == (cboService.SelectedIndex == 2)) &&
            $"{i.Code} {i.Order.Code} {i.Table} {i.Cashier}".Contains(query, StringComparison.OrdinalIgnoreCase));
        _visible = _sort.Apply(filtered,
            i => i.Code, i => i.Order.Code, i => i.PaidAt, i => i.Table,
            i => i.Cashier, i => i.Method, i => i.Order.Total)
            .ThenByDescending(i => i.PaidAt).ThenByDescending(i => i.Code).ToArray();
        dgvInvoices.Rows.Clear();
        foreach (var i in _visible)
        {
            var row = dgvInvoices.Rows[dgvInvoices.Rows.Add(i.Code, i.Order.Code, i.PaidAt.ToString("HH:mm:ss"), i.Table, i.Cashier, i.Method, Invoice.Money(i.Order.Total))];
            row.Tag = i;
            if (i.Code == selected) dgvInvoices.CurrentCell = row.Cells[0];
        }
        lblSummary.Text = dtpFrom.Value.Date > dtpTo.Value.Date ? "Ngày kết thúc phải từ ngày bắt đầu trở đi." :
            $"{_visible.Length} hóa đơn    ·    Doanh thu {Invoice.Money(_visible.Sum(i => i.Order.Total))}";
        btnExportExcel.Enabled = _visible.Length > 0;
        btnExportExcel.NormalBackColor = btnExportExcel.Enabled ? UIHelper.PrimaryCoffee : UIHelper.BadgeGrayBg;
        RenderPreview();
    }

    private void RenderPreview()
    {
        var invoice = dgvInvoices.CurrentRow?.Tag as Invoice;
        txtReceipt.Text = invoice == null ? "Chưa có hóa đơn phù hợp." : dlgReceipt.FormatInvoice(invoice);
        lblDetail.Text = invoice == null ? "Phiếu thanh toán" : "Phiếu thanh toán   ·   " + invoice.Code;
        btnPrint.Enabled = invoice != null;
    }

    private void ExportInvoices()
    {
        using var dialog = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = $"HoaDon_{DateTime.Today:yyyyMMdd}.xlsx" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            SaveWorkbook(dialog.FileName, _visible);
            var res = MessageBox.Show(
                this,
                $"Đã xuất {_visible.Length} hóa đơn ra tệp Excel thành công!\nĐường dẫn: {dialog.FileName}\n\nBạn có muốn mở tệp ngay không?",
                "Xuất Excel thành công",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
                }
                catch { }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Xuất hóa đơn");
        }
    }

    internal static void SaveWorkbook(string path, IEnumerable<Invoice> invoices)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Hóa đơn");
        for (int column = 0; column < Headers.Length; column++)
            sheet.Cell(1, column + 1).Value = Headers[column];

        int row = 2;
        foreach (var invoice in invoices)
        {
            sheet.Cell(row, 1).Value = invoice.Code;
            sheet.Cell(row, 2).Value = invoice.Order.Code;
            sheet.Cell(row, 3).Value = invoice.PaidAt.ToString("dd/MM/yyyy HH:mm:ss");
            sheet.Cell(row, 4).Value = invoice.Table;
            sheet.Cell(row, 5).Value = invoice.Cashier;
            sheet.Cell(row, 6).Value = invoice.Method;
            sheet.Cell(row, 7).Value = invoice.Order.Total;
            row++;
        }
        sheet.Columns(1, Headers.Length).Width = 23;
        using var buffer = new MemoryStream();
        workbook.SaveAs(buffer);
        File.WriteAllBytes(path, buffer.ToArray());
    }
}
