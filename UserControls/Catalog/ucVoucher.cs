using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Catalog;

namespace DoAnLapTrinhTrucQuan.UserControls
{
    /// <summary>
    /// UserControl Quản lý Voucher & Khuyến mãi (ucVoucher)
    /// </summary>
    public partial class ucVoucher : UserControl
    {
        private readonly VoucherBLL _voucherBLL;
        private List<Voucher> _displayedVouchers = new List<Voucher>();
        private Voucher? _selectedVoucher = null;

        private string _currentTabKey = "TatCa";
        private bool _updatingStatusFilter;
        private bool _isCreatingNew = false;

        public ucVoucher()
        {
            InitializeComponent();
            if (!Session.CanManage) Load += (_, _) => UIHelper.ReadOnlyDetails(pnlDetailCard);
            if (!Session.CanManage)
                btnAddVoucher.Visible = btnSave.Visible = btnCancel.Visible = btnToggleStatus.Visible = btnExportExcel.Visible = btnHistory.Visible = false;
            SalesStyle.Filter(cboFilterStatus, "Trạng thái");
            pnlTopArea.BringToFront();
            pnlTopArea.Height = 68;
            pnlTopArea.Padding = new Padding(16, 0, 16, 0);
            lblTitle.Location = new Point(0, 10);
            btnAddVoucher.Text = "+ Tạo voucher";
            btnExportExcel.Text = "Xuất Excel";
            btnHistory.Text = "Lịch sử áp dụng";
            btnSave.Text = "Lưu thay đổi";
            rdoFixedAmount.Left = rdoPercentage.Right + 12;
            pnlTopActions.Width = 412;
            btnAddVoucher.SetBounds(0, 4, 136, 36);
            btnExportExcel.SetBounds(144, 4, 112, 36);
            btnHistory.SetBounds(264, 4, 148, 36);
            pnlFooterActions.Width = 264;
            btnCancel.SetBounds(0, 2, 108, 36);
            btnSave.SetBounds(116, 2, 148, 36);
            btnToggleStatus.Width = 208;
            pnlTopActions.BringToFront();
            splitMasterDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopArea.Resize += (s, e) => LayoutVoucherHeader();
            Resize += (s, e) => LayoutVoucherGridArea();
            LayoutVoucherHeader();
            LayoutVoucherGridArea();
            UIHelper.StyleDataGridView(dgvVoucher);
            dgvVoucher.RowTemplate.Height = 64;
            dgvVoucher.Columns["colTrangThai"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _voucherBLL = new VoucherBLL();

            InitializeEvents();
            LoadVouchers();
        }

        private void LayoutVoucherGridArea()
        {
            int horizontalInset = LogicalToDeviceUnits(16);
            const int filterTopGap = 0;
            int filterHeight = LogicalToDeviceUnits(48);
            int gridGap = LogicalToDeviceUnits(4);

            int width = Math.Max(0, ClientSize.Width - horizontalInset * 2);
            int filterTop = pnlTopArea.Bottom + filterTopGap;
            int splitTop = filterTop + filterHeight + gridGap;
            int splitHeight = Math.Max(0, ClientSize.Height - splitTop);

            pnlFilterBar.SetBounds(horizontalInset, filterTop, width, filterHeight);
            SalesStyle.FilterRow(txtSearch, pnlFilterStatus);
            splitMasterDetail.SetBounds(horizontalInset, splitTop, width, splitHeight);
        }

        private void LayoutVoucherHeader()
        {
            const int titleAndButtonsHeight = 44;
            const int statsHeight = 20;

            int left = pnlTopArea.Padding.Left;
            int width = Math.Max(0, pnlTopArea.ClientSize.Width - pnlTopArea.Padding.Horizontal);

            pnlTitleAndButtons.SetBounds(left, 0, width, titleAndButtonsHeight);
            lblTitle.Top = 10;
            pnlQuickStats.SetBounds(left, titleAndButtonsHeight, width, statsHeight);
        }

        #region 1. Khởi tạo sự kiện giao diện
        private void InitializeEvents()
        {
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cboFilterStatus.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingStatusFilter || cboFilterStatus.SelectedIndex < 0) return;

                _currentTabKey = cboFilterStatus.SelectedIndex switch
                {
                    1 => "DangHieuLuc",
                    2 => "SapToi",
                    3 => "HetHan",
                    _ => "TatCa"
                };
                ApplyFilter();
            };

            dgvVoucher.SelectionChanged += DgvVoucher_SelectionChanged;
            dgvVoucher.CellPainting += DgvVoucher_CellPainting;
            dgvVoucher.CellClick += DgvVoucher_CellClick;

            rdoPercentage.CheckedChanged += (s, e) => UpdateDiscountMechanismUI();
            rdoFixedAmount.CheckedChanged += (s, e) => UpdateDiscountMechanismUI();

            toggleKichHoat.CheckedChanged += (s, e) =>
            {
                lblKichHoat.Text = toggleKichHoat.Checked ? "KÍCH HOẠT" : "TẠM NGƯNG";
                lblKichHoat.ForeColor = toggleKichHoat.Checked ? UIHelper.TextMain : UIHelper.DangerRed;
            };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            btnToggleStatus.Click += BtnToggleStatus_Click;

            btnAddVoucher.Click += BtnAddVoucher_Click;
            btnExportExcel.Click += BtnExportExcel_Click;
            btnHistory.Click += BtnHistory_Click;
        }
        #endregion

        #region 2. Tải & Lọc Dữ Liệu
        internal void LoadVouchers()
        {
            ApplyFilter();
            UpdateStats();
        }

        private void ApplyFilter(string? preserveVoucherCode = null)
        {
            if (string.IsNullOrEmpty(preserveVoucherCode) && _selectedVoucher != null && !_isCreatingNew)
            {
                preserveVoucherCode = _selectedVoucher.VoucherCode;
            }

            string keyword = (txtSearch.Text ?? "").Trim().ToLower();

            _displayedVouchers = _voucherBLL.LoadVouchers().Where(v =>
            {
                bool matchKeyword = string.IsNullOrEmpty(keyword) ||
                                    v.VoucherCode.ToLower().Contains(keyword) ||
                                    v.ProgramName.ToLower().Contains(keyword);

                bool matchTab = true;
                if (_currentTabKey == "DangHieuLuc") matchTab = v.Status == "Đang hiệu lực";
                else if (_currentTabKey == "SapToi") matchTab = v.Status == "Sắp diễn ra";
                else if (_currentTabKey == "HetHan") matchTab = v.Status == "Hết hạn" || v.Status == "Hết lượt" || v.Status == "Tạm dừng";

                return matchKeyword && matchTab;
            }).ToList();

            RenderVoucherGrid(preserveVoucherCode);
        }

        private void RenderVoucherGrid(string? preserveVoucherCode = null)
        {
            dgvVoucher.SuspendLayout();
            dgvVoucher.Rows.Clear();

            int stt = 1;
            int targetRowIndex = -1;

            foreach (var v in _displayedVouchers)
            {
                int rowIndex = dgvVoucher.Rows.Add(
                    stt++,
                    v.VoucherCode,
                    v.ProgramName,
                    v.UuDaiDisplay,
                    v.LuotDungDisplay,
                    v.Scope,
                    v.Status,
                    "❐"
                );
                dgvVoucher.Rows[rowIndex].Tag = v;

                if (!string.IsNullOrEmpty(preserveVoucherCode) && v.VoucherCode.Equals(preserveVoucherCode, StringComparison.OrdinalIgnoreCase))
                {
                    targetRowIndex = rowIndex;
                }
            }

            dgvVoucher.ResumeLayout();

            if (dgvVoucher.Rows.Count > 0)
            {
                int selectIndex = (targetRowIndex >= 0 && targetRowIndex < dgvVoucher.Rows.Count) ? targetRowIndex : 0;
                dgvVoucher.ClearSelection();
                dgvVoucher.Rows[selectIndex].Selected = true;
                if (dgvVoucher.Rows[selectIndex].Tag is Voucher v)
                {
                    _selectedVoucher = v;
                    DisplayVoucherDetails(v);
                }
            }
        }

        private void UpdateStats()
        {
            var allVouchers = _voucherBLL.LoadVouchers();
            int total = allVouchers.Count;
            int active = allVouchers.Count(v => v.Status == "Đang hiệu lực");
            int upcoming = allVouchers.Count(v => v.Status == "Sắp diễn ra");
            int expired = allVouchers.Count(v => v.Status == "Hết hạn" || v.Status == "Hết lượt" || v.Status == "Tạm dừng");

            _voucherStats = $"{total} voucher  ·  {active} đang hiệu lực  ·  {upcoming} sắp diễn ra  ·  {expired} hết hạn / tạm dừng";
            LoadMonthlyUsage(DateTime.Today);

            _updatingStatusFilter = true;
            cboFilterStatus.Items.Clear();
            cboFilterStatus.Items.AddRange(new object[]
            {
                $"Tất cả ({total})",
                $"Đang hiệu lực ({active})",
                $"Sắp tới ({upcoming})",
                $"Hết hạn ({expired})"
            });
            cboFilterStatus.SelectedIndex = _currentTabKey switch
            {
                "DangHieuLuc" => 1,
                "SapToi" => 2,
                "HetHan" => 3,
                _ => 0
            };
            _updatingStatusFilter = false;
        }
        #endregion

        #region 3. Hiển Thị Chi Tiết Voucher Lên Form
        private void DgvVoucher_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvVoucher.SelectedRows.Count == 0) return;

            var row = dgvVoucher.SelectedRows[0];
            if (row.Tag is Voucher v)
            {
                _selectedVoucher = v;
                _isCreatingNew = false;
                DisplayVoucherDetails(v);
            }
        }

        private void DisplayVoucherDetails(Voucher v)
        {
            lblDetailTitle.Text = $"🏷 Chi tiết Voucher: {v.VoucherCode}";

            // Đồng bộ trạng thái Toggle Switch và nút Tạm ngưng
            toggleKichHoat.Checked = v.IsActive;
            lblKichHoat.Text = v.IsActive ? "KÍCH HOẠT" : "TẠM NGƯNG";
            lblKichHoat.ForeColor = v.IsActive ? UIHelper.TextMain : UIHelper.DangerRed;

            btnToggleStatus.Text = v.IsActive ? "🚫 Tạm ngưng mã này" : "✔ Kích hoạt lại mã";
            btnToggleStatus.ForeColor = v.IsActive ? UIHelper.DangerRed : UIHelper.BadgeGreenText;

            txtVoucherCode.Text = v.VoucherCode;
            txtVoucherCode.ReadOnly = true;
            txtProgramName.Text = v.ProgramName;

            if (v.DiscountType == "PhanTram")
            {
                rdoPercentage.Checked = true;
                txtDiscountValue.Text = v.DiscountValue.ToString("0.##");
                txtMaxDiscount.Text = v.MaxDiscount > 0 ? v.MaxDiscount.ToString("#,##0") : "0";
            }
            else
            {
                rdoFixedAmount.Checked = true;
                txtDiscountValue.Text = v.DiscountValue.ToString("#,##0");
                txtMaxDiscount.Text = "0";
            }

            UpdateDiscountMechanismUI();

            txtMinOrder.Text = v.MinOrder.ToString("#,##0");

            if (v.Scope == "Tại quán") cboScope.SelectedIndex = 1;
            else if (v.Scope == "Mang về") cboScope.SelectedIndex = 2;
            else cboScope.SelectedIndex = 0;

            dtpStartDate.Value = v.StartDate;
            dtpEndDate.Value = v.EndDate;

            txtTotalUsage.Text = v.TotalUsage > 0 ? v.TotalUsage.ToString("#,##0") : "0";
            txtUsagePerOrder.Text = $"{v.LimitPerOrder} lượt / hóa đơn";

            int remaining = v.TotalUsage > 0 ? Math.Max(0, v.TotalUsage - v.UsedCount) : 9999;
            lblDaDung.Text = $"● Đã dùng: {v.UsedCount}";
            lblConLai.Text = v.TotalUsage > 0 ? $"● Còn lại: {remaining}" : "● Không giới hạn";
            if (remaining == 0 && v.TotalUsage > 0)
            {
                lblConLai.ForeColor = UIHelper.BadgeRedText;
                lblConLai.BackColor = UIHelper.BadgeRedBg;
            }
            else
            {
                lblConLai.ForeColor = UIHelper.BadgeGreenText;
                lblConLai.BackColor = UIHelper.BadgeGreenBg;
            }

            txtNote.Text = v.Note;
        }

        private void UpdateDiscountMechanismUI()
        {
            if (rdoPercentage.Checked)
            {
                lblMucGiam.Text = "Mức giảm";
                lblMucGiamUnit.Text = "%";
                pnlGiamToiDaContainer.Visible = true;
            }
            else
            {
                lblMucGiam.Text = "Số tiền giảm";
                lblMucGiamUnit.Text = "đ";
                pnlGiamToiDaContainer.Visible = false;
            }
        }
        #endregion

        #region 4. Tự Vẽ DataGridView (ProgressBar Lượt Dùng, Badges, Mã Vé)
        private void DgvVoucher_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
            Rectangle cellBounds = e.CellBounds;
            Graphics? g = e.Graphics;
            if (g == null) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color rowBg = isSelected ? UIHelper.RowSelected : UIHelper.CardWhite;
            using (SolidBrush bgBrush = new SolidBrush(rowBg))
            {
                g.FillRectangle(bgBrush, cellBounds);
            }

            using (Pen linePen = new Pen(UIHelper.BorderColor, 1f))
            {
                g.DrawLine(linePen, cellBounds.Left, cellBounds.Bottom - 1, cellBounds.Right, cellBounds.Bottom - 1);
            }

            if (dgvVoucher.Rows[e.RowIndex].Tag is not Voucher v) return;

            string colName = dgvVoucher.Columns[e.ColumnIndex].Name;

            if (colName == "colSTT")
            {
                TextRenderer.DrawText(g, e.Value?.ToString() ?? "", UIHelper.FontRegular, cellBounds, UIHelper.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
                return;
            }

            if (colName == "colMaVoucher")
            {
                string maText = $"🎫 {v.VoucherCode}";
                Size textSize = TextRenderer.MeasureText(g, maText, UIHelper.FontBold);
                int badgeW = Math.Min(cellBounds.Width - 12, Math.Max(textSize.Width + 16, 95));
                int badgeH = 28;
                Rectangle badgeRect = new Rectangle(cellBounds.Left + 6, cellBounds.Top + (cellBounds.Height - badgeH) / 2, badgeW, badgeH);

                using (GraphicsPath path = UIHelper.GetRoundedPath(badgeRect, 6))
                {
                using (SolidBrush fillB = new SolidBrush(UIHelper.BgMain))
                    {
                        g.FillPath(fillB, path);
                    }
                using (Pen pen = new Pen(UIHelper.BorderColor, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                TextRenderer.DrawText(g, maText, UIHelper.FontBold, badgeRect, UIHelper.TextMain,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
                return;
            }

            if (colName == "colTenChuongTrinh")
            {
                Rectangle titleRect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 3, cellBounds.Width - 16, 36);
                Rectangle subRect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 39, cellBounds.Width - 16, 20);

                TextRenderer.DrawText(g, v.ProgramName, UIHelper.FontBold, titleRect, UIHelper.TextMain,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(g, v.ScheduleText, UIHelper.FontSmall, subRect, UIHelper.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                e.Handled = true;
                return;
            }

            if (colName == "colUuDai")
            {
                Rectangle line1Rect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 6, cellBounds.Width - 16, 20);
                Rectangle line2Rect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 26, cellBounds.Width - 16, 16);

                TextRenderer.DrawText(g, v.UuDaiDisplay, UIHelper.FontBold, line1Rect, UIHelper.TextMain,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                TextRenderer.DrawText(g, v.DieuKienDisplay, UIHelper.FontSmall, line2Rect, UIHelper.TextMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                e.Handled = true;
                return;
            }

            if (colName == "colLuotDung")
            {
                Rectangle textRect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 6, cellBounds.Width - 16, 20);

                if (v.TotalUsage > 0)
                {
                    TextRenderer.DrawText(g, v.LuotDungDisplay, UIHelper.FontBold, textRect, UIHelper.TextMain,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                    int barW = cellBounds.Width - 20;
                    int barH = 5;
                    Rectangle barTrack = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 30, barW, barH);

                    using (GraphicsPath trackPath = UIHelper.GetCapsulePath(barTrack))
            using (SolidBrush trackBrush = new SolidBrush(UIHelper.BadgeGrayBg))
                    {
                        g.FillPath(trackBrush, trackPath);
                    }

                    double pt = v.PhanTramLuotDung;
                    int fillW = (int)Math.Max(barH, barW * (pt / 100.0));
                    if (fillW > 0)
                    {
                        Rectangle barFill = new Rectangle(barTrack.X, barTrack.Y, Math.Min(barW, fillW), barH);

            Color fillColor = UIHelper.PrimaryCoffee;
            if (pt >= 100) fillColor = UIHelper.DangerRed;
            else if (pt >= 80) fillColor = UIHelper.AccentOrange;

                        using (GraphicsPath fillPath = UIHelper.GetCapsulePath(barFill))
                        using (SolidBrush fillBrush = new SolidBrush(fillColor))
                        {
                            g.FillPath(fillBrush, fillPath);
                        }
                    }
                }
                else
                {
                    TextRenderer.DrawText(g, "Không giới hạn", UIHelper.FontBold, textRect, UIHelper.TextMain,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                    Rectangle subRect = new Rectangle(cellBounds.Left + 8, cellBounds.Top + 26, cellBounds.Width - 16, 16);
                    TextRenderer.DrawText(g, $"Đã dùng {v.UsedCount} lượt", UIHelper.FontSmall, subRect, UIHelper.TextMuted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }

                e.Handled = true;
                return;
            }

            if (colName == "colPhamVi")
            {
                TextRenderer.DrawText(g, v.Scope, UIHelper.FontRegular, cellBounds, UIHelper.TextMain,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
                return;
            }

            if (colName == "colTrangThai")
            {
                Color bgPill;
                Color textPill;
                string badgeText;

                switch (v.Status)
                {
                    case "Đang hiệu lực":
                        bgPill = UIHelper.BadgeGreenBg;
                        textPill = UIHelper.BadgeGreenText;
                        badgeText = "Đang hiệu lực";
                        break;
                    case "Sắp diễn ra":
                        bgPill = UIHelper.BadgeOrangeBg;
                        textPill = UIHelper.BadgeOrangeText;
                        badgeText = "Sắp diễn ra";
                        break;
                    case "Hết lượt":
                    case "Hết hạn":
                        bgPill = UIHelper.BadgeRedBg;
                        textPill = UIHelper.BadgeRedText;
                        badgeText = "Hết lượt";
                        break;
                    default:
                        bgPill = UIHelper.BadgeGrayBg;
                        textPill = UIHelper.BadgeGrayText;
                        badgeText = "Tạm dừng";
                        break;
                }

                UIHelper.DrawCenteredStatusBadge(g, cellBounds, badgeText, new UIHelper.CenteredStatusBadgeOptions
                {
                    BackgroundColor = bgPill,
                    TextColor = textPill,
                    MaxWidth = 115,
                    HorizontalInset = 16,
                    Height = 26
                });

                e.Handled = true;
                return;
            }

            if (colName == "colThaoTac")
            {
                using (Font iconFont = new Font("Segoe UI", 11F))
                {
                    TextRenderer.DrawText(g, "❐", iconFont, cellBounds, UIHelper.TextMuted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
                return;
            }
        }

        private void DgvVoucher_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvVoucher.Rows.Count) return;

            if (dgvVoucher.Columns[e.ColumnIndex].Name == "colThaoTac")
            {
                if (dgvVoucher.Rows[e.RowIndex].Tag is Voucher v)
                {
                    Clipboard.SetText(v.VoucherCode);
                    MessageHelper.ShowInfo($"Đã sao chép mã voucher '{v.VoucherCode}' vào bộ nhớ tạm!", "Sao chép thành công");
                }
            }
        }
        #endregion

        #region 5. Thao Tác Lưu & Quản Lý Voucher
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string code = txtVoucherCode.Text.Trim().ToUpper();
            string name = txtProgramName.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                MessageHelper.ShowWarning("Vui lòng nhập Mã Voucher!", "Thiếu thông tin");
                txtVoucherCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageHelper.ShowWarning("Vui lòng nhập Tên chương trình khuyến mãi!", "Thiếu thông tin");
                txtProgramName.Focus();
                return;
            }

            if (dtpEndDate.Value < dtpStartDate.Value)
            {
                MessageHelper.ShowWarning("Thời gian kết thúc không được nhỏ hơn thời gian bắt đầu!", "Lỗi thời gian");
                dtpEndDate.Focus();
                return;
            }

            decimal.TryParse(txtDiscountValue.Text.Replace(",", "").Replace(".", "").Trim(), out decimal discountVal);
            decimal.TryParse(txtMaxDiscount.Text.Replace(",", "").Replace(".", "").Trim(), out decimal maxDiscount);
            decimal.TryParse(txtMinOrder.Text.Replace(",", "").Replace(".", "").Trim(), out decimal minOrder);
            int.TryParse(txtTotalUsage.Text.Replace(",", "").Replace(".", "").Trim(), out int totalUsage);
            string ghDigits = new string(txtUsagePerOrder.Text.TakeWhile(char.IsDigit).ToArray());
            int.TryParse(ghDigits, out int limitPerOrder);
            if (limitPerOrder <= 0) limitPerOrder = 1;

            string newStatus = "Đang hiệu lực";
            if (!toggleKichHoat.Checked)
            {
                newStatus = "Tạm dừng";
            }
            else if (totalUsage > 0 && (_selectedVoucher?.UsedCount ?? 0) >= totalUsage)
            {
                newStatus = "Hết lượt";
            }
            else if (DateTime.Now < dtpStartDate.Value)
            {
                newStatus = "Sắp diễn ra";
            }
            else if (DateTime.Now > dtpEndDate.Value)
            {
                newStatus = "Hết hạn";
            }

            string newScope = cboScope.SelectedIndex switch
            {
                1 => "Tại quán",
                2 => "Mang về",
                _ => "Tất cả"
            };

            if (_isCreatingNew || _selectedVoucher == null)
            {
                var existing = _voucherBLL.GetVoucherByCode(code);
                if (existing != null)
                {
                    MessageHelper.ShowWarning($"Mã voucher '{code}' đã tồn tại trong hệ thống. Vui lòng chọn mã khác!", "Trùng mã");
                    return;
                }

                Voucher newVoucher = new Voucher
                {
                    VoucherCode = code,
                    ProgramName = name,
                    ScheduleText = $"{dtpStartDate.Value:dd/MM HH:mm} - {dtpEndDate.Value:dd/MM/yyyy HH:mm}",
                    DiscountType = rdoPercentage.Checked ? "PhanTram" : "TienMat",
                    DiscountValue = discountVal,
                    MaxDiscount = rdoPercentage.Checked ? maxDiscount : 0,
                    MinOrder = minOrder,
                    Scope = newScope,
                    StartDate = dtpStartDate.Value,
                    EndDate = dtpEndDate.Value,
                    TotalUsage = totalUsage,
                    UsedCount = 0,
                    LimitPerOrder = limitPerOrder,
                    Status = newStatus,
                    IsActive = toggleKichHoat.Checked,
                    Note = txtNote.Text.Trim()
                };

                if (!_voucherBLL.SaveVoucher(newVoucher, out var error))
                {
                    MessageBox.Show(this, string.IsNullOrWhiteSpace(error) ? "Dữ liệu đã thay đổi. Hãy tải lại." : error, "Không thể lưu voucher");
                    LoadVouchers();
                    return;
                }
                _selectedVoucher = newVoucher;
                _isCreatingNew = false;

                ApplyFilter(newVoucher.VoucherCode);
                UpdateStats();

                MessageHelper.ShowInfo($"Đã tạo mới mã voucher '{newVoucher.VoucherCode}' thành công!", "Tạo voucher thành công");
            }
            else
            {
                string targetCode = _selectedVoucher.VoucherCode;
                _selectedVoucher.ProgramName = name;
                _selectedVoucher.DiscountType = rdoPercentage.Checked ? "PhanTram" : "TienMat";
                _selectedVoucher.DiscountValue = discountVal;
                _selectedVoucher.MaxDiscount = rdoPercentage.Checked ? maxDiscount : 0;
                _selectedVoucher.MinOrder = minOrder;
                _selectedVoucher.Scope = newScope;
                _selectedVoucher.StartDate = dtpStartDate.Value;
                _selectedVoucher.EndDate = dtpEndDate.Value;
                _selectedVoucher.TotalUsage = totalUsage;
                _selectedVoucher.LimitPerOrder = limitPerOrder;
                _selectedVoucher.Status = newStatus;
                _selectedVoucher.IsActive = toggleKichHoat.Checked;
                _selectedVoucher.Note = txtNote.Text.Trim();

                if (!_voucherBLL.SaveVoucher(_selectedVoucher, out var error))
                {
                    MessageBox.Show(this, string.IsNullOrWhiteSpace(error) ? "Dữ liệu đã thay đổi. Hãy tải lại." : error, "Không thể lưu voucher");
                    LoadVouchers();
                    return;
                }

                ApplyFilter(targetCode);
                UpdateStats();

                MessageHelper.ShowInfo($"Đã cập nhật thay đổi cho mã voucher '{targetCode}' thành công!", "Lưu thay đổi");
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (_selectedVoucher != null)
            {
                DisplayVoucherDetails(_selectedVoucher);
            }
        }

        private void BtnToggleStatus_Click(object? sender, EventArgs e)
        {
            if (_selectedVoucher == null) return;

            string targetCode = _selectedVoucher.VoucherCode;
            string action = _selectedVoucher.IsActive ? "tạm ngưng" : "kích hoạt lại";
            bool confirmed = MessageHelper.Confirm($"Bạn có chắc chắn muốn {action} mã voucher '{targetCode}' không?", "Xác nhận");

            if (confirmed)
            {
                if (!_voucherBLL.ToggleVoucherStatus(targetCode))
                {
                    MessageBox.Show(this, "Không thể đổi trạng thái voucher. Hãy tải lại.", "Voucher");
                    return;
                }

                ApplyFilter(targetCode);
                UpdateStats();

                string currentStatus = _selectedVoucher?.Status ?? (_selectedVoucher?.IsActive == true ? "Đang hiệu lực" : "Tạm dừng");
                MessageHelper.ShowInfo($"Mã voucher '{targetCode}' đã được chuyển sang trạng thái: {currentStatus}.", "Thông báo");
            }
        }

        private void BtnAddVoucher_Click(object? sender, EventArgs e)
        {
            _isCreatingNew = true;
            _selectedVoucher = null;

            lblDetailTitle.Text = "🏷 Tạo Voucher mới";
            toggleKichHoat.Checked = true;

            int maxSo = 0;
            foreach (var v in _voucherBLL.LoadVouchers())
            {
                if (v.VoucherCode.StartsWith("KM", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(v.VoucherCode.Substring(2), out int so) && so > maxSo)
                {
                    maxSo = so;
                }
            }
            string newCode = $"KM{maxSo + 1:D2}";
            txtVoucherCode.Text = newCode;
            txtVoucherCode.ReadOnly = false;
            txtProgramName.Text = "Khuyến mãi mới - Mộc Cafe";

            rdoPercentage.Checked = true;
            txtDiscountValue.Text = "10";
            txtMaxDiscount.Text = "20,000";
            txtMinOrder.Text = "50,000";
            cboScope.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddDays(30);

            txtTotalUsage.Text = "100";
            txtUsagePerOrder.Text = "1 lượt / hóa đơn";
            lblDaDung.Text = "● Đã dùng: 0";
            lblConLai.Text = "● Còn lại: 100";
            lblConLai.ForeColor = UIHelper.BadgeGreenText;
            lblConLai.BackColor = UIHelper.BadgeGreenBg;
            txtNote.Text = "Áp dụng cho hóa đơn đạt giá trị tối thiểu.";

            txtVoucherCode.Focus();
        }

        private void BtnExportExcel_Click(object? sender, EventArgs e)
        {
            if (_displayedVouchers.Count == 0)
            {
                MessageHelper.ShowWarning("Không có voucher nào để xuất Excel!", "Xuất dữ liệu");
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách Voucher ra tệp Excel",
                Filter = "Tệp Excel (*.xlsx)|*.xlsx",
                FileName = $"DanhSachVoucher_MocCafe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog(this.FindForm()) != DialogResult.OK)
                return;

            if (ExcelHelper.ExportVouchersToExcel(sfd.FileName, _displayedVouchers, out string err))
            {
                var res = MessageBox.Show(
                    $"Đã xuất {_displayedVouchers.Count} voucher ra tệp Excel thành công!\nĐường dẫn: {sfd.FileName}\n\nBạn có muốn mở tệp ngay không?",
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
                MessageHelper.ShowError($"Lỗi khi xuất tệp Excel: {err}", "Lỗi");
            }
        }

        private string _voucherStats = "";

        private DataTable? LoadMonthlyUsage(DateTime month)
        {
            try
            {
                var usage = _voucherBLL.GetMonthlyUsage(month);
                string discount = Dialogs.dlgVoucherHistory.TotalDiscount(usage);
                lblQuickStats.Text = $"{_voucherStats}   |   Tháng {month:MM/yyyy} giảm {discount} cho {usage.Rows.Count} đơn";
                return usage;
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                lblQuickStats.Text = $"{_voucherStats}   |   Chưa tải được lịch sử áp dụng";
                return null;
            }
        }

        private void BtnHistory_Click(object? sender, EventArgs e)
        {
            var month = DateTime.Today;
            var usage = LoadMonthlyUsage(month);
            if (usage == null)
            {
                MessageHelper.ShowError("Không tải được lịch sử voucher. Vui lòng thử lại.");
                return;
            }
            using var dialog = new Dialogs.dlgVoucherHistory(month, usage);
            dialog.ShowDialog(this);
        }
        #endregion
    }
}
