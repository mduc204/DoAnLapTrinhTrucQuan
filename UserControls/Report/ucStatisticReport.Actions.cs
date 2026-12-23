using System.Data;
using System.Drawing.Printing;
using ClosedXML.Excel;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan;

public partial class ucStatisticReport
{
    private void SetActions(bool enabled)
    {
        btnXuatExcel.Enabled = btnXuatPdf.Enabled = btnInBaoCao.Enabled = lnkViewAllMenu.Enabled = enabled;
        cashShift.Enabled = enabled && cashShift.Items.Count > 0;
        if (!enabled) btnXacNhanKetCa.Enabled = false;
    }

    private static void RunAction(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private readonly ComboBox cashShift = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private Label cashCounted = null!;
    private DataRow? SelectedShift => cashShift.SelectedIndex < 0 ? null : currentData.Shifts.Rows[cashShift.SelectedIndex];

    private void ShowCash(ReportSnapshot data)
    {
        lblCashierAvatar.Visible = lblCashierRole.Visible = false;
        cashShift.Items.Clear();
        foreach (DataRow row in data.Shifts.Rows)
        {
            string state = row.IsNull("Opening") ? "Chưa nhập" : row.IsNull("Counted") ? "Đang mở" : "Đã chốt";
            cashShift.Items.Add($"{row["BusinessDate"]:dd/MM/yyyy} · Ca {row["Name"]} · {state}");
        }
        cashShift.Enabled = cashShift.Items.Count > 0;
        if (cashShift.Enabled)
        {
            int saved = data.Shifts.Rows.Cast<DataRow>().ToList().FindIndex(r => !r.IsNull("Opening"));
            cashShift.SelectedIndex = Math.Max(0, saved);
        }
        else DisplayShift();
    }

    private void DisplayShift()
    {
        var row = SelectedShift;
        bool closed = row != null && !row.IsNull("Counted");
        bool saved = row != null && !row.IsNull("Opening");
        btnXacNhanKetCa.Visible = row != null && !closed;
        btnXacNhanKetCa.Enabled = cashShift.Enabled && !closed && Session.EmployeeId > 0;
        btnXacNhanKetCa.Text = "Nhập quỹ / Bàn giao ca";
        lblCashOpenVal.Text = lblCashOutVal.Text = saved ? "" : "Chưa nhập";
        cashCounted.Text = lblCashDiffVal.Text = "Chưa kiểm kê";
        lblCashTotalVal.Text = "Chưa đủ dữ liệu";
        lblCashDiffVal.ForeColor = TextMuted;
        pnlCashDiffBar.BackColor = CreamBorder;
        if (row == null)
        {
            if (!currentData.Shifts.Columns.Contains("Opening"))
            {
                lblCashStatusBadge.Text = "Chưa thiết lập";
                lblCashInVal.Text = $"{currentData.CashIn:N0} đ";
                lblCashierName.Text = "Thiếu bảng CashHandover. Chưa thể bàn giao ca.";
                return;
            }
            lblCashStatusBadge.Text = "Theo thu ngân";
            lblCashInVal.Text = $"{currentData.CashIn:N0} đ";
            lblCashOpenVal.Text = lblCashOutVal.Text = cashCounted.Text = lblCashDiffVal.Text = lblCashTotalVal.Text = "Két chung";
            lblCashierName.Text = "Chọn Tất cả nhân viên và nhấn Áp dụng để xem quỹ từng ca.";
            return;
        }
        decimal sales = (decimal)row[closed ? "Sales" : "CashSales"];
        lblCashInVal.Text = $"{sales:N0} đ";
        lblCashStatusBadge.Text = closed ? "Đã bàn giao" : "Chưa bàn giao";
        lblCashierName.Text = "Nhập tiền đầu ca và khoản chi để tính số dư dự kiến.";
        if (!saved) return;
        decimal opening = (decimal)row["Opening"], expenses = (decimal)row["Expenses"];
        decimal expected = opening + sales - expenses;
        lblCashOpenVal.Text = $"{opening:N0} đ";
        lblCashOutVal.Text = $"{expenses:N0} đ";
        lblCashTotalVal.Text = $"{expected:N0} đ";
        lblCashierName.Text = $"{(closed ? "Bàn giao" : "Cập nhật")} · {row["FullName"]} · {row["ConfirmedAt"]:HH:mm dd/MM}";
        if (!closed) return;
        decimal counted = (decimal)row["Counted"];
        decimal difference = counted - expected;
        cashCounted.Text = $"{counted:N0} đ";
        lblCashDiffVal.Text = $"{difference:N0} đ";
        lblCashDiffVal.ForeColor = difference == 0 ? Color.DarkGreen : Color.Firebrick;
        pnlCashDiffBar.BackColor = difference == 0 ? Color.Honeydew : Color.MistyRose;
        if (sales != (decimal)row["CashSales"])
            lblCashierName.Text += $"\nThu hiện tại {row["CashSales"]:N0} đ, khác lúc chốt.";
    }

    private void ConfirmCash()
    {
        if (SelectedShift is not DataRow row || !row.IsNull("Counted")) return;
        using var form = new Dialogs.dlgCashHandover(cashShift.Text, (decimal)row["CashSales"],
            row.Field<decimal?>("Opening") ?? 0, row.Field<decimal?>("Expenses") ?? 0);
        var result = form.ShowDialog(this);
        if (result != DialogResult.OK && result != DialogResult.Retry) return;
        int selected = cashShift.SelectedIndex;
        ReportDAL.SaveCash(row, form.Opening, form.Expenses, result == DialogResult.OK ? form.Counted : null);
        LoadReport(activeTab);
        if (cashShift.Enabled && selected < cashShift.Items.Count) cashShift.SelectedIndex = selected;
    }

    private Form CreateItemsForm()
    {
        var items = currentData.Items.Copy();
        decimal gross = items.AsEnumerable().Sum(r => (decimal)r[3]);
        items.Columns.Add("Tỷ trọng", typeof(decimal));
        foreach (DataRow row in items.Rows) row[5] = gross == 0 ? 0 : (decimal)row[3] / gross;
        var form = new Form { Text = "Tất cả món đã bán", StartPosition = FormStartPosition.CenterParent,
            Size = new Size(1080, 540), MinimumSize = new Size(700, 360) };
        var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
        UIHelper.StyleDataGridView(grid);
        grid.AutoGenerateColumns = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.RowTemplate.MinimumHeight = 38;
        grid.DataBindingComplete += (_, _) =>
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                int i = column.Index;
                column.MinimumWidth = i switch { 0 => 228, 1 => 70, 4 => 170, _ => 125 };
                column.FillWeight = column.MinimumWidth;
                if (i == 0) column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                else
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    column.DefaultCellStyle.Format = i == 5 ? "P1" : i == 1 ? "N0" : "#,##0' đ'";
                    column.DefaultCellStyle.NullValue = "Thiếu công thức";
                }
            }
        };
        form.Controls.Add(grid);
        form.Controls.Add(new Label { Dock = DockStyle.Top, Height = 48, TextAlign = ContentAlignment.MiddleLeft,
            Text = $"  {currentData.DateRangeText}   ·   {currentData.Filter.Caption}" });
        form.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 54, TextAlign = ContentAlignment.MiddleCenter,
            Text = items.Rows.Count == 0 ? "Không có món đã bán trong kỳ này." :
                $"{items.Rows.Count} món   ·   SL {items.AsEnumerable().Sum(r => (int)r[1]):N0}   ·   Trước giảm {gross:N0} đ   ·   Giảm {currentData.Discount:N0} đ   ·   Thuần {currentData.NetRevenue:N0} đ" });
        grid.DataSource = items;
        return form;
    }

    private void ShowItems()
    {
        using var form = CreateItemsForm();
        form.ShowDialog(this);
    }

    private IEnumerable<(string Name, object Value)> Summary(bool includePeriod = true)
    {
        var d = currentData;
        if (includePeriod)
        {
            yield return ("Thời gian", d.DateRangeText);
            yield return ("Bộ lọc", d.Filter.Caption);
        }
        yield return ("Doanh thu thuần (đ)", d.NetRevenue);
        yield return ("Số đơn", d.TotalOrders);
        yield return ("Trung bình mỗi đơn (đ)", d.AvgOrder);
        yield return ("Giảm giá (đ)", d.Discount);
        yield return ("Giá vốn ước tính (đ)", d.MissingCost ? "Thiếu công thức" : d.Cogs);
        yield return ("Lãi gộp ước tính (đ)", d.MissingCost ? "Thiếu công thức" : d.GrossProfit);
        foreach (var payment in d.Payments)
            yield return ($"{payment.Name} · {payment.TxCount} GD (đ)", payment.Amount);
        if (SelectedShift is DataRow row)
        {
            yield return ("Két đang xem", cashShift.Text);
            yield return ("Tiền bán hàng của ca (đ)", row["CashSales"]);
            if (row.IsNull("Opening")) yield break;
            yield return ("Người cập nhật", row["FullName"]);
            yield return ("Đầu ca (đ)", row["Opening"]);
            yield return ("Chi (đ)", row["Expenses"]);
            decimal sales = (decimal)row[row.IsNull("Counted") ? "CashSales" : "Sales"];
            decimal expected = (decimal)row["Opening"] + sales - (decimal)row["Expenses"];
            yield return ("Dự kiến trong két", expected);
            if (row.IsNull("Counted")) yield break;
            yield return ("Thu khi bàn giao (đ)", row["Sales"]);
            yield return ("Thực đếm (đ)", row["Counted"]);
            yield return ("Chênh lệch", (decimal)row["Counted"] - expected);
        }
    }

    private string? SavePath(string extension)
    {
        using var dialog = new SaveFileDialog { Filter = $"{extension.ToUpperInvariant()}|*.{extension}",
            FileName = $"DoanhThu_{currentData.Filter.Start:yyyyMMdd}_{currentData.Filter.End.AddDays(-1):yyyyMMdd}.{extension}" };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    private void ExportExcel()
    {
        if (SavePath("xlsx") is not string path) return;
        WriteWorkbook(path);
        var res = MessageBox.Show(
            this,
            $"Đã xuất báo cáo doanh thu ra tệp Excel thành công!\nĐường dẫn: {path}\n\nBạn có muốn mở tệp ngay không?",
            "Xuất Excel thành công",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

        if (res == DialogResult.Yes)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch { }
        }
    }

    private void WriteWorkbook(string path)
    {
        using var book = new XLWorkbook();
        var data = currentData;
        var filter = data.Filter;
        string period = $"{filter.Start:dd/MM/yyyy} – {filter.End.AddDays(-1):dd/MM/yyyy}  |  {filter.Caption}";
        const string money = "#,##0 \"đ\"";
        var sheet = book.AddWorksheet("Doanh thu");
        int index = 5;
        foreach (var (name, value) in Summary(includePeriod: false))
        {
            sheet.Cell(index, 1).Value = name;
            var cell = sheet.Cell(index, 2);
            cell.Value = XLCellValue.FromObject(value);
            if (cell.DataType == XLDataType.Number)
                cell.Style.NumberFormat.Format = name == "Số đơn" ? "#,##0" : money;
            if (name == "Doanh thu thuần (đ)") sheet.Range(index, 1, index, 2).Style.Font.Bold = true;
            index++;
        }
        if (!data.Shifts.Columns.Contains("Opening"))
        {
            sheet.Cell(index, 1).Value = "Bàn giao ca";
            sheet.Cell(index, 2).Value = "Chưa thiết lập";
        }
        sheet.Column(1).Width = 42;
        sheet.Column(2).Width = 58;
        ExcelHelper.FormatReportSheet(sheet, "BÁO CÁO DOANH THU", period, "Chỉ tiêu", "Giá trị");

        var hours = book.AddWorksheet("Theo giờ");
        for (int i = 0; i < 24; i++)
        {
            hours.Cell(i + 5, 1).Value = hourLabels[i];
            hours.Cell(i + 5, 2).Value = data.HourlyRevenue[i];
        }
        hours.Columns(1, 2).Width = 50;
        hours.Range("B5:B28").Style.NumberFormat.Format = money;
        ExcelHelper.FormatReportSheet(hours, "DOANH THU THEO GIỜ", period, "Giờ", "Doanh thu (đ)");

        var items = book.AddWorksheet("Món đã bán");
        var headers = data.Items.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToArray();
        if (data.Items.Rows.Count > 0)
        {
            items.Cell(5, 1).InsertData(data.Items);
            items.Range(5, 3, 4 + data.Items.Rows.Count, headers.Length).Style.NumberFormat.Format = money;
            items.Range(4, 1, 4 + data.Items.Rows.Count, headers.Length).SetAutoFilter();
        }
        items.Column(1).Width = 38;
        items.Column(2).Width = 12;
        items.Columns(3, headers.Length).Width = 24;
        ExcelHelper.FormatReportSheet(items, "MÓN ĐÃ BÁN", period, headers);
        book.SaveAs(path);
    }

    private void PrintReport(bool pdf, string? output = null)
    {
        using var doc = new PrintDocument { DocumentName = "Báo cáo doanh thu" };
        using var dialog = new PrintDialog { Document = doc, UseEXDialog = true };
        if (pdf)
        {
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            if (!doc.PrinterSettings.IsValid) throw new InvalidOperationException("Cần bật Microsoft Print to PDF trên Windows.");
            string? path = output ?? SavePath("pdf");
            if (path == null) return;
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = path;
        }
        else if (dialog.ShowDialog(this) != DialogResult.OK) return;
        doc.DefaultPageSettings.Margins = new Margins(30,30,40,40);
        using var font = new Font("Segoe UI", 10);
        using var title = new Font("Segoe UI", 14, FontStyle.Bold);
        var lines = Summary().Select(pair => pair.Value is decimal amount
            ? $"{pair.Name}    {amount:N0}" : $"{pair.Name}    {pair.Value}").ToList();
        lines.Add(" ");
        lines.Add("MÓN ĐÃ BÁN · TRƯỚC GIẢM");
        lines.AddRange(currentData.Items.AsEnumerable().Select(r => $"{r[0]}    × {r[1]}     {r[3]:N0} đ"));
        lines.Add("DOANH THU THEO GIỜ");
        lines.AddRange(hourLabels.Select((hour,i) => $"{hour}    {currentData.HourlyRevenue[i]:N0} đ"));
        int index = 0;
        doc.PrintPage += (_, e) =>
        {
            var bounds = e.MarginBounds;
            var g = e.Graphics!;
            g.DrawString("BÁO CÁO DOANH THU", title, Brushes.Black, bounds.Left, bounds.Top);
            float y = bounds.Top + 38;
            while (index < lines.Count)
            {
                float h = g.MeasureString(lines[index], font, bounds.Width).Height + 6;
                if (y+h > bounds.Bottom)
                {
                    if (y == bounds.Top + 38) throw new InvalidOperationException("Khổ giấy quá nhỏ.");
                    e.HasMorePages = true;
                    return;
                }
                g.DrawString(lines[index++], font, Brushes.Black, new RectangleF(bounds.Left, y, bounds.Width, h));
                y += h;
            }
        };
        doc.Print();
    }
}
