using System.Data;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.Dialogs;

internal sealed class dlgVoucherHistory : Form
{
    internal static string TotalDiscount(DataTable usage)
    {
        var total = usage.AsEnumerable().Sum(row => row.Field<decimal>("DiscountAmount"));
        return total.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đ";
    }

    public dlgVoucherHistory(DateTime month, DataTable usage)
    {
        Text = "Lịch sử áp dụng voucher";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        BackColor = UIHelper.BgMain;
        ClientSize = LogicalToDeviceUnits(new Size(704, 440));
        Padding = new Padding(LogicalToDeviceUnits(20));

        var heading = new Label
        {
            Text = $"Voucher đã áp dụng tháng {month:MM/yyyy}",
            Dock = DockStyle.Top, Height = LogicalToDeviceUnits(32),
            Font = UIHelper.FontTitleMedium, ForeColor = UIHelper.TextMain
        };
        var summary = new Label
        {
            Text = usage.Rows.Count == 0 ? "Chưa có đơn đã thanh toán dùng voucher trong tháng này"
                : $"{usage.Rows.Count} đơn đã thanh toán   ·   Tổng giảm giá {TotalDiscount(usage)}",
            Dock = DockStyle.Top, Height = LogicalToDeviceUnits(36),
            Font = UIHelper.FontRegular, ForeColor = UIHelper.PrimaryCoffee
        };
        var grid = new DataGridView { Dock = DockStyle.Fill };
        UIHelper.StyleDataGridView(grid);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Columns.Add("PaidAt", "Thanh toán lúc");
        grid.Columns.Add("OrderCode", "Mã đơn");
        grid.Columns.Add("VoucherCode", "Mã voucher");
        grid.Columns.Add("DiscountAmount", "Giảm giá (đ)");
        foreach (DataGridViewColumn column in grid.Columns)
            column.DataPropertyName = column.Name;
        grid.Columns[0].FillWeight = 144;
        grid.Columns[0].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        grid.Columns[3].DefaultCellStyle.Format = "N0";
        grid.Columns[3].DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        grid.Columns[0].DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        grid.Columns[3].DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
        grid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns[3].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns[3].DefaultCellStyle.Font = UIHelper.FontBold;
        grid.DataSource = usage;

        var footer = new Panel { Dock = DockStyle.Bottom, Height = LogicalToDeviceUnits(52), Padding = new Padding(0, LogicalToDeviceUnits(16), 0, 0) };
        var close = new RoundedButton { Text = "Đóng", DialogResult = DialogResult.Cancel, Dock = DockStyle.Right, Width = LogicalToDeviceUnits(112) };
        SalesStyle.ActionButton(close, true);
        CancelButton = close;
        footer.Controls.Add(close);
        Controls.AddRange([grid, summary, heading, footer]);
    }
}
