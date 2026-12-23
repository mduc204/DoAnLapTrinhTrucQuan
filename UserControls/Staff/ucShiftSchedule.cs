using System;
using System.Collections.Generic;
using System.ComponentModel;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Models.Staff;
using DoAnLapTrinhTrucQuan.Forms;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucShiftSchedule : UserControl
    {
        private readonly ShiftScheduleBLL schedule = new();
        private readonly Label[,] cells = new Label[7, 3];
        private List<ScheduleSlot> shifts = new();
        private DateTime displayedWeekStart;

        public ucShiftSchedule()
        {
            InitializeComponent();
            pnlToolbar.Controls.Add(lHeader);
            // Lịch được lưu trực tiếp vào ShiftAssignment.
            btnXuatexcelnhanvien.Visible = btnNhap.Visible = false;
            pnlToolbar.Controls.Add(btnCongbo);
            SalesStyle.ActionButton(btnCongbo, true);
            btnCongbo.Image = null;
            btnCongbo.Text = "Tải lại lịch";
            btnCongbo.TextAlign = ContentAlignment.MiddleCenter;
            pnlToolbar.Controls.Add(btnSaochep);
            SalesStyle.ActionButton(btnSaochep);
            btnSaochep.Text = "Yêu cầu đổi ca";
            btnSaochep.TextAlign = ContentAlignment.MiddleCenter;
            btnSaochep.Image = null;
            btnSaochep.Visible = schedule.CanManage;
            btnSaochep.Click += (_, _) =>
            {
                if (!schedule.CanManage) return;
                using var requests = new dlgShiftRequests(true);
                requests.ShowDialog(this);
                RefreshWeekDisplay();
            };
            btnCongbo.Click += (_, _) => RefreshWeekDisplay();
            BackColor = pnlToolbar.BackColor = pnlHeader.BackColor = UIHelper.BgMain;
            lHeader.Font = UIHelper.FontTitleLarge;
            lHeader.ForeColor = UIHelper.TextMain;
            Padding = new Padding(0, 0, 0, LogicalToDeviceUnits(16));
            pnlCard.Padding = new Padding(16);
            SalesStyle.ActionButton(btnTuantruoc);
            SalesStyle.ActionButton(btnTuansau);
            btnTuantruoc.Text = "Tuần trước";
            btnTuansau.Text = "Tuần sau";
            label47.Text = "Bấm ngày hoặc ca để xếp lịch";
            label47.Width = LogicalToDeviceUnits(288);
            label47.BackColor = UIHelper.HeaderBg;
            ScheduleStyle.WeekToolbar(pnlToolbar, lHeader, btnSaochep, btnCongbo, flowLayoutPanel1, lblTuan, label1, label47);
            displayedWeekStart = GetWeekStart(DateTime.Today);
            SetupGrid();
            ConfigureTimeLabels();
            ApplyRoundedCorners();
            btnTuantruoc.Click += (_, _) => ChangeDisplayedWeek(-1);
            btnTuansau.Click += (_, _) => ChangeDisplayedWeek(1);
            label1.Click += (_, _) => ShowCurrentWeek();
            label1.Cursor = Cursors.Hand;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) RefreshWeekDisplay();
        }

        private static DateTime GetWeekStart(DateTime date)
        {
            var daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }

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
            foreach (var control in tlpLich.Controls.Cast<Control>().ToArray())
                if (tlpLich.GetColumn(control) > 0 && tlpLich.GetRow(control) > 0)
                    control.Dispose();

            for (int day = 0; day < 7; day++)
            {
                int offset = day;
                var header = tlpLich.GetControlFromPosition(day + 1, 0)!;
                header.Cursor = Cursors.Hand;
                header.Click += (_, _) => EditDay(offset, -1);
                foreach (Control child in header.Controls)
                    child.Click += (_, _) => EditDay(offset, -1);

                for (int slot = 0; slot < 3; slot++)
                {
                    int index = slot;
                    var panel = new Panel
                    {
                        Dock = DockStyle.Fill, Margin = new Padding(4),
                        AutoScroll = true, Cursor = Cursors.Hand
                    };
                    var cell = new Label
                    {
                        Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(5),
                        UseMnemonic = false, Font = UIHelper.FontRegular
                    };
                    panel.Click += (_, _) => EditDay(offset, index);
                    cell.Click += (_, _) => EditDay(offset, index);
                    cells[day, slot] = cell;
                    panel.Controls.Add(cell);
                    tlpLich.Controls.Add(panel, day + 1, slot + 1);
                }
            }
            tlpLich.ResumeLayout();
        }

        internal void RefreshWeekDisplay()
        {
            UpdateWeekLabels();
            shifts.Clear();
            foreach (Label cell in cells) cell.Text = "";
            tlpLich.Enabled = false;
            if (!schedule.CanManage)
            {
                label47.Text = "Chỉ quản lý được xếp lịch";
                return;
            }
            try
            {
                var week = schedule.GetWeek(displayedWeekStart);
                shifts = week.DistinctBy(s => s.ShiftId).ToList();
                if (shifts.Count != 3)
                {
                    shifts.Clear();
                    label47.Text = "Cần đủ 3 ca sáng, chiều, tối";
                    return;
                }
                for (int day = 0; day < 7; day++)
                {
                    var date = displayedWeekStart.AddDays(day);
                    for (int slot = 0; slot < shifts.Count; slot++)
                    {
                        var shift = shifts[slot];
                        var style = ScheduleStyle.Shift(slot);
                        var names = week.Where(s => s.ShiftId == shift.ShiftId && s.Date?.Date == date)
                            .Select(s => $"{s.EmployeeName} – {s.RoleName ?? "Chưa rõ vai trò"}").ToList();
                        var cell = cells[day, slot];
                        cell.BackColor = names.Count == 0 ? Color.White : style.Background;
                        cell.ForeColor = names.Count == 0 ? UIHelper.TextMuted : style.Text;
                        var panel = (Panel)cell.Parent!;
                        panel.BackColor = cell.BackColor;
                        panel.AutoScrollPosition = Point.Empty;
                        string team = names.Count == 0 ? "+ Thêm nhân viên" :
                            string.Join(Environment.NewLine, names);
                        cell.Text = $"Ca {shift.Name.ToLowerInvariant()} · {names.Count} NV\n" +
                            $@"{shift.Start:hh\:mm} - {shift.End:hh\:mm}" + Environment.NewLine + team;
                    }
                }
                label47.Text = "Bấm ngày hoặc ca để xếp lịch";
                tlpLich.Enabled = true;
            }
            catch (SqlException ex)
            {
                label47.Text = "Không tải được lịch";
                MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Xếp lịch");
            }
        }

        private void EditDay(int offset, int focus)
        {
            if (!schedule.CanManage || shifts.Count == 0) return;
            var date = displayedWeekStart.AddDays(offset);
            try
            {
                using var dialog = new dlgShiftDay(date, shifts, schedule.GetDay(date), focus);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                schedule.Save(date, dialog.Changes);
            }
            catch (SqlException ex)
            {
                string message = ex.Number switch
                {
                    2601 or 2627 => "Ca đã được xếp cho nhân viên. Hãy kiểm tra lại lịch.",
                    547 => "Có ca đang liên kết với dữ liệu khác, chẳng hạn yêu cầu đổi ca. Không thể gỡ ca này.",
                    _ => DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex)
                };
                MessageBox.Show(this, message, "Không thể cập nhật lịch");
            }
            catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), "Không thể cập nhật lịch");
            }
            RefreshWeekDisplay();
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
            SetRoundedCorners(label1, 8);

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
