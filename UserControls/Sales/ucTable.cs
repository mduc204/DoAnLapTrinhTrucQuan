using System.Data;
using DoAnLapTrinhTrucQuan.Models;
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
        private List<TableArea> areas = new();
        private TableInfo? selectedTable;
        private const string AllZones = "Tất cả";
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
            pnlFilterRow.Height = LogicalToDeviceUnits(48);
            pnlFilterRow.Padding = pnlSearch.Padding = Padding.Empty;
            SalesStyle.FilterGrid(tlpFilterControls, 2);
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
            pnlToolbar.Width = 548;
            pnlToolbar.Padding = new Padding(0, 6, 0, 0);
            pnlTitleRow.Controls.Add(pnlToolbar);
            pnlTitleRow.Height = 68;
            foreach (Button action in pnlToolbar.Controls.OfType<Button>())
            {
                action.AutoSize = false;
                action.Size = new Size(132, 36);
                action.Margin = action == btnXuatExcel ? new Padding(2, 0, 0, 0) : new Padding(2, 0, 4, 0);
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
            areas = SalesDAL.Areas();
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

        private static Form CreateDialog(string title, int height, out RoundedButton save)
        {
            var dialog = new Form
            {
                Text = title, ClientSize = new Size(440, height), Font = UIHelper.FontRegular,
                FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent,
                BackColor = UIHelper.BgMain, MinimizeBox = false, MaximizeBox = false
            };
            save = new RoundedButton { Text = title };
            var cancel = new RoundedButton { Text = "Hủy", DialogResult = DialogResult.Cancel };
            SalesStyle.ActionButton(save, true);
            SalesStyle.ActionButton(cancel);
            save.SetBounds(248, height - 62, 168, 40);
            cancel.SetBounds(126, height - 62, 110, 40);
            dialog.Controls.AddRange([cancel, save]);
            dialog.CancelButton = cancel;
            dialog.AcceptButton = save;
            return dialog;
        }

        private static Label Caption(string text, int x, int y) => new()
        {
            Text = text, AutoSize = true, Location = new Point(x, y), ForeColor = UIHelper.TextMain
        };

        private void AddArea()
        {
            using var dialog = CreateDialog("Thêm khu vực", 200, out var save);
            var input = new TextBox { MaxLength = 50, PlaceholderText = "Ví dụ: Tầng 3, Phòng VIP" };
            input.SetBounds(24, 52, 392, 34);
            dialog.Controls.AddRange([Caption("Tên khu vực", 24, 20), input]);
            dialog.Shown += (_, _) => input.Focus();
            string name = "";
            save.Click += (_, _) =>
            {
                if (!SalesDAL.Run(() =>
                {
                    name = TableArea.NormalizeName(input.Text);
                    if (name.Length is 0 or > 50 || name.Equals(AllZones, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Vui lòng nhập tên khu vực hợp lệ.");
                    if (areas.Any(a => TableArea.NormalizeName(a.Name).Equals(name, StringComparison.OrdinalIgnoreCase)))
                        throw new InvalidOperationException("Khu vực đã tồn tại.");
                    SalesDAL.AddArea(name);
                })) return;
                dialog.DialogResult = DialogResult.OK;
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            RefreshArea(name);
        }

        internal void RefreshData() => RefreshArea(activeFilter);

        private void RefreshArea(string name, string? code = null)
        {
            if (!SalesDAL.Run(LoadStoredTables)) return;
            activeFilter = name;
            ClearDetail();
            txtSearch.Text = string.Empty;
            BuildFilterComboBox();
            LoadTableList();
            if (allTables.FirstOrDefault(t => t.Ma == code) is { } table)
            {
                LoadDetail(table);
                SelectRowForTable(table);
            }
        }

        private void BuildFilterComboBox()
        {
            var filters = areas.Select(a => (Label: a.Name, Count: allTables.Count(t => t.KhuVuc == a.Name)))
                .Prepend((Label: AllZones, Count: allTables.Count)).ToArray();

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
                filtered = filtered.Where(t => t.KhuVuc == activeFilter);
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
            int CountOf(string prefix) => allTables.Count(t => t.KhuVuc == prefix);
            int SeatsOf(string prefix) => allTables.Where(t => t.KhuVuc == prefix).Sum(t => t.SucChuaMax);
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
                activeFilter = cboFilterZone.SelectedIndex == 0 ? AllZones : areas[cboFilterZone.SelectedIndex - 1].Name;
                ClearDetail();
                LoadTableList();
            };
            dgvBan.SelectionChanged += DgvBan_SelectionChanged;
            dgvBan.CellPainting += DgvBan_CellPainting;

            btnThemBan.Click += BtnThemBan_Click;
            btnThemKhuVuc.Click += (_, _) => AddArea();
            btnLuuToaDo.Click += BtnLuuViTriBan_Click;
            btnXuatExcel.Click += BtnXuatExcel_Click;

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

        private void BtnLuuViTriBan_Click(object? sender, EventArgs e)
        {
            if (allTables.Count == 0)
            {
                MessageBox.Show(this, "Chưa có bàn nào để lưu vị trí.", "Lưu vị trí bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedTable != null)
            {
                string areaName = txtDetailKhuVuc.Text.Trim();
                if (!int.TryParse(txtDetailSucChua.Text, out int seats) || seats < 1)
                {
                    MessageBox.Show(this, "Sức chứa của bàn đang chọn không hợp lệ.", "Lưu vị trí bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Write("UPDATE DiningTable SET AreaId=(SELECT AreaId FROM Area WHERE Name=@area AND IsActive=1),Capacity=@capacity WHERE Code=@id AND IsActive=1",
                    new("@area", areaName), new("@capacity", seats), new("@id", selectedTable.Ma)))
                    return;

                selectedTable.KhuVuc = areaName;
                selectedTable.SucChua = seats;
                selectedTable.SucChuaMax = seats;
            }

            if (!SalesDAL.Run(LoadStoredTables)) return;
            BuildFilterComboBox();
            LoadTableList();
            if (selectedTable != null)
            {
                var reloaded = allTables.FirstOrDefault(t => t.Ma == selectedTable.Ma);
                if (reloaded != null)
                {
                    LoadDetail(reloaded);
                    SelectRowForTable(reloaded);
                }
            }

            MessageBox.Show(this, $"Đã lưu và đồng bộ vị trí {allTables.Count} bàn trong {areas.Count} khu vực vào SQL Server.",
                "Lưu vị trí bàn thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (allTables.Count == 0)
            {
                MessageBox.Show(this, "Không có dữ liệu bàn nào để xuất.", "Xuất Excel/CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách khu vực & bàn",
                Filter = "Tệp Excel (*.xlsx)|*.xlsx|Tệp CSV (*.csv)|*.csv",
                FileName = $"DanhSachBan_MocCafe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            bool ok;
            string err = string.Empty;
            if (sfd.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using var sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8);
                    sw.WriteLine("MaBan,TenHienThi,KhuVuc,LoaiBan,SucChua,TrangThai");
                    foreach (var t in allTables)
                        sw.WriteLine($"\"{t.Ma}\",\"{t.TenHienThi}\",\"{t.KhuVuc}\",\"{t.LoaiBan}\",{t.SucChua},\"{t.TrangThai}\"");
                    ok = true;
                }
                catch (Exception ex)
                {
                    ok = false;
                    err = ex.Message;
                }
            }
            else
            {
                var rows = allTables.Select(t => (t.Ma, t.TenHienThi, t.KhuVuc, t.LoaiBan, t.SucChua, t.SucChuaMax, t.TrangThai));
                ok = ExcelHelper.ExportTablesToExcel(sfd.FileName, rows, out err);
            }

            if (ok)
            {
                var res = MessageBox.Show(
                    $"Đã xuất {allTables.Count} bàn thành công!\nĐường dẫn: {sfd.FileName}\n\nBạn có muốn mở tệp ngay không?",
                    "Xuất Excel thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (res == DialogResult.Yes)
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                    catch { }
                }
            }
            else
            {
                MessageBox.Show(this, $"Lỗi khi xuất tệp: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (!SalesDAL.Run(() => areas = SalesDAL.Areas())) return;
            BuildFilterComboBox();
            if (areas.Count == 0)
            {
                MessageBox.Show(this, "Hãy thêm khu vực trước khi thêm bàn.");
                return;
            }

            using var dialog = CreateDialog("Thêm bàn", 286, out var save);
            var location = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, DataSource = areas,
                DisplayMember = nameof(TableArea.Name)
            };
            location.SetBounds(24, 50, 392, 34);
            var code = new TextBox { ReadOnly = true, BackColor = UIHelper.HeaderBg, TabStop = false };
            code.SetBounds(24, 144, 180, 34);
            var seats = new NumericUpDown { Minimum = 1, Maximum = int.MaxValue, Value = 4 };
            seats.SetBounds(228, 144, 188, 34);
            dialog.Controls.AddRange([Caption("Vị trí / Khu vực", 24, 18), location,
                Caption("Mã bàn tự sinh", 24, 110), code, Caption("Sức chứa (chỗ)", 228, 110), seats]);

            void Preview()
            {
                code.Clear();
                save.Enabled = location.SelectedItem is TableArea area &&
                    SalesDAL.Run(() => code.Text = SalesDAL.TableCode(area));
            }
            dialog.Shown += (_, _) =>
            {
                location.SelectedIndex = Math.Max(0, areas.FindIndex(a => a.Name == activeFilter));
                location.SelectedIndexChanged += (_, _) => Preview();
                Preview();
                location.Focus();
            };
            string savedCode = "";
            string savedArea = "";
            save.Click += (_, _) =>
            {
                if (location.SelectedItem is not TableArea area) return;
                if (!SalesDAL.Run(() => savedCode = SalesDAL.TableCode(area, (int)seats.Value))) return;
                savedArea = area.Name;
                dialog.DialogResult = DialogResult.OK;
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                RefreshArea(savedArea, savedCode);
        }
    }
}
