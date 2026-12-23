using System.Data;
using DoAnLapTrinhTrucQuan.DAL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucStatisticReport : UserControl
    {
        private static readonly Color BrownDark = Color.FromArgb(74, 48, 32);
        private static readonly Color BrownPeak = Color.FromArgb(145, 95, 58);
        private static readonly Color CreamBorder = Color.FromArgb(232, 224, 218);
        private static readonly Color TextDark = Color.FromArgb(45, 30, 20);
        private static readonly Color TextMuted = Color.FromArgb(120, 110, 102);

        private sealed class ReportSnapshot
        {
            public string DateRangeText { get; init; } = "";
            public decimal NetRevenue { get; init; }
            public string RevenueSub { get; init; } = "";
            public string RevenueTrend { get; init; } = "";
            public int TotalOrders { get; init; }
            public decimal AvgOrder { get; init; }
            public decimal Cogs { get; init; }
            public string CogsRate { get; init; } = "";
            public decimal GrossProfit { get; init; }
            public string MarginRate { get; init; } = "";
            public decimal Discount { get; init; }
            public string VoucherNote { get; init; } = "";
            public decimal[] HourlyRevenue { get; init; } = Array.Empty<decimal>();
            public (string Name, decimal Amount, double Pct, int TxCount, Color Color)[] Payments { get; init; } = Array.Empty<(string, decimal, double, int, Color)>();
            public (int Rank, string Name, string Qty, decimal UnitPrice, decimal Total, double SharePct)[] TopItems { get; init; } = Array.Empty<(int, string, string, decimal, decimal, double)>();
            public string Top5ShareText { get; init; } = "";
            public decimal CashIn { get; init; }
            public required ReportDAL.Filter Filter { get; init; }
            public required DataTable Items { get; init; }
            public required DataTable Shifts { get; init; }
            public bool MissingCost { get; init; }
        }

        private readonly string[] periods = { "Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này" };
        private readonly Dictionary<string, Button> tabButtons = new();
        private string activeTab = "Hôm nay";
        private ReportSnapshot currentData = null!;
        private int hoveredBarIndex = -1;
        private readonly ToolTip chartToolTip = new();

        private readonly string[] hourLabels = Enumerable.Range(0, 24).Select(i => $"{i:00}h").ToArray();

        public ucStatisticReport()
        {
            InitializeComponent();
            lblTitle.Font = UIHelper.FontTitleLarge;
            lblTitle.ForeColor = UIHelper.TextMain;
            SalesStyle.ActionButton(btnXuatExcel);
            SalesStyle.ActionButton(btnXuatPdf);
            SalesStyle.ActionButton(btnInBaoCao, true);
            UIHelper.StyleDataGridView(dgvTop5);
            dgvTop5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop5.ColumnHeadersHeight = 30;
            dgvTop5.RowTemplate.Height = 34;
            SetupKpiCard(pnlKpi1, lblKpi1Title, lblKpi1Val, lblKpi1Sub, lblKpi1Badge,
                "Doanh thu thuần", BrownDark, Color.FromArgb(232, 244, 234), Color.FromArgb(46, 125, 50));
            SetupKpiCard(pnlKpi2, lblKpi2Title, lblKpi2Val, lblKpi2Sub, lblKpi2Badge,
                "Tổng đơn hàng", BrownPeak, Color.FromArgb(245, 238, 230), BrownDark);
            SetupKpiCard(pnlKpi3, lblKpi3Title, lblKpi3Val, lblKpi3Sub, lblKpi3Badge,
                "Giá vốn (COGS)", BrownPeak, Color.FromArgb(245, 238, 230), BrownDark);
            SetupKpiCard(pnlKpi4, lblKpi4Title, lblKpi4Val, lblKpi4Sub, lblKpi4Badge,
                "Lợi nhuận gộp", BrownDark, Color.FromArgb(232, 244, 234), Color.FromArgb(46, 125, 50));
            SetupKpiCard(pnlKpi5, lblKpi5Title, lblKpi5Val, lblKpi5Sub, lblKpi5Badge,
                "Giảm giá / Voucher", BrownPeak, Color.FromArgb(252, 236, 230), Color.FromArgb(160, 70, 50));
            BuildCashRows();
            pnlCashCard.Controls.Add(cashShift);
            pnlCashBody.Controls.Add(MakeCashRow("Tiền thực đếm", out cashCounted, 134));
            pnlCashDiffBar.Top = 166;
            cashShift.SelectedIndexChanged += (_, _) => DisplayShift();
            dgvTop5.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvTop5.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvTop5.RowTemplate.MinimumHeight = 40;
            foreach (DataGridViewColumn column in dgvTop5.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            BuildTimeTabs();
            WireEvents();
            dgvTop5.Columns[3].HeaderText = "Đơn giá TB";
            dgvTop5.Columns[4].HeaderText = "Trước giảm";
            lblKpi3Title.Text = "Giá vốn ước tính";
            lblKpi4Title.Text = "Lãi gộp ước tính";
            Load += (_, _) => { if (!DesignMode) LoadReport(activeTab); };
            LayoutResponsive();
        }

        private static void BindFilter(ComboBox box, string query)
        {
            var table = DbHelper.ExecuteQuery(query);
            box.Items.Clear();
            box.DisplayMember = "Caption";
            box.ValueMember = "Id";
            box.DataSource = table;
            box.SelectedIndex = 0;
        }

        private ReportSnapshot ReadReport(string key)
        {
            if (cboCa.DataSource == null)
                BindFilter(cboCa, """
                    SELECT 0 Id,N'Cả ngày' Caption UNION ALL
                    SELECT ShiftId,CONCAT(Name,' (',CONVERT(char(5),StartTime,108),' - ',CONVERT(char(5),EndTime,108),')')
                    FROM Shift ORDER BY Id
                    """);
            if (cboThuNgan.DataSource == null)
                BindFilter(cboThuNgan, """
                    SELECT 0 Id,N'Tất cả nhân viên' Caption UNION ALL
                    SELECT EmployeeId,CONCAT(FullName,' · ',Code) FROM Employee ORDER BY Id
                    """);
            var today = DateTime.Today;
            var start = key switch
            {
                "Hôm qua" => today.AddDays(-1),
                "7 ngày qua" => today.AddDays(-6),
                "Tháng này" => new DateTime(today.Year, today.Month, 1),
                _ => today
            };
            var end = key == "Hôm qua" ? today : today.AddDays(1);
            var filter = new ReportDAL.Filter(start, end, (int)cboCa.SelectedValue!, (int)cboThuNgan.SelectedValue!,
                $"{cboCa.Text} · {cboThuNgan.Text}");
            var tables = ReportDAL.Load(filter).Tables;
            var previous = (decimal)tables[0].Rows[0][0];
            var rows = tables[1].AsEnumerable();
            var hourly = new decimal[24];
            foreach (var row in rows) hourly[(int)row[0]] += (decimal)row[2];
            decimal net = hourly.Sum();
            double Percent(decimal amount, decimal total) => total == 0 ? 0 : (double)(100 * amount / total);
            var payments = rows.GroupBy(r => (string)r[1]).Select(g =>
            {
                var (name, color) = g.Key switch
                {
                    "Cash" => ("Tiền mặt", BrownDark),
                    "Transfer" => ("Chuyển khoản", BrownPeak),
                    _ => ("Thẻ", Color.DarkSeaGreen)
                };
                var amount = g.Sum(r => (decimal)r[2]);
                return (name, amount, Percent(amount, net), g.Sum(r => (int)r[3]), color);
            }).ToArray();
            var totals = tables[2].Rows[0];
            var count = (int)totals[0];
            var items = tables[3].AsEnumerable();
            decimal gross = items.Sum(r => (decimal)r[3]);
            decimal cost = Math.Round(items.Sum(r => r.Field<decimal?>(4) ?? 0));
            var top = items.Take(5).Select((r,i) => (i+1, (string)r[0], r[1].ToString()!,
                (decimal)r[2], (decimal)r[3], Percent((decimal)r[3], gross))).ToArray();
            return new ReportSnapshot
            {
                Filter = filter, Items = tables[3],
                DateRangeText = $"📅  {start:dd/MM/yyyy} – {end.AddDays(-1):dd/MM/yyyy}",
                NetRevenue = net, HourlyRevenue = hourly, Payments = payments,
                RevenueSub = "So kỳ trước",
                RevenueTrend = previous == 0 ? "—" : $"{Percent(net-previous, previous):+0.0;-0.0;0.0}%",
                TotalOrders = count, AvgOrder = count == 0 ? 0 : net/count,
                Discount = (decimal)totals[1], VoucherNote = $"{totals[2]} đơn",
                Cogs = cost, CogsRate = $"{Percent(cost,net):0.0}%",
                GrossProfit = net-cost, MarginRate = $"{Percent(net-cost,net):0.0}%",
                MissingCost = items.Any(r => r.IsNull(4)),
                TopItems = top, Top5ShareText = $"{top.Sum(x => x.Item6):0.0}% trước giảm",
                CashIn = rows.Where(r => (string)r[1]=="Cash").Sum(r => (decimal)r[2]),
                Shifts = tables[4]
            };
        }

        private void BuildTimeTabs()
        {
            pnlTimeTabs.Controls.Clear();
            tabButtons.Clear();
            int x = 0;
            foreach (var name in periods)
            {
                var btn = new Button
                {
                    Text = name,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Height = 28,
                    Padding = new Padding(10, 0, 10, 0),
                    Location = new Point(x, 2),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 1;
                string captured = name;
                btn.Click += (_, _) => LoadReport(captured);
                pnlTimeTabs.Controls.Add(btn);
                tabButtons[name] = btn;
                x += btn.Width + 6;
            }
        }

        private void RefreshTabStyles()
        {
            int left = 0;
            foreach (var kv in tabButtons)
            {
                bool active = kv.Key == activeTab;
                kv.Value.BackColor = active ? BrownDark : Color.FromArgb(247, 243, 239);
                kv.Value.ForeColor = active ? Color.White : Color.FromArgb(75, 65, 58);
                kv.Value.FlatAppearance.BorderColor = active ? BrownDark : CreamBorder;
                if (kv.Value.Font.Bold != active || kv.Value.Font.Size != 8.5F)
                    kv.Value.Font = new Font("Segoe UI", 8.5F, active ? FontStyle.Bold : FontStyle.Regular);
                kv.Value.Left = left;
                left += kv.Value.PreferredSize.Width + 6;
            }
        }

        internal void RefreshData() => LoadReport(activeTab);

        private void LoadReport(string key)
        {
            ReportSnapshot data;
            try { data = ReadReport(key); }
            catch (Exception ex)
            {
                SetActions(false);
                lblDateRange.Text = "Lỗi tải báo cáo";
                MessageBox.Show(DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể tải báo cáo");
                return;
            }
            SetActions(true);
            activeTab = key;
            currentData = data;
            RefreshTabStyles();

            lblDateRange.Text = data.DateRangeText;

            // KPI 1
            lblKpi1Val.Text = $"{data.NetRevenue:N0} đ";
            lblKpi1Sub.Text = data.RevenueSub;
            lblKpi1Badge.Text = data.RevenueTrend;

            // KPI 2
            lblKpi2Val.Text = $"{data.TotalOrders:N0} hóa đơn";
            lblKpi2Sub.Text = "TB / đơn";
            lblKpi2Badge.Text = $"{data.AvgOrder:N0} đ";

            // KPI 3
            lblKpi3Val.Text = $"{data.Cogs:N0} đ";
            lblKpi3Sub.Text = "Tỷ lệ vốn";
            lblKpi3Badge.Text = data.CogsRate;

            // KPI 4
            lblKpi4Val.Text = $"{data.GrossProfit:N0} đ";
            lblKpi4Sub.Text = "Biên lãi";
            lblKpi4Badge.Text = data.MarginRate;

            // KPI 5
            lblKpi5Val.Text = $"{data.Discount:N0} đ";
            lblKpi5Sub.Text = "Dùng voucher";
            lblKpi5Badge.Text = data.VoucherNote;

            // Payment Breakdown List
            BuildPaymentList(data);

            // Top 5 Table
            dgvTop5.Rows.Clear();
            foreach (var item in data.TopItems)
            {
                dgvTop5.Rows.Add(
                    item.Rank.ToString(),
                    item.Name,
                    item.Qty,
                    $"{item.UnitPrice:N0} đ",
                    $"{item.Total:N0} đ",
                    $"{item.SharePct:0.0}%"
                );
            }
            lblTop5Share.Text = data.Top5ShareText;
            decimal top5Sum = data.TopItems.Sum(i => i.Total);
            lblTop5Total.Text = $"Top 5 trước giảm: {top5Sum:N0} đ";

            if (data.MissingCost)
            {
                lblKpi3Val.Text = lblKpi4Val.Text = "Thiếu công thức";
                lblKpi3Badge.Text = lblKpi4Badge.Text = "—";
            }
            lblPaymentBadge.Text = data.TotalOrders == 0 ? "Chưa có giao dịch" : "100% Thu";
            lnkViewAllMenu.Text = $"Xem cả {data.Items.Rows.Count} món đã bán >";
            ShowCash(data);
            pnlHourlyChart.Invalidate();
            pnlDonutChart.Invalidate();
            LayoutResponsive();
        }

        private void BuildPaymentList(ReportSnapshot data)
        {
            while (pnlPaymentList.Controls.Count > 0) pnlPaymentList.Controls[0].Dispose();
            int y = 2;
            foreach (var p in data.Payments)
            {
                var row = new Panel { Location = new Point(0, y), Size = new Size(pnlPaymentList.Width, 32), BackColor = Color.White };
                var dot = new Label
                {
                    Text = "●",
                    ForeColor = p.Color,
                    Font = new Font("Segoe UI", 10F),
                    Location = new Point(0, 5),
                    Size = new Size(18, 22)
                };
                var nameLbl = new Label
                {
                    Text = p.Name,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = TextDark,
                    Location = new Point(20, 6),
                    AutoSize = true
                };
                var amtLbl = new Label
                {
                    Text = $"{p.Amount:N0} đ",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = TextDark,
                    TextAlign = ContentAlignment.TopRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(row.Width - 135, 1),
                    Size = new Size(135, 16)
                };
                var pctLbl = new Label
                {
                    Text = $"{p.Pct:0.0}% · {p.TxCount} GD",
                    Font = new Font("Segoe UI", 7.5F),
                    ForeColor = TextMuted,
                    TextAlign = ContentAlignment.TopRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(row.Width - 135, 16),
                    Size = new Size(135, 14)
                };
                row.Controls.AddRange(new Control[] { dot, nameLbl, amtLbl, pctLbl });
                pnlPaymentList.Controls.Add(row);
                y += 34;
            }
        }

        private void WireEvents()
        {
            pnlContainer.Dock = DockStyle.Top;
            pnlContainer.Resize += (_, _) => LayoutResponsive();
            pnlHourlyChart.Paint += PnlHourlyChart_Paint;
            pnlHourlyChart.MouseMove += PnlHourlyChart_MouseMove;
            pnlHourlyChart.MouseLeave += (_, _) => { hoveredBarIndex = -1; chartToolTip.Hide(pnlHourlyChart); pnlHourlyChart.Invalidate(); };
            pnlDonutChart.Paint += PnlDonutChart_Paint;
            dgvTop5.CellPainting += DgvTop5_CellPainting;

            btnApDung.Click += (_, _) => LoadReport(activeTab);
            btnXuatExcel.Click += (_, _) => RunAction(ExportExcel);
            btnXuatPdf.Click += (_, _) => RunAction(() => PrintReport(true));
            btnInBaoCao.Click += (_, _) => RunAction(() => PrintReport(false));
            btnXacNhanKetCa.Click += (_, _) => RunAction(ConfirmCash);
            lnkViewAllMenu.LinkClicked += (_, _) => RunAction(ShowItems);
            cboCa.SelectionChangeCommitted += (_, _) => SetActions(false);
            cboThuNgan.SelectionChangeCommitted += (_, _) => SetActions(false);
            SetActions(false);
        }

        private void LayoutResponsive()
        {
            int innerW = Math.Max(940, pnlContainer.ClientSize.Width - 40);

            // Header
            pnlHeader.SetBounds(20, 12, innerW, 56);
            lblTitle.Location = new Point(0, 8);
            pnlFilterCard.SetBounds(20, 74, innerW, 94);
            pnlTimeTabs.SetBounds(12, 5, innerW - 24, 40);
            pnlFilterControls.SetBounds(12, 48, innerW - 24, 42);
            lblDateRange.Location = new Point(0, 8);
            pnlKpiRow.SetBounds(20, 180, innerW, 108);
            pnlChartsRow.Location = new Point(20, 300);
            btnInBaoCao.SetBounds(innerW - 160, 8, 160, 36);
            btnXuatPdf.SetBounds(btnInBaoCao.Left - 120, 8, 112, 36);
            btnXuatExcel.SetBounds(btnXuatPdf.Left - 128, 8, 120, 36);

            // Filter card
            btnApDung.SetBounds(pnlFilterControls.ClientSize.Width - 120, 1, 120, 32);
            lblCaLabel.Location = new Point(lblDateRange.Right + 16, 8);
            cboCa.SetBounds(lblCaLabel.Right + 8, 4, 175, 30);
            lblThuNganLabel.Location = new Point(cboCa.Right + 16, 8);
            int cashierLeft = lblThuNganLabel.Right + 8;
            int cashierWidth = Math.Min(225, btnApDung.Left - cashierLeft - 16);
            cboThuNgan.SetBounds(cashierLeft, 4, cashierWidth, 30);

            // KPI 5 equal cards
            pnlKpiRow.Width = innerW;
            var kpis = new[] { pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4, pnlKpi5 };
            int gap = 10;
            int cardW = (innerW - gap * 4) / 5;
            for (int i = 0; i < kpis.Length; i++)
            {
                kpis[i].SetBounds(i * (cardW + gap), 0, cardW, 108);
                var badge = kpis[i].Controls[3];
                badge.Location = new Point(Math.Max(0, cardW - badge.Width - 8), 76);
            }

            // Middle charts row
            pnlChartsRow.Size = new Size(innerW, 322);
            int leftW = (int)(innerW * 0.63);
            int rightW = innerW - leftW - 12;
            pnlHourlyCard.SetBounds(0, 0, leftW, 322);
            lblHourlyLegend.Location = new Point(leftW - lblHourlyLegend.Width - 16, 15);
            pnlHourlyChart.SetBounds(14, 44, leftW - 28, 264);

            pnlPaymentCard.SetBounds(leftW + 12, 0, rightW, 322);
            lblPaymentBadge.Location = new Point(rightW - lblPaymentBadge.Width - 16, 13);
            pnlDonutChart.SetBounds(14, 42, rightW - 28, 160);
            pnlPaymentList.SetBounds(14, 206, rightW - 28, 106);
            foreach (Control row in pnlPaymentList.Controls) row.Width = pnlPaymentList.Width;

            // Bottom row
            pnlBottomRow.SetBounds(pnlChartsRow.Left, pnlChartsRow.Bottom + 12, innerW, 372);
            pnlContainer.Height = pnlBottomRow.Bottom + 16;
            int botLeftW = (int)(innerW * 0.62);
            int botRightW = innerW - botLeftW - 12;
            pnlTop5Card.SetBounds(0, 0, botLeftW, 372);
            lblTop5Title.Location = new Point(14, 12);
            lblTop5Total.Location = new Point(0, 6);
            lblCashTitle.Location = new Point(14, 12);
            lblCashTitle.Text = "Két tiền theo ca";
            lblTop5Share.Location = new Point(botLeftW - lblTop5Share.Width - 16, 15);
            dgvTop5.SetBounds(14, 42, botLeftW - 28, 278);
            pnlTop5Footer.SetBounds(14, 326, botLeftW - 28, 40);
            lnkViewAllMenu.Location = new Point(pnlTop5Footer.Width - lnkViewAllMenu.Width, 6);

            pnlCashCard.SetBounds(botLeftW + 12, 0, botRightW, 372);
            lblCashStatusBadge.Location = new Point(botRightW - lblCashStatusBadge.Width - 16, 12);
            cashShift.SetBounds(14, 44, botRightW - 28, 30);
            pnlCashBody.SetBounds(14, 78, botRightW - 28, 202);
            foreach (Control c in pnlCashBody.Controls) c.Width = pnlCashBody.Width;
            pnlCashFooter.SetBounds(14, 282, botRightW - 28, 84);
            lblCashierName.AutoSize = false;
            lblCashierName.SetBounds(0, 0, pnlCashFooter.Width, 40);
            btnXacNhanKetCa.SetBounds(0, 43, pnlCashFooter.Width, 36);
        }

        // ─── Custom Paint: Hourly Bar Chart ───────────────────────────────────
        private void PnlHourlyChart_Paint(object? sender, PaintEventArgs e)
        {
            if (currentData == null || currentData.HourlyRevenue.Length == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padLeft = 44, padRight = 14, padTop = 24, padBottom = 26;
            int w = pnlHourlyChart.Width - padLeft - padRight;
            int h = pnlHourlyChart.Height - padTop - padBottom;
            if (w <= 20 || h <= 20) return;

            decimal maxVal = Math.Max(1_000m, currentData.HourlyRevenue.Max() * 1.12m);
            decimal[] ticks = { 0m, maxVal * 0.25m, maxVal * 0.5m, maxVal * 0.75m, maxVal };

            using var gridPen = new Pen(Color.FromArgb(240, 236, 232), 1);
            using var axisFont = new Font("Segoe UI", 7.5F);
            using var axisBrush = new SolidBrush(TextMuted);
            var rightAlign = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            foreach (var t in ticks)
            {
                float y = padTop + h - (float)(t / maxVal) * h;
                g.DrawLine(gridPen, padLeft, y, padLeft + w, y);
                string label = t == 0 ? "0" : (t >= 1_000_000m ? $"{t / 1_000_000m:0.#}M" : $"{t / 1000m:0}k");
                g.DrawString(label, axisFont, axisBrush, new RectangleF(0, y - 8, padLeft - 6, 16), rightAlign);
            }

            int n = currentData.HourlyRevenue.Length;
            float slotW = (float)w / n;
            float barW = Math.Max(12f, slotW * 0.58f);
            decimal peakThreshold = currentData.HourlyRevenue.Max() * 0.65m;

            using var peakFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            var centerFmt = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < n; i++)
            {
                decimal val = currentData.HourlyRevenue[i];
                float barH = (float)(val / maxVal) * h;
                float x = padLeft + i * slotW + (slotW - barW) / 2f;
                float y = padTop + h - barH;

                bool isPeak = val > 0 && val >= peakThreshold;
                Color barColor = i == hoveredBarIndex
                    ? Color.FromArgb(180, 115, 70)
                    : (isPeak ? BrownPeak : BrownDark);

                if (val > 0)
                {
                    using var path = RoundedTopRect(new RectangleF(x, y, barW, Math.Max(2f, barH)), 4f);
                    using var barBrush = new SolidBrush(barColor);
                    g.FillPath(barBrush, path);
                }

                if (isPeak)
                {
                    string valText = val >= 1_000_000m ? $"{val / 1_000_000m:0.##}M" : $"{val / 1000m:0}k";
                    using var lblBrush = new SolidBrush(BrownPeak);
                    g.DrawString(valText, peakFont, lblBrush, x + barW / 2f, y - 16, centerFmt);
                }

                if (slotW >= 30 || i % 2 == 0) g.DrawString(hourLabels[i], axisFont, isPeak ? new SolidBrush(BrownPeak) : axisBrush,
                    x + barW / 2f, padTop + h + 6, centerFmt);
            }
        }

        private void PnlHourlyChart_MouseMove(object? sender, MouseEventArgs e)
        {
            if (currentData == null) return;
            int padLeft = 44, padRight = 14;
            int w = pnlHourlyChart.Width - padLeft - padRight;
            int n = currentData.HourlyRevenue.Length;
            float slotW = (float)w / n;
            int idx = (int)((e.X - padLeft) / slotW);
            if (idx < 0 || idx >= n || e.X < padLeft) idx = -1;

            if (idx != hoveredBarIndex)
            {
                hoveredBarIndex = idx;
                pnlHourlyChart.Invalidate();
                if (idx >= 0)
                    chartToolTip.Show($"{hourLabels[idx]}: {currentData.HourlyRevenue[idx]:N0} đ", pnlHourlyChart, e.X + 10, e.Y - 22);
                else
                    chartToolTip.Hide(pnlHourlyChart);
            }
        }

        // ─── Custom Paint: Donut Chart ────────────────────────────────────────
        private void PnlDonutChart_Paint(object? sender, PaintEventArgs e)
        {
            if (currentData == null || currentData.Payments.Length == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(pnlDonutChart.Width, pnlDonutChart.Height) - 12;
            if (size <= 40) return;
            var rect = new Rectangle((pnlDonutChart.Width - size) / 2, (pnlDonutChart.Height - size) / 2, size, size);

            float startAngle = -90f;
            float thickness = size * 0.18f;

            foreach (var p in currentData.Payments)
            {
                float sweep = (float)(p.Pct / 100.0 * 360.0);
                using var pen = new Pen(p.Color, thickness);
                var arcRect = new RectangleF(rect.X + thickness / 2f, rect.Y + thickness / 2f,
                    rect.Width - thickness, rect.Height - thickness);
                g.DrawArc(pen, arcRect, startAngle, sweep - 1.5f);
                startAngle += sweep;
            }

            using var centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            string mainVal = currentData.NetRevenue >= 1_000_000m
                ? $"{currentData.NetRevenue / 1_000_000m:0.##}M"
                : $"{currentData.NetRevenue / 1000m:0}K";
            using var valFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 7F, FontStyle.Bold);
            using var valBrush = new SolidBrush(TextDark);
            using var subBrush = new SolidBrush(TextMuted);

            g.DrawString(mainVal, valFont, valBrush, new RectangleF(rect.X, rect.Y - 8, rect.Width, rect.Height), centerFmt);
            g.DrawString("THỰC THU", subFont, subBrush, new RectangleF(rect.X, rect.Y + 12, rect.Width, rect.Height), centerFmt);
        }

        // ─── Custom Paint: Top 5 Rank & Share Badges ──────────────────────────
        private void DgvTop5_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var colName = dgvTop5.Columns[e.ColumnIndex].Name;

            if (colName == "colHang")
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                var g = e.Graphics!;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int rank = e.RowIndex + 1;
                int d = 22;
                var circle = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - d) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - d) / 2, d, d);
                using var bg = new SolidBrush(rank == 1 ? BrownDark : Color.FromArgb(245, 240, 235));
                using var fg = new SolidBrush(rank == 1 ? Color.White : TextMuted);
                g.FillEllipse(bg, circle);
                using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(rank.ToString(), new Font("Segoe UI", 8.5F, FontStyle.Bold), fg, circle, fmt);
                e.Handled = true;
            }
            else if (colName == "colTyTrong")
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                var g = e.Graphics!;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool isTop = e.RowIndex == 0;
                var pill = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 7, e.CellBounds.Width - 16, e.CellBounds.Height - 14);
                using var bg = new SolidBrush(isTop ? Color.FromArgb(220, 252, 231) : Color.FromArgb(245, 242, 238));
                using var fg = new SolidBrush(isTop ? Color.FromArgb(21, 128, 61) : TextDark);
                g.FillRectangle(bg, pill);
                using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(e.FormattedValue?.ToString() ?? "", new Font("Segoe UI", 8F, FontStyle.Bold), fg, pill, fmt);
                e.Handled = true;
            }
        }

        private static GraphicsPath RoundedTopRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2;
            if (bounds.Height < d) d = bounds.Height;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
