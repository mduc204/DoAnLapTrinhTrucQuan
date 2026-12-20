using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls.Staff
{
    public partial class ucMySchedule : UserControl
    {
        private readonly DateTime sampleWeekStart;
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
            pnlHeader.Resize += (_, _) =>
            {
                btnNhap.SetBounds(pnlHeader.ClientSize.Width - 136, 4, 120, 36);
                label47.Left = btnNhap.Left - label47.Width - 8;
            };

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

            sampleWeekStart = GetWeekStart(DateTime.Today);
            displayedWeekStart = sampleWeekStart;
            btnTuantruoc.Click += (_, _) => ChangeDisplayedWeek(-1);
            btnTuansau.Click += (_, _) => ChangeDisplayedWeek(1);
            label1.Click += (_, _) => ShowCurrentWeek();
            label1.Cursor = Cursors.Hand;
            label47.Paint += Label47_Paint;
            foreach (var control in new Control[] { label47, btnNhap, btnTuantruoc, btnTuansau, label1 })
            {
                SetRoundedCorners(control, control == label47 ? 18 : 8);
            }
            RefreshWeekDisplay();
        }

        private void CreateSummaryCards()
        {
            var todayCard = CreateSummaryCard(140);
            AddCardLabel(todayCard, $"Ca hôm nay - {GetVietnameseDay(DateTime.Today.DayOfWeek)}, {DateTime.Today:dd/MM}", 14, 12, 9F, FontStyle.Regular, UIHelper.TextMuted, 290, 22);
            AddCardLabel(todayCard, "Ca chiều", 14, 36, 17F, FontStyle.Bold, UIHelper.TextMain, 290, 38);
            AddCardLabel(todayCard, "12:00 - 17:00", 14, 78, 10F, FontStyle.Regular, UIHelper.TextMain, 290, 20);
            AddCardLabel(todayCard, "Nghỉ giữa ca: 14:30 - 15:00", 14, 102, 9F, FontStyle.Regular, UIHelper.TextMuted, 290, 20);

            var weekCard = CreateSummaryCard(105);
            AddCardLabel(weekCard, "Tổng kết tuần", 14, 12, 9F, FontStyle.Regular, UIHelper.TextMuted, 290, 20);
            AddCardLabel(weekCard, "5", 14, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 90, 28);
            AddCardLabel(weekCard, "22,5", 120, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 95, 28);
            AddCardLabel(weekCard, "2", 226, 40, 13F, FontStyle.Bold, UIHelper.TextMain, 90, 28);
            AddCardLabel(weekCard, "ca", 14, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 90, 18);
            AddCardLabel(weekCard, "giờ", 120, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 95, 18);
            AddCardLabel(weekCard, "ngày nghỉ", 226, 69, 8F, FontStyle.Regular, UIHelper.TextMuted, 100, 18);

            var breakCard = CreateSummaryCard(170);
            AddCardLabel(breakCard, "Giờ nghỉ giữa ca (30 phút)", 14, 12, 9F, FontStyle.Regular, UIHelper.TextMuted, 300, 22);
            AddCardLabel(breakCard, "Ca sáng", 14, 43, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
            AddCardLabel(breakCard, "09:30 - 10:00", 150, 43, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca chiều", 14, 69, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
            AddCardLabel(breakCard, "14:30 - 15:00", 150, 69, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Ca tối", 14, 95, 9F, FontStyle.Regular, UIHelper.TextMain, 120, 20);
            AddCardLabel(breakCard, "19:30 - 20:00", 150, 95, 9F, FontStyle.Bold, UIHelper.TextMain, 145, 20);
            AddCardLabel(breakCard, "Phân sọc trắng trên lịch là giờ nghỉ.", 14, 129, 8F, FontStyle.Regular, UIHelper.TextMuted, 300, 24);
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

        private static void AddCardLabel(Panel card, string text, int x, int y, float fontSize, FontStyle fontStyle, Color color, int width, int height)
        {
            card.Controls.Add(new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", fontSize, fontStyle),
                ForeColor = color,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Text = text
            });
        }

        private void Label47_Paint(object? sender, PaintEventArgs e)
        {
            const int dotSize = 10;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(UIHelper.BadgeGreenText);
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
                dateLabels[day].Text = displayedWeekStart.AddDays(day).ToString("dd/MM", CultureInfo.InvariantCulture);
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

        private void RefreshWeekDisplay()
        {
            UpdateWeekLabels();

            var showSampleSchedule = displayedWeekStart == sampleWeekStart;
            foreach (Control control in tlpLich.Controls)
            {
                if (control is Panel && tlpLich.GetColumn(control) > 0 && tlpLich.GetRow(control) > 0)
                {
                    control.Visible = showSampleSchedule;
                }
            }
        }
    }
}
