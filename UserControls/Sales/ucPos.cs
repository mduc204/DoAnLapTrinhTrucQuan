using System.Data;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Dialogs;
using DoAnLapTrinhTrucQuan.Models;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales;

public partial class ucPos : UserControl
{
    private sealed record Product(string Code, string Name, string Category, decimal Price, string Status, string? ImagePath)
    {
        public bool Available => Status == "Đang bán";
    }
    private Product[] Products = [];
    private readonly VoucherBLL _voucherBLL = new();
    private readonly DoAnLapTrinhTrucQuan.BLL.PaymentBLL _paymentBLL = new();
    private readonly InvoiceBLL _invoiceBLL = new();
    internal string Cashier { get; set; } = Environment.UserName;
    internal void Reload(IReadOnlyList<DiningTable> tables, SalesDAL.OrderData data)
    {
        var changedDrafts = _drafts.Keys.Where(HasDraft).ToHashSet();
        foreach (var table in tables)
            table.Order = data.Open.GetValueOrDefault(table.Id);
        _takeaway.Order = data.Open.GetValueOrDefault(string.Empty);
        _history = data.History;
        foreach (var table in _drafts.Keys.ToArray())
            if ((!tables.Contains(table) && table != _takeaway) ||
                _drafts[table].Revision != (table.Order?.Revision ?? 0) ||
                (table.Order != null && table.Order.Code != _drafts[table].Code))
            {
                if (changedDrafts.Contains(table))
                {
                    var draft = _drafts[table];
                    var lines = string.Join(Environment.NewLine, draft.Lines.Select(l => $"{l.Quantity} × {l.Name} {l.Note}"));
                    MessageBox.Show(this, $"{TableName(table)} đã thay đổi ở nơi khác. Bản nháp chưa được lưu. " +
                        $"Hãy đối chiếu với đơn mới trước khi gọi thêm món.\n\n{lines}", "Đơn đã thay đổi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                _drafts.Remove(table);
            }
    }

    private readonly DiningTable _takeaway = new("Mang về", 0, Area.Indoor, TableState.Empty);
    private readonly Dictionary<DiningTable, Order> _drafts = [];
    private List<SalesRecord> _history = [];

    internal IEnumerable<SalesRecord> GetOrders(IEnumerable<DiningTable> tables)
    {
        foreach (var table in tables.Append(_takeaway))
            if (table.Order is { } order)
                yield return new SalesRecord(order, TableName(table), table, "Chưa thu");
        foreach (var record in _history)
            yield return record;
    }

    internal void CancelOrder(SalesRecord record)
    {
        var table = record.ActiveTable;
        if (table is null || table.Order?.Code != record.Order.Code) return;
        if (!SalesDAL.Run(() => SalesDAL.Save(record.Order, table == _takeaway ? null : table.Id, 1))) return;
        _history.Add(record with { ActiveTable = null, PaymentStatus = "Đã hủy", Cancelled = true });
        _drafts.Remove(table);
        table.Order = null;
        table.State = TableState.Empty;
        table.Note = "Đơn đã hủy";
    }
    private DiningTable? _table;

    private bool _loading;
    internal event Action? ReturnRequested;

    public ucPos()
    {
        InitializeComponent();
        SalesStyle.Header(tlpPos, tlpContext);
        SalesStyle.FilterGrid(tlpCatalog, 4);
        cboCategory.Items.Add("Tất cả món");
        cboCategory.SelectedIndex = 0;
        cboStock.Items.AddRange(["Tất cả trạng thái", "Đang bán", "Hết món", "Tạm ngưng"]);
        cboStock.SelectedIndex = 0;
        dgvCart.Columns.Add("colProduct", "Món / Pha chế");
        dgvCart.Columns.Add("colQuantity", "SL");
        dgvCart.Columns.Add("colAmount", "Thành tiền");
        dgvCart.Columns.Add("colNote", "Ghi chú (nhấp đúp)");
        dgvCart.CellDoubleClick += (_, e) =>
        {
            if (_table == null || e.RowIndex < 0 || e.ColumnIndex != 3) return;
            var order = _drafts[_table];
            var lines = order.Lines.ToArray();
            var line = lines[e.RowIndex];
            int sent = SentQuantity(line);
            if (sent >= line.Quantity) { MessageBox.Show("Món đã gửi bếp. Thêm dòng mới để ghi yêu cầu khác."); return; }
            var note = Microsoft.VisualBasic.Interaction.InputBox("Ghi chú món", line.Name, line.Note);
            if (note.Length > 500) { MessageBox.Show("Ghi chú tối đa 500 ký tự."); return; }
            if (note == line.Note) return;
            if (sent > 0)
            {
                lines[e.RowIndex] = line with { Quantity = sent };
                lines = [..lines, line with { Quantity = line.Quantity - sent, Note = note }];
            }
            else lines[e.RowIndex] = line with { Note = note };
            _drafts[_table] = order with { Lines = lines.GroupBy(l => (l.ProductId,l.UnitPrice,l.Note)).Select(g => g.First() with { Quantity = g.Sum(l => l.Quantity) }).ToArray() };
            RenderCart(e.RowIndex);
        };
        dgvCart.Columns[0].FillWeight = 165;
        dgvCart.Columns[1].FillWeight = 38;
        SalesStyle.Page(this, lblHeading, "Bán hàng");
        SalesStyle.Card(cboService, 4);
        SalesStyle.Card(cboStock, 4);
        SalesStyle.Card(tlpCart);
        SalesStyle.Card(cboCategory, 4);
        SalesStyle.Filter(cboCategory, "Nhóm");
        SalesStyle.Filter(cboStock, "Trạng thái");
        SalesStyle.Filter(cboService, "Hình thức");
        SalesStyle.Grid(dgvCart, 1, 2);
        tlpCart.BackColor = Color.White;
        tlpCart.Padding = Padding.Empty;
        SalesStyle.Summary(lblTotal);
        SalesStyle.Summary(lblCart);
        SalesStyle.Summary(lblOrderInfo);
        SalesStyle.ActionButton(btnPayOrder, true);
        foreach (var button in new[] { btnReturn, btnIncrease, btnDecrease, btnRemoveItem, btnApplyVoucher, btnSaveOrder, btnDiscardChanges, btnPrintEstimate })
            SalesStyle.ActionButton(button);
        btnRemoveItem.ForeColor = UIHelper.DangerRed;
        dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCart.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 4, 0, 4);
        dgvCart.RowTemplate.MinimumHeight = 50;
        dgvCart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        dgvCart.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        cboService.Format += (_, args) => { if (args.ListItem is DiningTable t) args.Value = TableName(t); };
        cboService.FormattingEnabled = true;
        cboService.SelectedIndexChanged += (_, _) =>
        {
            if (!_loading && cboService.SelectedItem is DiningTable t) SalesDAL.Run(() => LoadOrder(t));
        };
        flpProducts.SizeChanged += (_, _) => ResizeProductCards();
        cboCategory.SelectedIndexChanged += (_, _) => RenderProducts();
        cboStock.SelectedIndexChanged += (_, _) => RenderProducts();
        txtSearchProduct.TextChanged += (_, _) => RenderProducts();
        btnIncrease.Click += (_, _) => ChangeQuantity(1);
        btnDecrease.Click += (_, _) => ChangeQuantity(-1);
        btnRemoveItem.Click += (_, _) => ChangeQuantity(int.MinValue);
        btnApplyVoucher.Click += (_, _) => ApplyVoucher();
        btnSaveOrder.Click += (_, _) => SaveOrder();
        btnPayOrder.Click += (_, _) => PayOrder();
        btnDiscardChanges.Click += (_, _) =>
        {
            if (_table is null) return;
            var draft = _drafts[_table];
            _drafts[_table] = _table.Order ?? (draft with { Lines = [], Voucher = "", Discount = 0 });
            RenderCart();
        };
        btnPrintEstimate.Click += (_, _) =>
        {
            if (_table is not null) dlgReceipt.ShowReceipt(this, TableName(_table), _drafts[_table], null);
        };
        btnReturn.Click += (_, _) => ReturnRequested?.Invoke();
        RenderProducts();
    }

    private string TableName(DiningTable table) => table == _takeaway ? "Mang về" : $"Tại quán · Bàn {table.Id}";

    internal void OpenSale(IReadOnlyList<DiningTable> tables, DiningTable? requested, DataTable productRows, string nextCode)
    {
        var products = productRows.AsEnumerable()
            .Select(row => new Product(row["Code"].ToString() ?? string.Empty,
                row["Name"].ToString() ?? string.Empty, row["CategoryName"].ToString() ?? string.Empty,
                Convert.ToDecimal(row["Price"]), (string)row["SaleStatus"], row.Field<string>("ImageUrl")))
            .ToArray();
        if (!Products.SequenceEqual(products) || cboCategory.Items.Count == 0)
        {
            Products = products;
            cboCategory.Items.Clear();
            cboCategory.Items.Add("Tất cả món");
            cboCategory.Items.AddRange(Products.Select(p => p.Category).Distinct().ToArray());
            cboCategory.SelectedIndex = 0;
            RenderProducts();
        }
        var choices = tables.Where(t => t.State is TableState.Serving or TableState.Empty).Append(_takeaway).ToArray();
        _loading = true;
        cboService.Items.Clear();
        cboService.Items.AddRange(choices);
        var selected = requested ?? _table;
        if (selected is null || !choices.Contains(selected)) selected = choices[0];
        cboService.SelectedItem = selected;
        _loading = false;
        LoadOrder(selected, nextCode);
    }

    private void LoadOrder(DiningTable table, string? nextCode = null)
    {
        _table = table;
        if (!_drafts.ContainsKey(table))
            _drafts[table] = table.Order ?? new Order(nextCode ?? SalesDAL.NextCode(), DateTime.Now, table == _takeaway ? 0 : 1, []);
        RenderCart();
    }

    private void RenderProducts()
    {
        flpProducts.SuspendLayout();
        while (flpProducts.Controls.Count > 0) flpProducts.Controls[0].Dispose();
        string query = txtSearchProduct.Text.Trim();
        foreach (var product in Products)
        {
            if (cboCategory.SelectedIndex > 0 && product.Category != cboCategory.Text) continue;
            if (cboStock.SelectedIndex > 0 && product.Status != cboStock.Text) continue;
            if (!(product.Name + " " + product.Code).Contains(query, StringComparison.CurrentCultureIgnoreCase)) continue;

            var card = new RoundedPanel
            {
                Name = "pnlProduct_" + product.Code,
                Size = new Size(184, 160),
                Padding = new Padding(8),
                Margin = new Padding(4),
                BackColor = Color.White
            };
            var badge = new Label
            {
                Text = $"{product.Code}   ·   {product.Status}",
                Dock = DockStyle.Top,
                Height = 24,
                Font = UIHelper.FontBold,
                ForeColor = product.Available ? UIHelper.BadgeGreenText : product.Status == "Hết món" ? UIHelper.BadgeOrangeText : UIHelper.BadgeRedText
            };
            var title = new Label
            {
                Text = product.Name,
                Dock = DockStyle.Fill,
                Font = UIHelper.FontBold,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var add = new RoundedButton
            {
                Name = "btnAddProduct_" + product.Code,
                Tag = product,
                Text = Invoice.Money(product.Price) + (product.Available ? "    +" : ""),
                Dock = DockStyle.Bottom,
                Height = 32,
                Enabled = product.Available
            };
            SalesStyle.ActionButton(add);
            if (!product.Available)
            {
                add.NormalBackColor = UIHelper.BadgeGrayBg;
                add.ForeColor = UIHelper.TextMuted;
            }
            add.Click += (_, _) => AddProduct(product);
            card.Controls.AddRange([title, add, badge]);
            if (File.Exists(product.ImagePath))
            {
                try
                {
                    using var file = File.OpenRead(product.ImagePath);
                    using var image = Image.FromStream(file);
                    var thumb = new PictureBox { Dock = DockStyle.Left, Width = 48, SizeMode = PictureBoxSizeMode.Zoom,
                        Image = new Bitmap(image) };
                    thumb.Disposed += (_, _) => thumb.Image?.Dispose();
                    card.Controls.Add(thumb);
                    card.Controls.SetChildIndex(thumb, 1);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
            }
            flpProducts.Controls.Add(card);
        }
        if (flpProducts.Controls.Count == 0)
            flpProducts.Controls.Add(new Label { AutoSize = true, Text = "Không tìm thấy món phù hợp." });
        ResizeProductCards();
        flpProducts.ResumeLayout();
    }

    private void ResizeProductCards()
    {
        int width = flpProducts.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        int columns = Math.Max(1, width / 192);
        flpProducts.SuspendLayout();
        try
        {
            foreach (Panel card in flpProducts.Controls.OfType<Panel>())
                card.Width = Math.Max(144, width / columns - card.Margin.Horizontal);
        }
        finally
        {
            flpProducts.ResumeLayout(true);
        }
    }

    internal bool HasDraft(DiningTable table) => _drafts.TryGetValue(table, out var draft) &&
        draft.Lines.Length > 0 && (table.Order == null || !draft.Lines.SequenceEqual(table.Order.Lines) ||
        draft.Voucher != table.Order.Voucher);

    private bool AllowVoucherReset(Order order)
    {
        if (order.Voucher.Length == 0) return true;
        if (!Session.CanCollect)
        {
            MessageBox.Show(this, "Đơn đã áp dụng voucher. Vui lòng nhờ thu ngân điều chỉnh.", "Thay đổi đơn");
            return false;
        }
        return MessageBox.Show(this, "Đổi món sẽ bỏ voucher. Tiếp tục?", "Thay đổi đơn",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    private void AddProduct(Product product)
    {
        if (_table is null) return;
        var order = _drafts[_table];
        if (!AllowVoucherReset(order)) return;
        var lines = order.Lines.ToList();
        int index = lines.FindIndex(l => l.ProductId == product.Code && l.Note == "" && l.UnitPrice == product.Price);
        if (index < 0) lines.Add(new OrderLine(product.Name, 1, product.Price, product.Code));
        else lines[index] = lines[index] with { Quantity = lines[index].Quantity + 1 };
        _drafts[_table] = order with { Lines = lines.ToArray(), Voucher = "", Discount = 0 };
        RenderCart(index < 0 ? lines.Count - 1 : index);
    }

    private int SentQuantity(OrderLine line) => _table?.Order?.Lines
        .Where(l => l.ProductId == line.ProductId && l.Note == line.Note && l.UnitPrice == line.UnitPrice).Sum(l => l.Quantity) ?? 0;

    private void ChangeQuantity(int delta)
    {
        if (_table is null || dgvCart.CurrentRow is null) return;
        var order = _drafts[_table];
        int index = dgvCart.CurrentRow.Index;
        var lines = order.Lines.ToList();
        var line = lines[index];
        int quantity = Math.Max(SentQuantity(line), line.Quantity + delta);
        if (quantity == line.Quantity || !AllowVoucherReset(order)) return;
        if (quantity == 0) lines.RemoveAt(index);
        else lines[index] = line with { Quantity = quantity };
        _drafts[_table] = order with { Lines = lines.ToArray(), Voucher = "", Discount = 0 };
        RenderCart(index);
    }

    private void ApplyVoucher()
    {
        if (_table is null) return;
        string code = txtVoucher.Text.Trim().ToUpperInvariant();
        var order = _drafts[_table];
        if (code.Length == 0)
        {
            _drafts[_table] = order with { Voucher = string.Empty, Discount = 0 };
            RenderCart();
            return;
        }

        if (!_voucherBLL.ApplyVoucher(code, order.Subtotal, _table == _takeaway,
            out decimal discount, out string errorMessage))
        {
            MessageBox.Show(this, errorMessage, "Áp dụng voucher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _drafts[_table] = order with { Voucher = code, Discount = discount };
        RenderCart();
    }

    private void RenderCart(int selection = 0)
    {
        if (_table is null) return;
        var order = _drafts[_table];
        lblCart.Text = TableName(_table);
        lblOrderInfo.Text = $"{order.Code}     ·     Giờ vào {order.OpenedAt}";
        dgvCart.Rows.Clear();
        foreach (var line in order.Lines)
        {
            int sent = SentQuantity(line);
            string state = sent == 0 ? "Mới thêm" : sent == line.Quantity ? "Đã gửi bếp" : $"{sent} đã gửi · {line.Quantity - sent} mới";
            dgvCart.Rows.Add(line.Name + "\n" + state, line.Quantity, Invoice.Money(line.Amount), line.Note);
        }
        if (dgvCart.Rows.Count > 0)
            dgvCart.CurrentCell = dgvCart.Rows[Math.Min(selection, dgvCart.Rows.Count - 1)].Cells[0];
        txtVoucher.Text = order.Voucher;
        lblTotal.Text = $"Tạm tính {Invoice.Money(order.Subtotal)}   ·   Giảm {Invoice.Money(order.Discount)}\nTổng thanh toán    {Invoice.Money(order.Total)}";
        btnPrintEstimate.Enabled = btnSaveOrder.Enabled = order.Lines.Length > 0;
        btnPayOrder.Visible = Session.CanCollect;
        btnPayOrder.Enabled = Session.CanCollect && order.Lines.Length > 0;
        btnApplyVoucher.Enabled = txtVoucher.Enabled = Session.CanCollect;
    }

    private void SaveOrder()
    {
        if (_table is null || _drafts[_table].Lines.Length == 0) return;
        var draft = _drafts[_table];
        int revision = 0;
        if (!SalesDAL.Run(() => revision = SalesDAL.Save(draft, _table == _takeaway ? null : _table.Id, 0))) return;
        _table.Order = _drafts[_table] = draft with { Revision = revision };
        _table.State = TableState.Serving;
        RenderCart();
    }

    internal void PayOrder()
    {
        if (!Session.CanCollect) return;
        if (_table is null || _drafts[_table].Lines.Length == 0) return;
        if (Collect(this, _table, _drafts[_table])) ReturnRequested?.Invoke();
    }

    internal bool CollectSavedOrder(IWin32Window owner, SalesRecord record)
    {
        if (!Session.CanCollect || record.Cancelled || record.ActiveTable is not { } table ||
            table.Order != record.Order || record.Order.Lines.Length == 0) return false;
        if (HasDraft(table))
        {
            MessageBox.Show(owner, "Đơn có thay đổi chưa lưu. Hãy mở Bán hàng để kiểm tra trước khi tính tiền.",
                "Mộc Cafe", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return Collect(owner, table, record.Order);
    }

    private bool Collect(IWin32Window owner, DiningTable table, Order order)
    {
        using var paymentDialog = new dlgPayment(TableName(table), order);
        if (paymentDialog.ShowDialog(owner) != DialogResult.OK) return false;

        string tableName = TableName(table);
        string? tableCode = table == _takeaway ? null : table.Id;
        if (!_paymentBLL.CompletePayment(order, tableCode, paymentDialog.PaymentMethod,
            paymentDialog.Received, out var paymentRecord, out string errorMessage))
        {
            MessageBox.Show(owner, errorMessage, "Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        Invoice? invoice = null;
        string? invoiceLoadError = null;
        try
        {
            invoice = _invoiceBLL.GetInvoiceByCode(paymentRecord!.InvoiceCode);
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            invoiceLoadError = ex.Message;
        }

        _drafts.Remove(table);
        table.Order = null;
        table.State = TableState.Empty;
        table.Note = "Khách vừa thanh toán";
        if (_table == table) _table = null;
        if (invoice is null)
        {
            string reason = invoiceLoadError is null ? "Không tìm thấy bản ghi hóa đơn." : invoiceLoadError;
            MessageBox.Show(owner, $"Đã thanh toán nhưng không tải được hóa đơn {paymentRecord!.InvoiceCode}: {reason}",
                "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else if (paymentDialog.PrintReceipt)
        {
            dlgReceipt.ShowInvoice(owner, invoice);
        }
        return true;
    }
}
