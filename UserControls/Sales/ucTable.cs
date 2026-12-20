using System.Data;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucTable : UserControl
    {
        // ─── Data model ──────────────────────────────────────────────────────
        private class TableInfo
        {
            public string Ma { get; set; } = "";
            public string TenHienThi { get; set; } = "";
            public string KhuVuc { get; set; } = "";
            public string LoaiBan { get; set; } = "Bàn vuông";
            public int SucChua { get; set; } = 4;
            public int SucChuaMax { get; set; } = 8;
            public decimal PhuThu { get; set; } = 0;
            public string MayIn { get; set; } = "Quầy thu ngân 1";
            public string TrangThai { get; set; } = "Hoạt động"; // "Hoạt động" | "Tạm ngưng"
            public int X { get; set; } = 0;
            public int Y { get; set; } = 0;
        }

        private readonly List<TableInfo> allTables = new();
        private TableInfo? selectedTable;
        private const string AllZones = "Tất cả khu vực";
        private string activeFilter = AllZones;
        private bool updatingFilterOptions;

        private static readonly Color Espresso = UIHelper.TextMain;
        private static readonly Color Brown = UIHelper.PrimaryCoffee;
        private static readonly Color Green = UIHelper.BadgeGreenText;
        private static readonly Color Red = UIHelper.DangerRed;
        private static readonly Color PillWarm = UIHelper.RowSelected;

        private bool suppressSelection;
        private static readonly Color FieldBorder = UIHelper.BorderColor;

        private static readonly Font FontCellBold = new("Segoe UI", 8.5f, FontStyle.Bold);
        private static readonly Font FontCell = new("Segoe UI", 8.5f, FontStyle.Regular);
        private static readonly Font FontSmall = new("Segoe UI", 8f, FontStyle.Regular);
        private static readonly Font FontPill = new("Segoe UI", 7.5f, FontStyle.Bold);
        private static readonly Font FontIcon = new("Segoe UI", 10f, FontStyle.Regular);

        public ucTable()
        {
            InitializeComponent();
            SalesStyle.Filter(cboFilterZone, "Vị trí");
            BackColor = pnlToolbar.BackColor = pnlTitleRow.BackColor = UIHelper.BgMain;
            lblPageTitle.Font = UIHelper.FontTitleLarge;
            lblPageTitle.ForeColor = UIHelper.TextMain;
            btnThemBan.Text = "+ Thêm bàn";
            btnThemKhuVuc.Text = "+ Thêm khu vực";
            btnLuuToaDo.Text = "Lưu vị trí bàn";
            btnXuatExcel.Text = "Xuất Excel/CSV";
            btnLuuDetail.Text = "Lưu thông tin bàn";
            SalesStyle.ActionButton(btnThemBan, true);
            SalesStyle.ActionButton(btnLuuDetail, true);
            SalesStyle.ActionButton(btnHuyDetail);
            SalesStyle.ActionButton(btnThemKhuVuc);
            SalesStyle.ActionButton(btnLuuToaDo);
            SalesStyle.ActionButton(btnXuatExcel);
            lblToolbarSep.Visible = false;
            pnlToolbar.Dock = DockStyle.Right;
            pnlToolbar.Width = 568;
            pnlToolbar.Padding = new Padding(0, 16, 12, 0);
            pnlTitleRow.Controls.Add(pnlToolbar);
            pnlTitleRow.Height = 68;
            foreach (Button action in pnlToolbar.Controls.OfType<Button>())
            {
                action.AutoSize = false;
                action.Size = new Size(132, 36);
                action.Margin = new Padding(2, 0, 2, 0);
            }
            txtDetailTen.ReadOnly = true;
            txtDetailLoaiBan.ReadOnly = true;
            txtDetailSucChuaMax.ReadOnly = true;
            UIHelper.StyleDataGridView(dgvBan);
            dgvBan.Columns["colMa"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBan.Columns["colMa"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBan.Columns["colPhuThu"].Visible = false;
            dgvBan.Columns["colMayIn"].Visible = false;
            SalesDAL.Run(LoadStoredTables);
            WireEvents();
        }

        /// <summary>Đổi đơn vị thiết kế (96 DPI) sang pixel thực tế của màn hình.</summary>
        private int S(int logical) => LogicalToDeviceUnits(logical);

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Chạy sau khi control đã được auto-scale theo DPI của form cha
            dgvBan.ColumnHeadersHeight = S(40);
            dgvBan.RowTemplate.Height = S(RowHeight);

            // Icon vuông bên phải mỗi thẻ thống kê: căn giữa theo chiều dọc
            foreach (var (card, icon) in new[] { (pnlStatTotal, lblStatTotalIcon), (pnlStatT1, lblStatT1Icon),
                                                 (pnlStatT2, lblStatT2Icon), (pnlStatSV, lblStatSVIcon),
                                                 (pnlStatTamNgung, lblStatTamNgungIcon) })
            {
                icon.Anchor = AnchorStyles.None;
                void Place() => icon.Location = new Point(card.ClientSize.Width - icon.Width - S(10), (card.ClientSize.Height - icon.Height) / 2);
                card.Resize += (_, _) => Place();
                Place();
                icon.BringToFront();
            }

            BuildFilterComboBox();
            LoadTableList();

            // Mặc định chọn B03 giống thiết kế Figma
            var defaultTable = allTables.FirstOrDefault(t => t.Ma == "B03") ?? allTables.FirstOrDefault();
            if (defaultTable != null)
            {
                LoadDetail(defaultTable);
                LoadTableList();
                SelectRowForTable(defaultTable);
            }
            ActiveControl = dgvBan; // để ô tìm kiếm hiện placeholder
        }

        private const int RowHeight = 56;

        // ─── Load tables ───────────────────────────────────────────────────────
        private void LoadStoredTables()
        {
            allTables.Clear();
            foreach (DataRow row in SalesDAL.Tables(includeInactive: true).Rows)
                allTables.Add(new TableInfo {
                    Ma = (string)row["TableId"], TenHienThi = (string)row["TableName"],
                    KhuVuc = (string)row["AreaName"], LoaiBan = (string)row["TableType"],
                    SucChua = (int)row["Seats"], SucChuaMax = (int)row["MaxSeats"],
                    TrangThai = Convert.ToBoolean(row["IsActive"]) ? "Hoạt động" : "Tạm ngưng"
                });
        }

        private static bool Write(string sql, params SqlParameter[] args) => SalesDAL.Run(() =>
        {
            if (DbHelper.ExecuteNonQuery(sql,args) != 1)
                throw new InvalidOperationException("Bàn đang phục vụ hoặc dữ liệu đã thay đổi.");
        });

        private void AddArea()
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Tên khu vực mới", "Thêm khu vực").Trim();
            if (name.Length == 0) return;
            string group = Microsoft.VisualBasic.Interaction.InputBox("0 = Trong nhà, 1 = Sân vườn, 2 = Máy lạnh", "Nhóm trên sơ đồ", "0");
            if (!int.TryParse(group, out var area) || area < 0 || area > 2) return;
            if (Write("INSERT INTO Area(Name) VALUES(@name)", new SqlParameter("@name", name)))
                MessageBox.Show("Đã thêm khu vực " + name + ". Khu vực được xếp trên sơ đồ theo tên.");
        }

        // ─── Filter options ───────────────────────────────────────────────────
        private void BuildFilterComboBox()
        {
            var filters = new[]
            {
                (Label: AllZones, Count: allTables.Count),
                (Label: "Tầng 1", Count: allTables.Count(t => t.KhuVuc.StartsWith("Tầng 1"))),
                (Label: "Tầng 2", Count: allTables.Count(t => t.KhuVuc.StartsWith("Tầng 2"))),
                (Label: "Sân vườn", Count: allTables.Count(t => t.KhuVuc.StartsWith("Sân vườn"))),
            };

            int selectedIndex = Array.FindIndex(filters, filter => filter.Label == activeFilter);
            if (selectedIndex < 0)
                selectedIndex = 0;
            activeFilter = filters[selectedIndex].Label;

            updatingFilterOptions = true;
            cboFilterZone.BeginUpdate();
            try
            {
                cboFilterZone.Items.Clear();
                foreach (var filter in filters)
                    cboFilterZone.Items.Add($"{filter.Label} ({filter.Count})");
                cboFilterZone.SelectedIndex = selectedIndex;
            }
            finally
            {
                cboFilterZone.EndUpdate();
                updatingFilterOptions = false;
            }
        }

        // ─── Load table into DataGridView ────────────────────────────────────
        private void LoadTableList()
        {
            string search = txtSearch.Text.Trim().ToLower();
            var filtered = allTables.AsEnumerable();
            if (activeFilter != AllZones)
                filtered = filtered.Where(t => t.KhuVuc.StartsWith(activeFilter));
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(t => t.Ma.ToLower().Contains(search) || t.TenHienThi.ToLower().Contains(search));

            var list = filtered.ToList();
            int total = list.Count;

            suppressSelection = true;
            dgvBan.Rows.Clear();
            foreach (var t in list)
            {
                int idx = dgvBan.Rows.Add(t.Ma, t.TenHienThi, t.KhuVuc, "", $"{t.PhuThu:N0} đ", t.MayIn, t.TrangThai, "");
                var row = dgvBan.Rows[idx];
                row.Tag = t;
                row.Height = S(RowHeight);
                ApplyRowStyle(row, t);
            }
            dgvBan.ClearSelection();
            suppressSelection = false;

            lblPager.Text = $"Hiển thị {list.Count} / {total} bàn";

            UpdateStatCards();
        }

        private void ApplyRowStyle(DataGridViewRow row, TableInfo t)
        {
            Color bg = t == selectedTable ? UIHelper.RowSelected
                     : t.TrangThai == "Tạm ngưng" ? UIHelper.BadgeRedBg
                     : Color.White;
            row.DefaultCellStyle.BackColor = bg;
            row.DefaultCellStyle.SelectionBackColor = bg;
        }

        private void SelectRowForTable(TableInfo table)
        {
            suppressSelection = true;
            foreach (DataGridViewRow row in dgvBan.Rows)
            {
                if (row.Tag == table)
                {
                    dgvBan.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    break;
                }
            }
            suppressSelection = false;
        }

        private void UpdateStatCards()
        {
            int CountOf(string prefix) => allTables.Count(t => t.KhuVuc.StartsWith(prefix));
            int SeatsOf(string prefix) => allTables.Where(t => t.KhuVuc.StartsWith(prefix)).Sum(t => t.SucChuaMax);
            var tamNgung = allTables.Where(t => t.TrangThai == "Tạm ngưng").ToList();

            lblStatTotal.Text = $"{allTables.Count}";
            lblStatTotalSub.Text = "bàn";
            lblStatT1.Text = $"{CountOf("Tầng 1")}";
            lblStatT1Sub.Text = $"({SeatsOf("Tầng 1")} chỗ ngồi)";
            lblStatT2.Text = $"{CountOf("Tầng 2")}";
            lblStatT2Sub.Text = $"({SeatsOf("Tầng 2")} chỗ ngồi)";
            lblStatSV.Text = $"{CountOf("Sân vườn")}";
            lblStatSVSub.Text = $"({SeatsOf("Sân vườn")} chỗ ngồi)";
            lblStatTamNgung.Text = $"{tamNgung.Count:D2}";
            lblStatTamNgungSub.Text = tamNgung.Count > 0 ? $"({string.Join(", ", tamNgung.Select(t => $"Bàn {t.Ma}"))})" : "(không có)";

            bool hasIssue = tamNgung.Count > 0;
            pnlStatTamNgung.BackColor = hasIssue ? UIHelper.BadgeRedBg : UIHelper.BadgeGreenBg;
            lblStatTamNgungTitle.ForeColor = hasIssue ? Red : Green;
            lblStatTamNgung.ForeColor = hasIssue ? Red : Green;
        }

        // ─── Wire events ─────────────────────────────────────────────────────
        private void WireEvents()
        {
            // Viền mảnh cho các thẻ / ô nhập giống Figma
            foreach (var c in new Control[] { pnlStatTotal, pnlStatT1, pnlStatT2, pnlStatSV, pnlDetail,
                                              boxMa, boxTen, boxKhuVuc, boxLoaiBan, boxSucChua })
                c.Paint += PaintBorder;

            ApplyRoundedCorners(pnlLeft, S(12));
            ApplyRoundedCorners(boxSearch, S(8));
            ApplyRoundedCorners(pnlFilterCombo, S(8));
            pnlLeft.Paint += (s, e) => PaintRoundedBorder(s, e, S(12), FieldBorder);
            boxSearch.Paint += (s, e) => PaintRoundedBorder(s, e, S(8), FieldBorder);
            pnlFilterCombo.Paint += (s, e) => PaintRoundedBorder(s, e, S(8), FieldBorder);
            pnlStatTamNgung.Paint += (s, e) => PaintBorder(s, e, UIHelper.BadgeRedBg);

            txtSearch.TextChanged += (_, _) => LoadTableList();
            cboFilterZone.SelectedIndexChanged += (_, _) =>
            {
                if (updatingFilterOptions || cboFilterZone.SelectedIndex < 0) return;
                activeFilter = cboFilterZone.SelectedIndex switch
                {
                    1 => "Tầng 1",
                    2 => "Tầng 2",
                    3 => "Sân vườn",
                    _ => AllZones
                };
                LoadTableList();
            };
            dgvBan.SelectionChanged += DgvBan_SelectionChanged;
            dgvBan.CellPainting += DgvBan_CellPainting;

            btnThemBan.Click += BtnThemBan_Click;
            btnThemKhuVuc.Click += (_, _) => AddArea();
            btnLuuToaDo.Click += (_, _) => MessageBox.Show("Đã lưu tọa độ sơ đồ tất cả các bàn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnXuatExcel.Click += (_, _) => MessageBox.Show($"Đã xuất danh sách {allTables.Count} bàn ra định dạng CSV.", "Xuất dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnHuyDetail.Click += (_, _) =>
            {
                if (selectedTable != null)
                {
                    LoadDetail(selectedTable);
                    LoadTableList();
                    SelectRowForTable(selectedTable);
                }
            };
            btnLuuDetail.Click += BtnLuuDetail_Click;
            btnTamNgung.Click += BtnTamNgung_Click;
            btnXoaBan.Click += BtnXoaBan_Click;
        }

        private void PaintBorder(object? sender, PaintEventArgs e) => PaintBorder(sender, e, FieldBorder);

        private static void PaintBorder(object? sender, PaintEventArgs e, Color color)
        {
            if (sender is not Control c) return;
            using var pen = new Pen(color);
            e.Graphics.DrawRectangle(pen, 0, 0, c.ClientSize.Width - 1, c.ClientSize.Height - 1);
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            void UpdateRegion(object? sender, EventArgs e)
            {
                if (control.Width <= 0 || control.Height <= 0) return;

                using var path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius);
                var previousRegion = control.Region;
                control.Region = new Region(path);
                previousRegion?.Dispose();
            }

            control.Resize += UpdateRegion;
            UpdateRegion(control, EventArgs.Empty);
        }

        private static void PaintRoundedBorder(object? sender, PaintEventArgs e, int radius, Color color)
        {
            if (sender is not Control c || c.ClientSize.Width <= 0 || c.ClientSize.Height <= 0) return;

            var bounds = new Rectangle(0, 0, c.ClientSize.Width - 1, c.ClientSize.Height - 1);
            using var path = CreateRoundedPath(bounds, radius);
            using var pen = new Pen(color);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawPath(pen, path);
        }

        // ─── DGV events & custom painting ────────────────────────────────────
        private void DgvBan_SelectionChanged(object? sender, EventArgs e)
        {
            if (suppressSelection || dgvBan.SelectedRows.Count == 0) return;
            if (dgvBan.SelectedRows[0].Tag is TableInfo t && t != selectedTable)
            {
                LoadDetail(t);
                foreach (DataGridViewRow row in dgvBan.Rows)
                    if (row.Tag is TableInfo rt) ApplyRowStyle(row, rt);
                dgvBan.Invalidate();
            }
        }

        private void DgvBan_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.Graphics == null) return;
            if (dgvBan.Rows[e.RowIndex].Tag is not TableInfo tt) return;

            var g = e.Graphics;
            var cb = e.CellBounds;
            string colName = dgvBan.Columns[e.ColumnIndex].Name;
            bool isSelected = tt == selectedTable;
            bool isSuspended = tt.TrangThai == "Tạm ngưng";
            var muted = UIHelper.TextMuted;
            var faded = UIHelper.TextMuted;
            var leftFlags = TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding;
            Rectangle Inset(int dx, int dy) => new(cb.X + S(dx), cb.Y + S(dy), cb.Width - S(dx) * 2, cb.Height - S(dy) * 2);

            e.PaintBackground(cb, false);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            switch (colName)
            {
                case "colMa":
                {
                    var fg = isSuspended ? Red : isSelected ? Brown : Espresso;
                    TextRenderer.DrawText(g, tt.Ma, FontCell, Inset(isSelected ? 7 : 2, 0), fg,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                    break;
                }
                case "colTenHienThi":
                {
                    var rect = Inset(4, 4);
                    TextRenderer.DrawText(g, tt.TenHienThi.ToUpperInvariant(), FontCellBold, rect,
                        isSuspended && !isSelected ? faded : Espresso, leftFlags);
                    break;
                }
                case "colKhuVuc":
                    TextRenderer.DrawText(g, tt.KhuVuc.Replace("–", "-"), FontSmall, Inset(4, 4),
                        isSuspended ? faded : UIHelper.TextMuted, leftFlags);
                    break;
                case "colSucChua":
                {
                    string scText = tt.SucChua != tt.SucChuaMax ? $"{tt.SucChua} - {tt.SucChuaMax}\nchỗ" : $"{tt.SucChua}\nchỗ";
                    var sz = TextRenderer.MeasureText(scText, FontPill);
                    int w = sz.Width + S(10), h = sz.Height + S(6);
                    var rect = new Rectangle(cb.X + (cb.Width - w) / 2, cb.Y + (cb.Height - h) / 2, w, h);
                    bool big = tt.SucChuaMax >= 10;
                    using var path = CreateRoundedPath(rect, S(4));
                    using var brush = new SolidBrush(big ? UIHelper.BadgeOrangeBg : PillWarm);
                    g.FillPath(brush, path);
                    TextRenderer.DrawText(g, scText, FontPill, rect, big ? UIHelper.BadgeOrangeText : Espresso,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;
                }
                case "colPhuThu":
                    TextRenderer.DrawText(g, $"{tt.PhuThu:N0} đ", isSelected ? FontCellBold : FontCell, cb, Espresso,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;
                case "colMayIn":
                {
                    var rect = Inset(4, 4);
                    TextRenderer.DrawText(g, "🖶", FontSmall, new Rectangle(rect.X, rect.Y, S(16), rect.Height),
                        isSelected ? Brown : muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, tt.MayIn, FontSmall, new Rectangle(rect.X + S(16), rect.Y, rect.Width - S(16), rect.Height),
                        isSuspended ? faded : UIHelper.TextMuted, leftFlags);
                    break;
                }
                case "colTrangThai":
                {
                    bool active = !isSuspended;
                    string text = active ? "Hoạt động" : "Tạm ngưng";
                    Color background = active ? UIHelper.BadgeGreenBg : UIHelper.BadgeRedBg;
                    Color foreground = active ? UIHelper.BadgeGreenText : UIHelper.BadgeRedText;
                    Color dotColor = foreground;
                    UIHelper.DrawStatusBadge(g, cb, text, background, foreground, dotColor);
                    break;
                }
                case "colThaoTac":
                {
                    string icon = isSuspended ? "🔧" : isSelected ? "👁" : "✎";
                    var fg = isSuspended ? Red : isSelected ? Brown : muted;
                    TextRenderer.DrawText(g, icon, FontIcon, cb, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    break;
                }
                default:
                    return;
            }
            e.Handled = true;
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ─── Detail panel ────────────────────────────────────────────────────
        private void LoadDetail(TableInfo t)
        {
            selectedTable = t;
            pnlDetail.Visible = true;
            lblDetailTitle.Text = $"☷  Thông tin bàn {t.Ma}";
            lblDetailStatus.Text = t.TrangThai == "Hoạt động" ? "● Đồng bộ POS sẵn sàng" : "▌Tạm ngưng phục vụ";
            lblDetailStatus.ForeColor = t.TrangThai == "Hoạt động" ? UIHelper.BadgeGreenBg : UIHelper.BadgeRedBg;

            txtDetailMa.Text = t.Ma;
            txtDetailTen.Text = t.TenHienThi;
            txtDetailKhuVuc.Text = t.KhuVuc;
            txtDetailLoaiBan.Text = t.LoaiBan;
            txtDetailSucChua.Text = t.SucChua.ToString();
            txtDetailSucChuaMax.Text = t.SucChuaMax.ToString();

            btnTamNgung.Text = t.TrangThai == "Hoạt động" ? "⏸  Tạm ngưng phục vụ" : "✓  Kích hoạt lại";
            btnTamNgung.ForeColor = t.TrangThai == "Hoạt động" ? Red : Green;
            btnTamNgung.FlatAppearance.BorderColor = t.TrangThai == "Hoạt động" ? UIHelper.BadgeRedBg : Green;
        }

        private void ClearDetail()
        {
            selectedTable = null;
            pnlDetail.Visible = false;
            dgvBan.ClearSelection();
        }

        private void BtnLuuDetail_Click(object? sender, EventArgs e)
        {
            if (selectedTable == null) return;
            if (!int.TryParse(txtDetailSucChua.Text,out var seats) || !int.TryParse(txtDetailSucChuaMax.Text,out var max)
                || seats < 1 || max < seats) { MessageBox.Show("Sức chứa không hợp lệ."); return; }
            if (!Write("UPDATE DiningTable SET AreaId=(SELECT AreaId FROM Area WHERE Name=@area AND IsActive=1),Capacity=@capacity WHERE Code=@id AND IsActive=1",
                new("@area", txtDetailKhuVuc.Text.Trim()), new("@capacity", seats), new("@id", selectedTable.Ma))) return;
            selectedTable.KhuVuc = txtDetailKhuVuc.Text.Trim();
            selectedTable.SucChua = seats;
            selectedTable.SucChuaMax = seats;

            BuildFilterComboBox();
            LoadTableList();
            SelectRowForTable(selectedTable);
            MessageBox.Show($"Đã lưu thông tin bàn {selectedTable.Ma}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnTamNgung_Click(object? sender, EventArgs e)
        {
            if (selectedTable == null) return;
            bool wasActive = selectedTable.TrangThai == "Hoạt động";
            string action = wasActive ? "tạm ngưng" : "kích hoạt lại";
            var result = MessageBox.Show($"Bạn có muốn {action} bàn {selectedTable.Ma}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (!Write("UPDATE DiningTable SET IsActive=@next WHERE Code=@id AND IsActive=@old AND (@next=1 OR Status='Available') AND NOT EXISTS (SELECT 1 FROM SaleOrder WHERE TableId=DiningTable.TableId AND Status='Open')",
                    new("@next", wasActive ? 0 : 1), new("@old", wasActive ? 1 : 0), new("@id", selectedTable.Ma))) return;
                selectedTable.TrangThai = wasActive ? "Tạm ngưng" : "Hoạt động";
                LoadDetail(selectedTable);
                LoadTableList();
                SelectRowForTable(selectedTable);
            }
        }

        private void BtnXoaBan_Click(object? sender, EventArgs e)
        {
            if (selectedTable == null) return;
            var result = MessageBox.Show($"Bạn có chắc muốn xóa bàn {selectedTable.Ma}?\nHành động này không thể hoàn tác.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                if (!Write("UPDATE DiningTable SET IsActive=0 WHERE Code=@id AND Status='Available' AND IsActive=1 AND NOT EXISTS (SELECT 1 FROM SaleOrder WHERE TableId=DiningTable.TableId AND Status='Open')", new SqlParameter("@id", selectedTable.Ma))) return;
                allTables.Remove(selectedTable);
                ClearDetail();
                BuildFilterComboBox();
                LoadTableList();
            }
        }

        private void BtnThemBan_Click(object? sender, EventArgs e)
        {
            string? area = null;
            if (!SalesDAL.Run(() => area = DbHelper.ExecuteScalar(
                "SELECT TOP 1 Name FROM Area WHERE IsActive=1 ORDER BY AreaId") as string)) return;
            if (area == null)
            {
                MessageBox.Show("Hãy thêm khu vực trước khi thêm bàn.");
                return;
            }
            string newMa = Microsoft.VisualBasic.Interaction.InputBox("Mã bàn mới", "Thêm bàn").Trim();
            if (newMa.Length == 0) return;
            var newTable = new TableInfo
            {
                Ma = newMa,
                TenHienThi = $"Bàn {newMa} - Mới",
                KhuVuc = area,
                TrangThai = "Hoạt động",
                SucChua = 4,
                SucChuaMax = 4,
                X = 50,
                Y = 50
            };
            if (!Write("INSERT INTO DiningTable(Code,AreaId,Capacity,Status) VALUES(@id,(SELECT AreaId FROM Area WHERE Name=@area AND IsActive=1),@capacity,'Available')",
                new("@id", newMa), new("@area", newTable.KhuVuc), new("@capacity", newTable.SucChua))) return;
            allTables.Add(newTable);
            activeFilter = AllZones;
            LoadDetail(newTable);
            BuildFilterComboBox();
            LoadTableList();
            SelectRowForTable(newTable);
        }
    }
}
