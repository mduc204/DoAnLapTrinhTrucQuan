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

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucShiftSchedule : UserControl
    {
        private readonly DateTime sampleWeekStart;
        private DateTime displayedWeekStart;

        public ucShiftSchedule()
        {
            InitializeComponent();
            pnlToolbar.Controls.Add(lHeader);
            pnlToolbar.Controls.Add(btnCongbo);
            pnlToolbar.Controls.Add(btnSaochep);
            pnlToolbar.Controls.Add(btnXuatexcelnhanvien);
            SalesStyle.ActionButton(btnCongbo, true);
            SalesStyle.ActionButton(btnSaochep);
            SalesStyle.ActionButton(btnXuatexcelnhanvien);
            pnlToolbar.Resize += (_, _) =>
            {
                int end = pnlToolbar.ClientSize.Width - 16;
                btnCongbo.SetBounds(end - 164, 20, 164, 36);
                btnXuatexcelnhanvien.SetBounds(end - 312, 20, 140, 36);
                btnSaochep.SetBounds(end - 512, 20, 192, 36);
            };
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
            label47.Paint += Label47_Paint;
            sampleWeekStart = GetWeekStart(DateTime.Today);
            displayedWeekStart = sampleWeekStart;
            ConfigureTimeLabels();
            ApplyRoundedCorners();
            btnTuantruoc.Click += (_, _) => ChangeDisplayedWeek(-1);
            btnTuansau.Click += (_, _) => ChangeDisplayedWeek(1);
            label1.Click += (_, _) => ShowCurrentWeek();
            label1.Cursor = Cursors.Hand;
            RefreshWeekDisplay();
        }

        private static DateTime GetWeekStart(DateTime date)
        {
            var daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }

        private void Label47_Paint(object? sender, PaintEventArgs e)
        {
            const int dotSize = 10;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(UIHelper.BadgeGreenText);
            e.Graphics.FillEllipse(brush, 22, (label47.Height - dotSize) / 2, dotSize, dotSize);
        }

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
                    control.Visible = showSampleSchedule;
            }
        }

        private void ConfigureTimeLabels()
        {
            SetUniformRowHeights(tableLayoutPanel1, 5);
            SetUniformRowHeights(tableLayoutPanel2, 5);
            SetUniformRowHeights(tableLayoutPanel3, 6);

            foreach (var label in new[] { label12, label13, label14, label15, label16, label17 })
            {
                label.AutoSize = false;
                label.Dock = DockStyle.Fill;
                label.TextAlign = ContentAlignment.MiddleRight;
            }
        }

        private static void SetUniformRowHeights(TableLayoutPanel table, int rowCount)
        {
            table.RowCount = rowCount;
            table.RowStyles.Clear();

            for (var row = 0; row < rowCount; row++)
            {
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rowCount));
            }
        }

        private void ApplyRoundedCorners()
        {
            foreach (var button in new[] { btnXuatexcelnhanvien, btnSaochep, btnCongbo, btnNhap })
            {
                SetRoundedCorners(button, 8);
            }

            SetRoundedCorners(label47, 18);

            foreach (Control control in tlpLich.Controls)
            {
                if (control is Panel panel)
                    SetRoundedCorners(panel, 8);
            }
        }

        private static void SetRoundedCorners(Control control, int radius)
        {
            void UpdateRegion(object? sender, EventArgs e)
            {
                if (control.Width <= 0 || control.Height <= 0)
                    return;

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
    }
}
