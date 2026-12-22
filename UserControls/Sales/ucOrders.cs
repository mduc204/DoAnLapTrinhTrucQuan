using DoAnLapTrinhTrucQuan.Dialogs;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

public partial class ucOrders : UserControl
{
    private static readonly string[] Stages = ["Đã nhận", "Đang chuẩn bị", "Sẵn sàng", "Đã phục vụ"];
    private sealed record KitchenBatch(string Name, decimal Price, int Quantity, int Stage, string ProductId, string Note);
    private readonly Dictionary<string, List<KitchenBatch>> _batches = [];
    private SalesRecord[] _records = [];
    private SalesRecord[] _visible = [];
    internal event Action? RefreshRequested;
    private bool _loading;
    private readonly RoundedButton btnAdvanceAll = new() { Name = "btnAdvanceAll", Dock = DockStyle.Fill };
    internal event Action<DiningTable?>? SaleRequested;
    internal event Action<SalesRecord>? CancelRequested;

    public ucOrders()
    {
        InitializeComponent();
        SalesStyle.Header(tlpPage, tlpHeader);
        SalesStyle.FilterGrid(tlpFilters, 4);
        tlpFilters.ColumnStyles[4] = new ColumnStyle(SizeType.Absolute, 0);
        SalesStyle.Filter(cboService, "Hình thức");
        SalesStyle.Filter(cboPayment, "Trạng thái");
        SalesStyle.Filter(cboKitchen, "Tiến độ");
        foreach (var column in new[] { "Mã đơn", "Giờ vào", "Bàn / Kênh", "Tổng tiền", "Bếp / Bar", "Thanh toán" })
            dgvOrders.Columns.Add("col" + dgvOrders.Columns.Count, column);
        dgvItems.Columns.Add("colItem", "Tên món");
        dgvItems.Columns.Add("colQuantity", "SL");
        dgvItems.Columns.Add("colStage", "Tiến độ");
        dgvItems.Columns[0].FillWeight = 155;
        dgvItems.Columns[1].FillWeight = 36;
        dgvItems.Columns[2].FillWeight = 80;
        SalesStyle.Page(this, lblTitle, "Đơn hàng");
        SalesStyle.Card(dgvOrders);
        SalesStyle.Card(tlpDetail);
        SalesStyle.Grid(dgvOrders, -1, 3);
        dgvOrders.Columns[0].MinimumWidth = LogicalToDeviceUnits(148);
        dgvOrders.Columns[0].DefaultCellStyle.Font = UIHelper.FontRegular;
        dgvOrders.Columns[3].DefaultCellStyle.Font = UIHelper.FontBold;
        dgvOrders.Columns[3].DefaultCellStyle.Padding = new Padding(0, 0, 8, 0);
        SalesStyle.Grid(dgvItems, 1);
        foreach (var grid in new[] { dgvOrders, dgvItems })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.RowTemplate.MinimumHeight = grid.RowTemplate.Height;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        }
        dgvOrders.VirtualMode = true;
        dgvOrders.CellValueNeeded += OrderCellValueNeeded;
        dgvOrders.Columns[2].FillWeight = 128;
        tlpDetail.BackColor = Color.White;
        SalesStyle.Summary(lblSummary);
        SalesStyle.Summary(lblDetail);
        SalesStyle.ActionButton(btnCreateOrder, true);
        SalesStyle.ActionButton(btnAdvance);
        SalesStyle.ActionButton(btnAdvanceAll, true);
        tlpDetail.RowStyles[2].Height = LogicalToDeviceUnits(150);
        tlpActions.RowCount = 3;
        tlpActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        foreach (Control action in tlpActions.Controls.Cast<Control>().OrderByDescending(c => tlpActions.GetRow(c)).ToArray())
            tlpActions.SetRow(action, tlpActions.GetRow(action) + 1);
        tlpActions.Controls.Add(btnAdvanceAll, 0, 0);
        tlpActions.SetColumnSpan(btnAdvanceAll, 2);
        btnAdvanceAll.Click += (_, _) => AdvanceAll();
        SalesStyle.ActionButton(btnRefresh);
        SalesStyle.ActionButton(btnPrintKitchen);
        SalesStyle.ActionButton(btnAddItems);
        SalesStyle.ActionButton(btnCancel);
        btnCancel.ForeColor = UIHelper.DangerRed;
        foreach (var grid in new[] { dgvOrders, dgvItems })
            foreach (DataGridViewColumn column in grid.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;
        cboService.Items.AddRange(["Mọi hình thức", "Tại quán", "Mang về"]);
        cboPayment.Items.AddRange(["Mọi thanh toán", "Chưa thu", "Đã thanh toán", "Đã hủy"]);
        cboKitchen.Items.AddRange(["Mọi tiến độ", ..Stages]);
        foreach (var filter in new[] { cboService, cboPayment, cboKitchen })
        {
            filter.SelectedIndex = 0;
            filter.SelectedIndexChanged += (_, _) => RenderOrders();
        }
        txtSearch.TextChanged += (_, _) => RenderOrders();
        dgvOrders.SelectionChanged += (_, _) => { if (!_loading) RenderDetails(); };
        dgvItems.SelectionChanged += (_, _) => UpdateAction();
        btnRefresh.Click += (_, _) => RefreshRequested?.Invoke();
        btnCreateOrder.Click += (_, _) => SaleRequested?.Invoke(null);
        btnAddItems.Click += (_, _) => { if (Selected?.ActiveTable is { } table) SaleRequested?.Invoke(table); };
        btnCancel.Click += (_, _) =>
        {
            if (Selected is { ActiveTable: not null } record &&
                MessageBox.Show(this, $"Hủy đơn {record.Order.Code}?", "Mộc Cafe", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                CancelRequested?.Invoke(record);
        };
        btnAdvance.Click += (_, _) => AdvanceItem();
        btnPrintKitchen.Click += (_, _) =>
        {
            if (Selected is not { } record) return;
            var lines = _batches[record.Order.Code].Select(b => $"{b.Quantity} × {b.Name} {b.Note}    {Stages[b.Stage]}");
            dlgReceipt.ShowText(this, $"PHIẾU BẾP   {record.Order.Code}\n{record.Table}\n\n" + string.Join("\n", lines), "Danh sách bếp");
        };
    }

    private SalesRecord? Selected => dgvOrders.CurrentCell is { RowIndex: var index } &&
        (uint)index < (uint)_visible.Length ? _visible[index] : null;

    private void OrderCellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
    {
        if ((uint)e.RowIndex >= (uint)_visible.Length) return;
        var record = _visible[e.RowIndex];
        var batches = _batches[record.Order.Code];
        e.Value = e.ColumnIndex switch
        {
            0 => record.Order.Code,
            1 => record.Order.OpenedAt,
            2 => record.Table,
            3 => Invoice.Money(record.Order.Total),
            4 => record.Cancelled || batches.Count == 0 ? "—" : Stages[batches.Min(b => b.Stage)],
            5 => record.PaymentStatus,
            _ => null
        };
    }

    internal void LoadOrders(IEnumerable<SalesRecord> records)
    {
        _records = records.OrderByDescending(record => record.Order.CreatedAt)
            .ThenByDescending(record => record.Order.Code)
            .ToArray();
        foreach (var record in _records)
        {
            if (!_batches.TryGetValue(record.Order.Code, out var batches))
                _batches[record.Order.Code] = batches = [];
            foreach (var line in record.Order.Lines)
            {
                int added = line.Quantity - batches.Where(b => b.ProductId == line.ProductId && b.Note == line.Note && b.Price == line.UnitPrice).Sum(b => b.Quantity);
                if (added > 0) batches.Add(new KitchenBatch(line.Name, line.UnitPrice, added, 0, line.ProductId, line.Note));
            }
        }
        RenderOrders();
    }

    private void RenderOrders()
    {
        string? selected = Selected?.Order.Code;
        _loading = true;
        int service = cboService.SelectedIndex;
        int payment = cboPayment.SelectedIndex;
        string status = cboPayment.Text;
        int kitchen = cboKitchen.SelectedIndex;
        string query = txtSearch.Text.Trim();
        var visible = _records.Where(r =>
            (service <= 0 || (r.Table == "Mang về") == (service == 2)) &&
            (payment <= 0 || r.PaymentStatus == status) &&
            (kitchen <= 0 || !r.Cancelled && _batches[r.Order.Code].Any(b => b.Stage == kitchen - 1)) &&
            (query.Length == 0 || (r.Order.Code + " " + r.Table).Contains(query, StringComparison.OrdinalIgnoreCase))).ToArray();
        _visible = visible;
        dgvOrders.RowCount = visible.Length;
        if (visible.Length > 0)
        {
            int index = selected == null ? 0 : Math.Max(0, Array.FindIndex(visible, r => r.Order.Code == selected));
            dgvOrders.CurrentCell = dgvOrders.Rows[index].Cells[0];
        }
        dgvOrders.Invalidate();
        lblSummary.Text = $"{visible.Length} đơn    ·    Chưa thu {Invoice.Money(visible.Where(r => r.ActiveTable != null).Sum(r => r.Order.Total))}    ·    Chờ ra món {visible.Where(r => !r.Cancelled).Sum(r => _batches[r.Order.Code].Where(b => b.Stage == 2).Sum(b => b.Quantity))} phần";
        _loading = false;
        RenderDetails();
    }

    private void RenderDetails()
    {
        var record = Selected;
        dgvItems.Rows.Clear();
        lblDetail.Text = record == null ? "Không có đơn phù hợp" : $"{record.Order.Code}   ·   {record.Table}";
        btnAddItems.Visible = Session.CanSell;
        btnCancel.Visible = Session.CanCollect;
        btnAddItems.Enabled = Session.CanSell && record?.ActiveTable != null;
        btnCancel.Enabled = Session.CanCollect && record?.ActiveTable != null;
        btnPrintKitchen.Enabled = record is { Cancelled: false };
        if (record != null)
            foreach (var batch in _batches[record.Order.Code])
                dgvItems.Rows[dgvItems.Rows.Add(batch.Note.Length == 0 ? batch.Name : $"{batch.Name} ({batch.Note})", batch.Quantity, record.Cancelled ? "Đã hủy" : Stages[batch.Stage])].Tag = batch;
        UpdateAction();
    }

    private void UpdateAction()
    {
        int stage = (dgvItems.CurrentRow?.Tag as KitchenBatch)?.Stage ?? 3;
        btnAdvance.Text = stage switch { 0 => "Làm món này", 1 => "Món đã xong", 2 => "Đã phục vụ món", _ => "Đã phục vụ" };
        btnAdvance.Enabled = Selected is { Cancelled: false } && stage < 3;
        int next = Selected is { Cancelled: false } record ? NextStage(record) : Stages.Length;
        btnAdvanceAll.Enabled = next < Stages.Length;
        btnAdvanceAll.Text = next switch
        {
            1 => "Cả đơn · Bắt đầu chuẩn bị",
            2 => "Cả đơn · Sẵn sàng phục vụ",
            3 => "Cả đơn · Xác nhận đã phục vụ",
            _ => Selected switch { null => "Chưa chọn đơn", { Cancelled: true } => "Đơn đã hủy", _ => "Đã phục vụ cả đơn" }
        };
    }

    private int NextStage(SalesRecord record) =>
        _batches[record.Order.Code].Select(b => b.Stage).DefaultIfEmpty(Stages.Length - 1).Min() + 1;

    private void AdvanceAll()
    {
        if (Selected is not { Cancelled: false } record) return;
        int next = NextStage(record);
        if (next >= Stages.Length) return;
        var batches = _batches[record.Order.Code];
        for (int i = 0; i < batches.Count; i++)
            if (batches[i].Stage < next)
                batches[i] = batches[i] with { Stage = next };
        RenderOrders();
    }

    private void AdvanceItem()
    {
        if (Selected is not { Cancelled: false } record || dgvItems.CurrentRow?.Tag is not KitchenBatch batch || batch.Stage >= 3) return;
        var batches = _batches[record.Order.Code];
        int index = dgvItems.CurrentRow.Index;
        batches[index] = batch with { Stage = batch.Stage + 1 };
        RenderOrders();
        if (Selected?.Order.Code == record.Order.Code) dgvItems.CurrentCell = dgvItems.Rows[index].Cells[0];
    }
}
