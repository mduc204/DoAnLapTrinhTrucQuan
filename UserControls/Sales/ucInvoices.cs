using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;
using ClosedXML.Excel;
using DoAnLapTrinhTrucQuan.Models;
using DoAnLapTrinhTrucQuan.Dialogs;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

public partial class ucInvoices : UserControl
{
    private readonly InvoiceBLL _invoiceBll = new();
    private IReadOnlyList<Invoice> _invoices = [];
    private Invoice[] _visible = [];
    private static readonly string[] Headers = ["Mã HĐ", "Mã đơn", "Giờ xuất", "Vị trí / Kênh", "Thu ngân", "Phương thức", "Tổng tiền"];

    public ucInvoices()
    {
        InitializeComponent();
        foreach (string header in Headers) dgvInvoices.Columns.Add("col" + dgvInvoices.Columns.Count, header);
        cboService.Items.AddRange(["Mọi hình thức", "Tại quán", "Mang về"]);
        SalesStyle.Page(this, lblTitle, "Hóa đơn");
        SalesStyle.Card(cboService, 4);
        SalesStyle.Card(cboMethod, 4);
        SalesStyle.Card(dtpFrom, 4);
        SalesStyle.Card(dtpTo, 4);
        SalesStyle.Card(dgvInvoices);
        SalesStyle.Card(tlpDetail);
        SalesStyle.Grid(dgvInvoices, -1, 6);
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
        dtpFrom.AccessibleName = "Từ ngày";
        dtpTo.AccessibleName = "Đến ngày";
        dtpFrom.Value = dtpTo.Value = DateTime.Today;
        dtpFrom.ValueChanged += (_, _) => LoadFromDatabase();
        dtpTo.ValueChanged += (_, _) => LoadFromDatabase();
        cboMethod.SelectedIndexChanged += (_, _) => RenderInvoices();
        cboService.SelectedIndexChanged += (_, _) => RenderInvoices();
        txtSearch.TextChanged += (_, _) => RenderInvoices();
        btnRefresh.Click += (_, _) => LoadFromDatabase();
        LoadFromDatabase();
        dgvInvoices.SelectionChanged += (_, _) => RenderPreview();
        btnPrint.Click += (_, _) =>
        {
            if (dgvInvoices.CurrentRow?.Tag is Invoice invoice) dlgReceipt.ShowInvoice(this, invoice);
        };
        btnExportExcel.Click += (_, _) => ExportInvoices();
    }

    internal void LoadInvoices(IReadOnlyList<Invoice> invoices)
    {
        _invoices = invoices;
        LoadFromDatabase();
    }

    private void LoadFromDatabase()
    {
        try
        {
            var dbInvoices = _invoiceBll.LoadInvoices(dtpFrom.Value.Date, dtpTo.Value.Date);
            if (dbInvoices.Count > 0 || _invoices.Count == 0)
                _invoices = dbInvoices;
        }
        catch
        {
            // Giữ dữ liệu hiện có nếu chưa kết nối được DB
        }
        RenderInvoices();
    }

    private void RenderInvoices()
    {
        string? selected = (dgvInvoices.CurrentRow?.Tag as Invoice)?.Code;
        string query = txtSearch.Text.Trim();
        _visible = _invoices.Where(i =>
            i.PaidAt.Date >= dtpFrom.Value.Date && i.PaidAt.Date <= dtpTo.Value.Date &&
            (cboMethod.SelectedIndex <= 0 || cboMethod.Text == i.Method) &&
            (cboService.SelectedIndex <= 0 || (i.Table == "Mang về") == (cboService.SelectedIndex == 2)) &&
            $"{i.Code} {i.Order.Code} {i.Table} {i.Cashier}".Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(i => i.PaidAt).ToArray();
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
