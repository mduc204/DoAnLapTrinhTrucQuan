using DoAnLapTrinhTrucQuan.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Models.Staff;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Staff
{
    public partial class ucMySchedule : UserControl
    {
        private readonly MyScheduleBLL schedule = new();
        private readonly LinkLabel nearest = new() { Text = "Xem tuần có ca gần nhất", AutoSize = true };
        private readonly ToolTip details = new();
        private readonly Label[,] cells = new Label[7, 3];
        private List<PersonalShift> week = new();
        private Label todayTitle, todayText, count, hours, daysOff;
        private DateTime displayedWeekStart;
        private readonly Panel summaryPanel;
        private readonly FlowLayoutPanel summaryStack;
        private readonly List<Panel> summaryCards = new();

        public ucMySchedule()
        {
            InitializeComponent();
            BackColor = pnlToolbar.BackColor = pnlHeader.BackColor = UIHelper.BgMain;
            lHeader.Font = UIHelper.FontTitleLarge;
            lHeader.ForeColor = UIHelper.TextMain;
            SalesStyle.ActionButton(btnTuantruoc);
            SalesStyle.ActionButton(btnTuansau);
            SalesStyle.ActionButton(btnNhap, true);
            btnNhap.EnabledChanged += (_, _) =>
            {
                btnNhap.NormalBackColor = btnNhap.Enabled ? UIHelper.PrimaryCoffee : UIHelper.BadgeGrayBg;
                btnNhap.ForeColor = btnNhap.Enabled ? Color.White : UIHelper.TextMuted;
            };
            btnTuantruoc.Text = "Tuần trước";
            btnTuansau.Text = "Tuần sau";
            lHeader.Text = "Lịch làm của tôi";

            summaryPanel = new Panel
            {
                BackColor = UIHelper.BgMain
            };
            summaryStack = new FlowLayoutPanel
            {
                BackColor = UIHelper.BgMain,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(0),
                WrapContents = false
            };
            summaryPanel.Controls.Add(summaryStack);
            CreateSummaryCards();
            Controls.Add(summaryPanel);

            pnlCard.Dock = DockStyle.None;
            pnlCard.Padding = new Padding(16);
            summaryStack.AutoScroll = true;
            nearest.LinkColor = UIHelper.TextMain;
            summaryStack.Controls.Add(nearest);
            nearest.LinkClicked += (_, _) => GoToNearestWeek();
            var history = new RoundedButton { Text = "Yêu cầu đổi ca của tôi" };
            pnlToolbar.Controls.Add(history);
            SalesStyle.ActionButton(history);
            pnlToolbar.Controls.Add(btnNhap);
            label47.Width = LogicalToDeviceUnits(152);
            ScheduleStyle.WeekToolbar(pnlToolbar, lHeader, history, btnNhap, flowLayoutPanel1, lblTuan, label1, label47);
            Resize += (_, _) => LayoutScheduleAndSummary();
            LayoutScheduleAndSummary();
            history.Click += (_, _) =>
            {
                using var requests = new dlgShiftRequests(false);
                requests.ShowDialog(this);
                RefreshWeekDisplay();
            };
            btnNhap.Click += (_, _) =>
            {
                try { RequestChange(); }
                catch (SqlException ex) { MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không tải được ca"); }
            };
            Disposed += (_, _) => details.Dispose();
            SetupGrid();
            displayedWeekStart = GetWeekStart(DateTime.Today);
            btnTuantruoc.Click += (_, _) => ChangeDisplayedWeek(-1);
            btnTuansau.Click += (_, _) => ChangeDisplayedWeek(1);
            label1.Click += (_, _) => ShowCurrentWeek();
            label1.Cursor = Cursors.Hand;
            label47.Font = UIHelper.FontBold;
            label47.Paint += Label47_Paint;
            foreach (var control in new Control[] { label47, btnNhap, btnTuantruoc, btnTuansau, label1 })
            {
                SetRoundedCorners(control, control == label47 ? 18 : 8);
            }
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) RefreshWeekDisplay();
        }

        private void CreateSummaryCards()
        {
            var todayCard = CreateSummaryCard(140);
            todayTitle = AddCardLabel(todayCard, "", 14, 10, 9F, FontStyle.Regular, UIHelper.TextMuted, 265, 22);
            todayText = AddCardLabel(todayCard, "", 14, 38, 10F, FontStyle.Bold, UIHelper.TextMain, 265, 99);

            var weekCard = CreateSummaryCard(105);
            AddCardLabel(weekCard, "Tổng kết tuần", 14, 12, 9F, FontStyle.Regular, UIHelper.TextMuted, 290, 20);
            count = AddCardLabel(weekCard, "", 14, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 90, 28);
            hours = AddCardLabel(weekCard, "", 104, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 95, 28);
            daysOff = AddCardLabel(weekCard, "", 194, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 90, 28);
            AddCardLabel(weekCard, "ca", 14, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 90, 18);
            AddCardLabel(weekCard, "giờ", 104, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 95, 18);
            AddCardLabel(weekCard, "ngày nghỉ", 194, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 100, 18);

            var breakCard = CreateSummaryCard(170);
            AddCardLabel(breakCard, "Giờ nghỉ giữa ca (30 phút)", 14, 12, 9F, FontStyle.Regular, UIHelper.TextMuted, 300, 22);
            AddCardLabel(breakCard, "Ca sáng", 14, 43, 9F, FontStyle.Regular, UIHelper.TextMain, 96, 20);
            AddCardLabel(breakCard, "09:30 - 10:00", 125, 43, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca chiều", 14, 69, 9F, FontStyle.Regular, UIHelper.TextMain, 96, 20);
            AddCardLabel(breakCard, "14:30 - 15:00", 125, 69, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca tối", 14, 95, 9F, FontStyle.Regular, UIHelper.TextMain, 96, 20);
            AddCardLabel(breakCard, "19:30 - 20:00", 125, 95, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Tổng giờ đã trừ thời gian nghỉ.", 14, 129, 8F, FontStyle.Regular, UIHelper.TextMuted, 300, 24);
        }

        private Panel CreateSummaryCard(int height)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Height = height,
                Margin = new Padding(0, 0, 0, 12),
                Width = 320
            };
            summaryStack.Controls.Add(card);
            summaryCards.Add(card);
            return card;
        }

        private static Label AddCardLabel(Panel card, string text, int x, int y, float fontSize, FontStyle fontStyle, Color color, int width, int height)
        {
            var label = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", fontSize, fontStyle),
                ForeColor = color,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Text = text
            };
            card.Controls.Add(label);
            return label;
        }

        private void Label47_Paint(object? sender, PaintEventArgs e)
        {
            const int dotSize = 10;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(label47.ForeColor);
            e.Graphics.FillEllipse(brush, 16, (label47.Height - dotSize) / 2, dotSize, dotSize);
        }

        private static void SetRoundedCorners(Control control, int radius)
        {
            void UpdateRegion(object? sender, EventArgs e)
            {
                if (control.Width <= 0 || control.Height <= 0)
                {
                    return;
                }

                var diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
                using var path = new GraphicsPath();
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(control.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(control.Width - diameter, control.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, control.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                var oldRegion = control.Region;
                control.Region = new Region(path);
                oldRegion?.Dispose();
            }

            control.Resize += UpdateRegion;
            UpdateRegion(control, EventArgs.Empty);
        }

        private void LayoutScheduleAndSummary()
        {
            int inset = LogicalToDeviceUnits(16);
            int gap = LogicalToDeviceUnits(12);
            int top = pnlHeader.Bottom;
            int height = Math.Max(0, ClientSize.Height - top - inset);
            int summaryWidth = Math.Clamp(ClientSize.Width / 4, LogicalToDeviceUnits(288), LogicalToDeviceUnits(360));
            int leftWidth = Math.Max(0, ClientSize.Width - 2 * inset - gap - summaryWidth);
            pnlCard.SetBounds(inset, top, leftWidth, height);
            summaryPanel.SetBounds(pnlCard.Right + gap, top, summaryWidth, height);
            foreach (var card in summaryCards)
                card.Width = summaryStack.ClientSize.Width;
        }

        private static DateTime GetWeekStart(DateTime date)
        {
            var daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }

        private static string GetVietnameseDay(DayOfWeek day) => day switch
        {
            DayOfWeek.Monday => "T2",
            DayOfWeek.Tuesday => "T3",
            DayOfWeek.Wednesday => "T4",
            DayOfWeek.Thursday => "T5",
            DayOfWeek.Friday => "T6",
            DayOfWeek.Saturday => "T7",
            _ => "CN"
        };

        private void UpdateWeekLabels()
        {
            var weekEnd = displayedWeekStart.AddDays(6);
            var weekNumber = ISOWeek.GetWeekOfYear(displayedWeekStart);
            lblTuan.Text = $"Tuần {weekNumber}: {displayedWeekStart:dd/MM/yyyy} - {weekEnd:dd/MM/yyyy}";

            var dateLabels = new[] { label19, label21, label23, label25, label27, label29, label31 };
            for (var day = 0; day < dateLabels.Length; day++)
            {
                ScheduleStyle.DateHeader(dateLabels[day], displayedWeekStart.AddDays(day));
            }
        }

        private void ChangeDisplayedWeek(int weekOffset)
        {
            displayedWeekStart = displayedWeekStart.AddDays(weekOffset * 7);
            RefreshWeekDisplay();
        }

        private void ShowCurrentWeek()
        {
            displayedWeekStart = GetWeekStart(DateTime.Today);
            RefreshWeekDisplay();
        }

        private void SetupGrid()
        {
            tlpLich.SuspendLayout();
            foreach (var item in tlpLich.Controls.Cast<Control>().ToArray())
                if (tlpLich.GetColumn(item) > 0 && tlpLich.GetRow(item) > 0)
                    item.Dispose();

            for (int day = 0; day < 7; day++)
            for (int slot = 0; slot < 3; slot++)
            {
                var style = ScheduleStyle.Shift(slot);
                var cell = new Label
                {
                    Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(5),
                    ForeColor = style.Text, BackColor = style.Background, Font = UIHelper.FontRegular,
                    UseMnemonic = false, Cursor = Cursors.Hand, Visible = false
                };
                var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(4),
                    AutoScroll = true, Visible = false, BackColor = style.Background, Cursor = Cursors.Hand };
                panel.Controls.Add(cell);
                SetRoundedCorners(panel, 8);
                panel.Click += (_, _) => MessageBox.Show(this, cell.Text, "Chi tiết ca làm");
                cell.Click += (_, _) => MessageBox.Show(this, cell.Text, "Chi tiết ca làm");
                cells[day, slot] = cell;
                tlpLich.Controls.Add(panel, day + 1, slot + 1);
            }
            tlpLich.ResumeLayout();
        }

        internal void RefreshWeekDisplay()
        {
            UpdateWeekLabels();
            foreach (Label cell in cells) cell.Parent!.Visible = false;
            week.Clear();
            btnNhap.Enabled = false;
            nearest.Visible = false;
            todayTitle.Text = $"Ca hôm nay · {GetVietnameseDay(DateTime.Today.DayOfWeek)}, {DateTime.Today:dd/MM}";
            todayText.Text = count.Text = hours.Text = daysOff.Text = "—";
            label47.BackColor = UIHelper.BadgeGrayBg;
            label47.ForeColor = UIHelper.BadgeGrayText;
            try
            {
                var data = schedule.Load(displayedWeekStart);
                week = data.Week;
                todayText.Text = data.Today.Count == 0 ? "Hôm nay không có ca" :
                    string.Join(Environment.NewLine, data.Today.Select(s => $"{s.Title}   {s.Hours}"));
                var summary = MyScheduleBLL.Summary(week);
                count.Text = summary.Count.ToString();
                hours.Text = summary.Hours.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"));
                daysOff.Text = summary.DaysOff.ToString();
                nearest.Visible = summary.Count == 0;
                label47.Text = summary.Count > 0 ? "   Đã xếp ca" : week.Count > 0 ? "   Vắng mặt" : "   Chưa có ca";
                if (summary.Count > 0)
                {
                    label47.BackColor = UIHelper.BadgeGreenBg;
                    label47.ForeColor = UIHelper.BadgeGreenText;
                }
                btnNhap.Enabled = week.Any(s => s.CanRequest);
                details.SetToolTip(btnNhap, "Chỉ xin đổi ca chưa bắt đầu và chưa có yêu cầu chờ duyệt.");
                foreach (var shift in week)
                {
                    int row = shift.Slot;
                    if (row < 0 || row >= cells.GetLength(1)) continue;
                    var cell = cells[(shift.Date - displayedWeekStart).Days, row];
                    string status = shift.Status switch
                    {
                        "Absent" => "Vắng mặt",
                        "Completed" => "Đã hoàn thành",
                        _ => shift.Pending ? "Chờ đổi ca" : "Đã xếp ca"
                    };
                    cell.Text = $"{shift.Title}\n{shift.Hours}\n{status}\n\n{shift.Team}";
                    details.SetToolTip(cell, cell.Text);
                    cell.Visible = true;
                    cell.Parent!.Visible = true;
                    ((Panel)cell.Parent).AutoScrollPosition = Point.Empty;
                }
            }
            catch (SqlException ex)
            {
                label47.Text = "   Lỗi tải lịch";
                MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể tải lịch làm");
            }
        }

        private void GoToNearestWeek()
        {
            try
            {
                if (schedule.NearestDate() is not DateTime date)
                {
                    MessageBox.Show(this, "Bạn chưa được xếp ca nào.", "Lịch làm");
                    return;
                }
                displayedWeekStart = GetWeekStart(date);
                RefreshWeekDisplay();
            }
            catch (SqlException ex) { MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể tìm lịch"); }
        }

        private void RequestChange()
        {
            var options = week.Where(s => s.CanRequest).ToList();
            if (options.Count == 0) { RefreshWeekDisplay(); return; }
            using var dialog = new Form
            {
                Text = "Xin đổi ca", ClientSize = new Size(460, 392), StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false,
                BackColor = UIHelper.BgMain, Font = Font
            };
            var service = new ShiftRequestBLL();
            var sourceLabel = new Label { Text = "Ca hiện tại", AutoSize = true, Location = new Point(16, 12) };
            var shifts = new ComboBox { Bounds = new Rectangle(16, 40, 428, 32),
                DropDownStyle = ComboBoxStyle.DropDownList, DataSource = options };
            var targetLabel = new Label { Text = "Ngày và ca muốn chuyển sang", AutoSize = true, Location = new Point(16, 86) };
            var date = new DateTimePicker { Bounds = new Rectangle(16, 116, 154, 32),
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", MinDate = DateTime.Today };
            var target = new ComboBox { Bounds = new Rectangle(180, 116, 264, 32),
                DropDownStyle = ComboBoxStyle.DropDownList, DataSource = service.Shifts() };
            void SelectDate()
            {
                if (shifts.SelectedItem is PersonalShift source) date.Value = source.Date;
            }
            SelectDate();
            shifts.SelectedIndexChanged += (_, _) => SelectDate();
            var reason = new TextBox { Bounds = new Rectangle(16, 170, 428, 144), Multiline = true,
                MaxLength = 500, PlaceholderText = "Nhập lý do đổi ca…" };
            var submit = new RoundedButton { Text = "Gửi yêu cầu", Enabled = false };
            SalesStyle.ActionButton(submit, true);
            submit.SetBounds(284, 334, 160, 40);
            reason.TextChanged += (_, _) => submit.Enabled = !string.IsNullOrWhiteSpace(reason.Text);
            submit.Click += (_, _) =>
            {
                try
                {
                    if (shifts.SelectedItem is not PersonalShift shift) return;
                    if (target.SelectedItem is not TargetShift choice) return;
                    if (date.Value.Date + choice.Start <= DateTime.Now ||
                        date.Value.Date == shift.Date && choice.Start == shift.Start)
                    {
                        MessageBox.Show(dialog, "Chọn ca khác chưa bắt đầu.");
                        return;
                    }
                    bool saved = service.Submit(shift, date.Value.Date, choice, reason.Text);
                    MessageBox.Show(dialog, saved ? "Đã lưu yêu cầu chờ duyệt. Lịch hiện tại vẫn giữ nguyên."
                        : "Ca đã trùng lịch, không còn hợp lệ hoặc đang chờ duyệt.", "Xin đổi ca");
                    if (saved) dialog.DialogResult = DialogResult.OK;
                }
                catch (SqlException ex) { MessageBox.Show(dialog, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể lưu yêu cầu"); }
            };
            dialog.Controls.AddRange([sourceLabel, shifts, targetLabel, date, target, reason, submit]);
            if (dialog.ShowDialog(this) == DialogResult.OK) RefreshWeekDisplay();
        }
    }
}
