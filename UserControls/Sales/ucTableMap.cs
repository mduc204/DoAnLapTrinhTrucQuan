using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using Microsoft.Data.SqlClient;
using System.Data;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.UserControls.Sales
{
    public partial class ucTableMap : UserControl
    {
        private static readonly Color Ink = UIHelper.TextMain;
        private static readonly Color Muted = UIHelper.TextMuted;
        private static readonly Color Cream = UIHelper.BgMain;
        private static readonly Color Peach = UIHelper.HeaderBg;
        private static readonly Color Coffee = UIHelper.PrimaryCoffee;
        private static readonly Color Orange = UIHelper.AccentHighlight;

        private readonly List<DiningTable> _tables = [];
        private DiningTable? _selectedTable;
        internal IReadOnlyList<DiningTable> Tables => _tables;
        internal event Action<DiningTable, bool>? SaleRequested;
        internal event Action? RefreshRequested;
        internal event Action? ConfigureRequested;
        internal void LoadTables(DataTable rows)
        {
            var old = _tables.ToDictionary(t => t.Id);
            _tables.Clear();
            foreach (DataRow row in rows.Rows)
            {
                string id = (string)row["TableId"];
                int seats = (int)row["Seats"];
                var area = (Area)(int)row["MapArea"];
                var state = (TableState)(int)row["State"];
                if (!old.TryGetValue(id, out var t) || t.Area != area || t.Seats != seats)
                    t = new DiningTable(id,seats,area,state);
                t.State = state;
                _tables.Add(t);
            }
        }
        internal void RefreshOrders() => RenderTables();
        private Area? _selectedArea;

        public ucTableMap()
        {
            InitializeComponent();
            SalesStyle.Header(tlpPage, tlpHeader);
            SalesStyle.FilterGrid(tlpFilters, 3);
            SalesStyle.Page(this, lblTitle, "Sơ đồ bàn");
            SalesStyle.Card(cboArea, 4);
            SalesStyle.Card(cboTableStatus, 4);
            SalesStyle.Filter(cboArea, "Khu vực");
            SalesStyle.Filter(cboTableStatus, "Trạng thái");
            SalesStyle.Summary(lblSummary);
            lblIndoorSummary.BackColor = lblGardenSummary.BackColor = lblAirConditionedSummary.BackColor = Color.White;
            SalesStyle.ActionButton(btnRefresh);
            SalesStyle.ActionButton(btnConfigureTables, true);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            cboTableStatus.Items.AddRange(["Tất cả trạng thái", "Trống", "Đang phục vụ", "Tạm khóa"]);
            cboTableStatus.SelectedIndex = 0;
            cboArea.Items.Add("Tất cả khu vực");
            var areas = Enum.GetValues<Area>();
            foreach (var area in areas)
                cboArea.Items.Add(AreaName(area));
            cboArea.SelectedIndex = 0;
            cboArea.SelectedIndexChanged += (_, _) =>
            {
                _selectedArea = cboArea.SelectedIndex > 0 ? areas[cboArea.SelectedIndex - 1] : null;
                RenderTables();
            };
            btnRefresh.Click += (_, _) => RefreshRequested?.Invoke();
            btnConfigureTables.Visible = Session.CanManage;
            btnConfigureTables.Click += (_, _) =>
            {
                if (Session.CanManage) ConfigureRequested?.Invoke();
            };
            cboTableStatus.SelectedIndexChanged += (_, _) => RenderTables();
            txtSearch.TextChanged += (_, _) => RenderTables();
            flpTables.SizeChanged += (_, _) => ResizeTableCards();
            RenderTables();
        }

        private void RenderTables()
        {
            UpdateSummary();

            var filteredTables = _tables.Where(table =>
                (_selectedArea is null || table.Area == _selectedArea) &&
                (cboTableStatus.SelectedIndex <= 0 || (table.State == TableState.Locked ? 3 : (int)table.State + 1) == cboTableStatus.SelectedIndex) &&
                table.Id.Contains(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();

            if (!filteredTables.Contains(_selectedTable))
                _selectedTable = filteredTables.FirstOrDefault();

            flpTables.SuspendLayout();
            ClearControls(flpTables);
            foreach (var table in filteredTables)
                flpTables.Controls.Add(CreateTableCard(table));

            if (filteredTables.Length == 0)
            {
                var lblNoTables = CreateLabel("Không tìm thấy bàn phù hợp.", color: Muted);
                lblNoTables.Name = "lblNoTables";
                lblNoTables.AutoSize = true;
                flpTables.Controls.Add(lblNoTables);
            }

            ResizeTableCards();
            flpTables.ResumeLayout();
            RenderDetails();
        }

        private void UpdateSummary()
        {
            lblSummary.Text = $"{_tables.Count} bàn    ·    Trống {_tables.Count(t => t.State == TableState.Empty)}" +
                $"    ·    Đang phục vụ {_tables.Count(t => t.State == TableState.Serving)}" +
                $"    ·    Tạm khóa {_tables.Count(t => t.State == TableState.Locked)}";

            SetAreaSummary(Area.Indoor, lblIndoorSummary);
            SetAreaSummary(Area.Garden, lblGardenSummary);
            SetAreaSummary(Area.AirConditioned, lblAirConditionedSummary);
        }

        private void SetAreaSummary(Area area, Label summary)
        {
            var areaTables = _tables.Where(table => table.Area == area).ToArray();
            var busy = areaTables.Count(table => table.State == TableState.Serving || table.State == TableState.Cleaning);
            var locked = areaTables.Count(table => table.State == TableState.Locked);
            var lockedText = locked > 0 ? $"  ·  {locked} bảo trì" : "";
            summary.Text = $"{AreaName(area)}\n{busy} bàn bận / {areaTables.Length} bàn{lockedText}";
        }

        private void ResizeTableCards()
        {
            int availableWidth = flpTables.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int columns = availableWidth >= 606 ? 3 : availableWidth >= 404 ? 2 : 1;
            int cardWidth = Math.Max(160, availableWidth / columns - 6);
            foreach (Control control in flpTables.Controls)
            {
                if (control is Panel)
                    control.Width = cardWidth;
            }
        }

        private Panel CreateTableCard(DiningTable table)
        {
            var card = new RoundedPanel
            {
                Name = $"pnlTable_{table.Id}",
                Tag = table,
                Height = 176,
                Margin = new Padding(0, 0, 6, 6)
            };
            StyleTableCard(card, table);

            var layout = new TableLayoutPanel
            {
                Name = $"tlpTable_{table.Id}",
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                BackColor = Color.White,
                Padding = new Padding(6)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 21));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            card.Controls.Add(layout);

            var btnSelectTable = CreateButton($"btnTable_{table.Id}", $"{table.Id} · {table.Seats} chỗ", () => SelectTable(table), Color.White, Ink);
            btnSelectTable.Tag = table;
            btnSelectTable.TextAlign = ContentAlignment.MiddleLeft;
            btnSelectTable.Padding = new Padding(0);
            layout.Controls.Add(btnSelectTable, 0, 0);
            var lblState = CreateLabel(StateText(table.State), StateColor(table.State), Ink, true);
            lblState.TextAlign = ContentAlignment.MiddleCenter;
            layout.Controls.Add(lblState, 1, 0);
            AddSpanningControl(layout, CreateLabel(AreaName(table.Area), color: Muted), 1);

            string note = table.Order is { } order
                ? $"Đơn:  #{order.Code}\nGiờ vào:  {order.OpenedAt}\nTạm tính:  {Invoice.Money(order.Total)}"
                : table.Note;
            var lblDescription = CreateLabel(note, Cream, table.Order is null ? Muted : Ink);
            lblDescription.TextAlign = table.Order is null ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
            lblDescription.Click += (_, _) => SelectTable(table);
            AddSpanningControl(layout, lblDescription, 2);

            switch (table.State)
            {
                case TableState.Serving:
                    string action = table == _selectedTable ? "Thêm món" : "Chi tiết";
                    layout.Controls.Add(CreateButton($"btnOpenTable_{table.Id}", action, () => OpenTable(table), Peach, Ink), 0, 3);
                    if (!Session.CanCollect) layout.SetColumnSpan(layout.GetControlFromPosition(0, 3)!, 2);
                    if (Session.CanCollect) layout.Controls.Add(CreateButton($"btnPayTable_{table.Id}", "Thu tiền", () => SaleRequested?.Invoke(table, true), Coffee, Color.White), 1, 3);
                    break;
                case TableState.Empty:
                    AddSpanningControl(layout, CreateButton($"btnCreateOrder_{table.Id}", "Tạo đơn mới (POS)", () => SaleRequested?.Invoke(table, false), Coffee, Color.White), 3);
                    break;
                case TableState.Cleaning:
                    AddSpanningControl(layout, CreateButton($"btnMarkClean_{table.Id}", "✓  Đã dọn xong", () => MarkTableClean(table), Orange, Ink), 3);
                    break;
                case TableState.Locked:
                    var btnLocked = CreateButton($"btnCreateOrder_{table.Id}", "Khóa nhận khách", () => { }, Peach, Muted);
                    btnLocked.Enabled = false;
                    AddSpanningControl(layout, btnLocked, 3);
                    break;
            }

            return card;
        }

        private void OpenTable(DiningTable table)
        {
            if (table == _selectedTable)
                SaleRequested?.Invoke(table, false);
            else
                SelectTable(table);
        }

        private void SelectTable(DiningTable table)
        {
            if (_selectedTable == table)
                return;

            var previous = _selectedTable;
            _selectedTable = table;

            foreach (RoundedPanel card in flpTables.Controls.OfType<RoundedPanel>())
            {
                if (card.Tag is not DiningTable item || (item != previous && item != table))
                    continue;

                StyleTableCard(card, item);
                var btnOpenTable = card.Controls.Find($"btnOpenTable_{item.Id}", true).OfType<Button>().FirstOrDefault();
                if (btnOpenTable is not null)
                    btnOpenTable.Text = item == _selectedTable ? "Thêm món" : "Chi tiết";
            }

            RenderDetails();
        }

        private void StyleTableCard(RoundedPanel card, DiningTable table)
        {
            bool selected = table == _selectedTable;
            card.Padding = new Padding(6);
            card.BorderWidth = selected ? 2 : 1;
            card.BorderColor = selected ? Orange : UIHelper.BorderColor;
        }

        private void MarkTableClean(DiningTable table)
        {
            if (!SalesDAL.Run(() =>
            {
                if (DbHelper.ExecuteNonQuery("UPDATE DiningTables SET State=0 WHERE Code=@id AND State=2", [new SqlParameter("@id",table.Id)]) != 1)
                    throw new InvalidOperationException("Trạng thái bàn đã thay đổi.");
            })) return;
            table.State = TableState.Empty;
            table.Note = "Sẵn sàng đón khách";
            _selectedTable = table;
            RenderTables();
        }

        private void RenderDetails()
        {
            tlpTableDetails.SuspendLayout();
            ClearControls(tlpTableDetails);
            tlpTableDetails.RowStyles.Clear();
            tlpTableDetails.RowCount = 0;

            if (_selectedTable is not { } table)
            {
                AddDetailControl(CreateLabel("Chọn một bàn để xem chi tiết.", Cream, Muted), 42);
                tlpTableDetails.ResumeLayout();
                return;
            }

            var heading = CreateDetailRow($"Chi tiết bàn {table.Id}", StateText(table.State), UIHelper.HeaderBg, true);
            heading.ColumnStyles[0].Width = 55;
            heading.ColumnStyles[1].Width = 45;
            heading.GetControlFromPosition(1, 0)!.BackColor = StateColor(table.State);
            AddDetailControl(heading, 46);
            AddDetailControl(CreateLabel($"{AreaName(table.Area)}  ·  {table.Seats} ghế", color: Muted), 28);

            if (table.Order is { } order)
            {
                AddDetailControl(CreateDetailRow("Mã phiếu order", $"#{order.Code}", Cream, true), 32);
                AddDetailControl(CreateDetailRow("Số lượng khách", $"{order.Guests:00} người", Cream), 30);
                AddDetailControl(CreateDetailRow("Giờ vào", order.OpenedAt, Cream), 30);
                AddDetailControl(CreateDetailRow("Nhân viên phụ trách", "Nguyễn Văn Hùng", Cream), 30);
                AddDetailControl(CreateLabel($"DANH SÁCH MÓN ({order.Lines.Sum(line => line.Quantity)} PHẦN)", bold: true), 40);

                foreach (var line in order.Lines)
                    AddDetailControl(CreateDetailRow($"{line.Quantity}x  {line.Name}", Invoice.Money(line.Amount), Cream, true), 36);

                AddDetailControl(CreateDetailRow("Tiền hàng", Invoice.Money(order.Subtotal), Color.White), 32);
                AddDetailControl(CreateDetailRow("Thuế & phí dịch vụ", "0 đ", Color.White), 30);
                if (order.Discount > 0)
                    AddDetailControl(CreateDetailRow(order.Voucher, "−" + Invoice.Money(order.Discount), Cream), 30);
                var totals = CreateDetailRow("Tổng thanh toán", Invoice.Money(order.Total), Color.White, true);
                totals.GetControlFromPosition(1, 0)!.ForeColor = Color.FromArgb(146, 72, 0);
                AddDetailControl(totals, 37);
                int gap = LogicalToDeviceUnits(8);
                int buttonHeight = LogicalToDeviceUnits(40);
                var actions = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                    Margin = new Padding(0, gap, 0, gap)
                };
                actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var move = CreateButton("btnMergeTables", "Đổi / Gộp bàn", () => MoveTable(table), Peach, Ink);
                var add = CreateButton("btnAddOrderItems", "Thêm món (POS)", () => SaleRequested?.Invoke(table, false), Peach, Ink);
                move.Margin = new Padding(0, 0, gap / 2, 0);
                add.Margin = new Padding(gap - gap / 2, 0, 0, 0);
                actions.Controls.Add(move, 0, 0);
                actions.Controls.Add(add, 1, 0);
                AddDetailControl(actions, buttonHeight + 2 * gap);
                if (Session.CanCollect)
                {
                    var pay = CreateButton("btnPayOrder", $"Thanh toán · {Invoice.Money(order.Total)}",
                        () => SaleRequested?.Invoke(table, true), Coffee, Color.White);
                    pay.Margin = Padding.Empty;
                    AddDetailControl(pay, LogicalToDeviceUnits(44));
                }
            }
            else
            {
                AddDetailControl(CreateLabel(table.Note, Cream, Muted), 60);
                if (table.State == TableState.Empty)
                    AddDetailControl(CreateButton("btnCreateOrder", "Tạo đơn mới (POS)", () => SaleRequested?.Invoke(table, false), Coffee, Color.White), 38);
                if (table.State == TableState.Cleaning)
                    AddDetailControl(CreateButton("btnMarkClean", "✓  Đã dọn xong", () => MarkTableClean(table), Orange, Ink), 38);
            }

            tlpTableDetails.ResumeLayout();
        }

        private void AddDetailControl(Control control, int height)
        {
            int row = tlpTableDetails.RowCount++;
            tlpTableDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            tlpTableDetails.Controls.Add(control, 0, row);
        }

        private static TableLayoutPanel CreateDetailRow(string caption, string value, Color background, bool bold = false)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 2), ColumnCount = 2, RowCount = 1 };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            row.Controls.Add(CreateLabel(caption, background, Ink, bold), 0, 0);
            var label = CreateLabel(value, background, Ink, bold);
            label.TextAlign = ContentAlignment.MiddleRight;
            row.Controls.Add(label, 1, 0);
            return row;
        }

        private static void AddSpanningControl(TableLayoutPanel layout, Control control, int row)
        {
            layout.Controls.Add(control, 0, row);
            layout.SetColumnSpan(control, 2);
        }

        private static Label CreateLabel(string text, Color? background = null, Color? color = null, bool bold = false)
        {
            var label = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 1, 0, 1),
                Padding = new Padding(4, 0, 4, 0),
                ForeColor = color ?? Ink,
                BackColor = background ?? Color.Transparent
            };
            if (bold)
            {
                var font = new Font(SystemFonts.MessageBoxFont ?? Control.DefaultFont, FontStyle.Bold);
                label.Font = font;
                label.Disposed += (_, _) => font.Dispose();
            }
            return label;
        }

        private static Button CreateButton(string name, string text, Action click, Color background, Color color)
        {
            var button = new RoundedButton
            {
                Name = name,
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                NormalBackColor = background,
                HoverBackColor = background == Coffee ? UIHelper.PrimaryHover : UIHelper.HeaderBg,
                DownBackColor = background == Coffee ? UIHelper.PrimaryDown : UIHelper.RowSelected,
                ForeColor = color,
                Margin = new Padding(1, 2, 1, 1),
                UseMnemonic = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => click();
            return button;
        }

        private static void ClearControls(Control container)
        {
            while (container.Controls.Count > 0)
                container.Controls[0].Dispose();
        }

        internal Func<DiningTable, bool>? HasDraft { get; set; }

        private void MoveTable(DiningTable source)
        {
            var targets = _tables.Where(t => t != source && t.State is TableState.Empty or TableState.Serving).ToList();
            if (targets.Count == 0) { MessageBox.Show(this, "Không có bàn đích khả dụng."); return; }
            using var dialog = new Form
            {
                Text = $"Đổi / Gộp bàn {source.Id}", ClientSize = new Size(370, 126),
                StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false, MaximizeBox = false, Font = UIHelper.FontRegular
            };
            var list = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            list.SetBounds(16, 16, 338, 32);
            foreach (var t in targets)
                list.Items.Add($"Bàn {t.Id} · {(t.Order == null ? "Chuyển sang bàn trống" : "Gộp đơn " + t.Order.Code)}");
            list.SelectedIndex = 0;
            var ok = new RoundedButton { Text = "Tiếp tục", DialogResult = DialogResult.OK };
            SalesStyle.ActionButton(ok, true);
            ok.SetBounds(220, 68, 134, 38);
            dialog.Controls.AddRange([list, ok]);
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var target = targets[list.SelectedIndex];
            if (HasDraft?.Invoke(source) == true || HasDraft?.Invoke(target) == true)
            {
                MessageBox.Show(this, "Hãy lưu hoặc bỏ thay đổi ở cả hai bàn trước khi chuyển.");
                return;
            }
            string prompt = target.Order == null ? $"Chuyển đơn từ {source.Id} sang {target.Id}?" :
                $"Gộp {source.Id} vào {target.Id}? Đơn nguồn sẽ đóng và cần áp dụng lại voucher.";
            if (MessageBox.Show(this, prompt, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (SalesDAL.Run(() => SalesDAL.MoveTable(source, target))) _selectedTable = target;
            RefreshRequested?.Invoke();
        }

        private static string AreaName(Area area) => area switch
        {
            Area.Indoor => "Tầng 1 (Trong nhà)",
            Area.Garden => "Tầng 1 (Sân vườn)",
            _ => "Tầng 2 (Máy lạnh)"
        };

        private static string StateText(TableState state) => state switch
        {
            TableState.Empty => "● Trống",
            TableState.Serving => "● Phục vụ",
            TableState.Cleaning => "● Chờ dọn",
            _ => "● Tạm khóa"
        };

        private static Color StateColor(TableState state) => state switch
        {
            TableState.Empty => UIHelper.BadgeGreenBg,
            TableState.Serving => UIHelper.BadgeOrangeBg,
            TableState.Cleaning => Peach,
            _ => UIHelper.BadgeGrayBg
        };

    }
}
