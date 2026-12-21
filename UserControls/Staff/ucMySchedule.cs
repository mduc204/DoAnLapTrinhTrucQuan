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
            lHeader.Location = new Point(16, 20);
            pnlCard.Padding = new Padding(16);
            SalesStyle.ActionButton(btnTuantruoc);
            SalesStyle.ActionButton(btnTuansau);
            SalesStyle.ActionButton(btnNhap);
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
            Resize += (_, _) => LayoutScheduleAndSummary();
            LayoutScheduleAndSummary();

            ScheduleStyle.WeekToolbar(lblTuan, label1);
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.BackColor = UIHelper.BgMain;
            btnTuantruoc.Width = btnTuansau.Width = 125;
            flowLayoutPanel1.Width = 750;
            summaryStack.AutoScroll = true;
            nearest.LinkColor = UIHelper.TextMain;
            summaryStack.Controls.Add(nearest);
            nearest.LinkClicked += (_, _) => GoToNearestWeek();
            var history = new RoundedButton { Text = "Yêu cầu đổi ca của tôi" };
            pnlToolbar.Controls.Add(history);
            SalesStyle.ActionButton(history);
            history.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            history.SetBounds(pnlToolbar.Width - 250, 20, 232, 40);
            history.Click += (_, _) =>
            {
                using var requests = new dlgShiftRequests(false);
                requests.ShowDialog(this);
                RefreshWeekDisplay();
            };
            btnNhap.Click += (_, _) =>
            {
                try { RequestChange(); }
                catch (SqlException ex) { MessageBox.Show(this, ex.Message, "Không tải được ca"); }
            };
            Disposed += (_, _) => details.Dispose();
            SetupGrid();
            displayedWeekStart = GetWeekStart(DateTime.Today);
            btnTuantruoc.Click += (_, _) => ChangeDisplayedWeek(-1);
            btnTuansau.Click += (_, _) => ChangeDisplayedWeek(1);
            label1.Click += (_, _) => ShowCurrentWeek();
            label1.Cursor = Cursors.Hand;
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
            AddCardLabel(breakCard, "Ca sáng", 14, 43, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
            AddCardLabel(breakCard, "09:30 - 10:00", 125, 43, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca chiều", 14, 69, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
            AddCardLabel(breakCard, "14:30 - 15:00", 125, 69, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca tối", 14, 95, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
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
            btnNhap.SetBounds(pnlHeader.Width - 140, 10, 124, 38);
            label47.Location = new Point(btnNhap.Left - label47.Width - 8, 11);
            var headerBottom = pnlToolbar.Height + pnlHeader.Height;
            var summaryWidth = Math.Min(360, Math.Max(280, (int)(ClientSize.Width * 0.25)));
            var gap = 12;
            var rightMargin = 16;
            var leftWidth = Math.Max(500, ClientSize.Width - summaryWidth - gap - rightMargin);

            pnlCard.Location = new Point(0, headerBottom);
            pnlCard.Size = new Size(leftWidth, Math.Max(0, ClientSize.Height - headerBottom));

            summaryPanel.Location = new Point(leftWidth + gap, headerBottom + 2);
            summaryPanel.Size = new Size(Math.Max(0, ClientSize.Width - summaryPanel.Left - rightMargin), Math.Max(0, ClientSize.Height - headerBottom - 2));

            foreach (var card in summaryCards)
            {
                card.Width = Math.Max(0, summaryPanel.ClientSize.Width - 8);
            }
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
                    Dock = DockStyle.Fill, Margin = new Padding(4), Padding = new Padding(5),
                    ForeColor = style.Text, BackColor = style.Background, AutoEllipsis = true,
                    UseMnemonic = false, Cursor = Cursors.Hand, Visible = false
                };
                cell.Click += (_, _) => MessageBox.Show(this, cell.Text, "Chi tiết ca làm");
                cells[day, slot] = cell;
                tlpLich.Controls.Add(cell, day + 1, slot + 1);
            }
            tlpLich.ResumeLayout();
        }

        internal void RefreshWeekDisplay()
        {
            UpdateWeekLabels();
            foreach (Label cell in cells) cell.Visible = false;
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
                nearest.Visible = week.Count == 0;
                label47.Text = week.Count == 0 ? "   Chưa có ca" : "   Đã xếp ca";
                if (week.Count > 0)
                {
                    label47.BackColor = UIHelper.BadgeGreenBg;
                    label47.ForeColor = UIHelper.BadgeGreenText;
                }
                btnNhap.Enabled = week.Any(s => s.CanRequest);
                details.SetToolTip(btnNhap, "Chỉ xin đổi ca chưa bắt đầu và chưa có yêu cầu chờ duyệt.");
                foreach (var shift in week)
                {
                    int row = shift.Start.Hours switch { < 12 => 0, < 17 => 1, _ => 2 };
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
                }
            }
            catch (SqlException ex)
            {
                label47.Text = "   Lỗi tải lịch";
                MessageBox.Show(this, ex.Message, "Không thể tải lịch làm");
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
            catch (SqlException ex) { MessageBox.Show(this, ex.Message, "Không thể tìm lịch"); }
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
                catch (SqlException ex) { MessageBox.Show(dialog, ex.Message, "Không thể lưu yêu cầu"); }
            };
            dialog.Controls.AddRange([sourceLabel, shifts, targetLabel, date, target, reason, submit]);
            if (dialog.ShowDialog(this) == DialogResult.OK) RefreshWeekDisplay();
        }
    }
}
