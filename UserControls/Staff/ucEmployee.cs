using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Forms;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucEmployee : UserControl
    {
        private readonly AccountBLL _accountBll = new();
        private readonly RoundedButton btnXoa = new() { Text = "Xóa" };
        private List<EmployeeAccount> employees = new();
        private readonly Label lblEmployeeStats = new() { AutoSize = true, Font = UIHelper.FontSmall, ForeColor = UIHelper.TextMuted };
        private bool refreshing;
        private EmployeeAccount? SelectedEmployee => dgvNhanvien.SelectedRows.Count == 0
            ? null : dgvNhanvien.SelectedRows[0].Tag as EmployeeAccount;

        private void LayoutEmployeePage()
        {
            int right = ClientSize.Width - 16;
            int detailWidth = Math.Max(LogicalToDeviceUnits(408), btnDatlaimatkhau.Right + pnlChinhsua.Padding.Right);
            int listWidth = Math.Max(320, right - detailWidth - 28);
            lbQuanlynhanvien.Location = new Point(16, 10);
            lblEmployeeStats.Location = new Point(19, 44);
            pnlSearchnhanvien.SetBounds(12, 68, right - 12, LogicalToDeviceUnits(48));
            btnXuatexcelnhanvien.SetBounds(right - 120, 20, 120, 36);
            btnThemnhanvien.SetBounds(right - 288, 20, 160, 36);
            int top = pnlSearchnhanvien.Bottom;
            int height = Math.Max(240, ClientSize.Height - top - 12);
            pnlDanhsachnhanvien.SetBounds(16, top, listWidth, height);
            pnlChinhsua.SetBounds(right - detailWidth, top, detailWidth, height);
            pnlTrong.Bounds = pnlChinhsua.Bounds;
        }

        public ucEmployee()
        {
            InitializeComponent();
            SetupStyles();
            InitializeEvents();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                LoadEmployee();
        }

        private void SetupStyles()
        {
            Controls.Add(lblEmployeeStats);
            Controls.Add(pnlSearchnhanvien);
            pnlSearchnhanvien.Dock = DockStyle.None;
            pnlSearchnhanvien.Padding = Padding.Empty;
            SalesStyle.FilterGrid(tlpFilter, 3);
            SalesStyle.Filter(cbVaitro, "Vai trò");
            SalesStyle.Filter(cbTrangthai, "Trạng thái");
            // Giữ hàng nút trong khung trên màn hình 768p.
            pnlHeaderchinhsua.Height = LogicalToDeviceUnits(60);
            picAvt.Top = (pnlHeaderchinhsua.Height - picAvt.Height) / 2;
            lbManvmain.Top = 4;
            LbTennvmain.Top = lbManvmain.Bottom;
            foreach (Control field in pnlChinhsua.Controls)
                if (field != pnlHeaderchinhsua) field.Top -= LogicalToDeviceUnits(16);
            pnlChinhsua.Controls.Add(btnXoa);
            SalesStyle.ActionButton(btnXoa);
            btnXoa.ForeColor = UIHelper.DangerRed;
            lbTaikhoanvabaomat.Visible = false;
            int offset = lbTendangnhap.Top - lbTaikhoanvabaomat.Top;
            lbTendangnhap.Top -= offset;
            tbUsername.Top = lbTendangnhap.Bottom + 2;
            btnDatlaimatkhau.Top = tbUsername.Bottom + 8;
            btnLuu.Top = btnDatlaimatkhau.Bottom + 8;
            btnLuu.Text = "Lưu";
            int gap = btnKhoa.Left - btnLuu.Right;
            int width = (btnHuy.Right - btnLuu.Left - 3 * gap) / 4;
            int x = btnLuu.Left;
            foreach (var button in new[] { btnLuu, btnKhoa, btnXoa, btnHuy })
            {
                button.SetBounds(x, btnLuu.Top, width, LogicalToDeviceUnits(36));
                x += width + gap;
            }
            dgvNhanvien.AllowUserToDeleteRows = false;
            BackColor = UIHelper.BgMain;
            lbQuanlynhanvien.Font = UIHelper.FontTitleLarge;
            lbQuanlynhanvien.ForeColor = UIHelper.TextMain;
            btnXuatexcelnhanvien.Text = "Xuất Excel";
            btnThemnhanvien.Text = "+ Thêm nhân viên";
            SalesStyle.ActionButton(btnThemnhanvien, true);
            SalesStyle.ActionButton(btnXuatexcelnhanvien);
            btnXuatexcelnhanvien.Click += BtnExportExcel_Click;
            SalesStyle.ActionButton(btnLuu, true);
            SalesStyle.ActionButton(btnHuy);
            SalesStyle.ActionButton(btnDatlaimatkhau);
            SalesStyle.ActionButton(btnKhoa);
            btnKhoa.ForeColor = UIHelper.DangerRed;
            pnlChinhsua.AutoScroll = true;
            Resize += (_, _) => LayoutEmployeePage();
            LayoutEmployeePage();
            UIHelper.StyleDataGridView(dgvNhanvien);
            dgvNhanvien.DefaultCellStyle.BackColor = Color.White;
            dgvNhanvien.DefaultCellStyle.SelectionBackColor = UIHelper.RowSelected;
            dgvNhanvien.DefaultCellStyle.SelectionForeColor = UIHelper.TextMain;
            dgvNhanvien.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvNhanvien.AlternatingRowsDefaultCellStyle.SelectionBackColor = UIHelper.RowSelected;
            dgvNhanvien.AlternatingRowsDefaultCellStyle.SelectionForeColor = UIHelper.TextMain;
            dgvNhanvien.ColumnHeadersHeight = 42;
            dgvNhanvien.ColumnHeadersDefaultCellStyle.BackColor = UIHelper.HeaderBg;
            dgvNhanvien.ColumnHeadersDefaultCellStyle.ForeColor = UIHelper.TextMain;
            dgvNhanvien.ColumnHeadersDefaultCellStyle.Font = UIHelper.FontBold;
            dgvNhanvien.ColumnHeadersDefaultCellStyle.SelectionBackColor = UIHelper.HeaderBg;
            dgvNhanvien.ColumnHeadersDefaultCellStyle.SelectionForeColor = UIHelper.TextMain;
            dgvNhanvien.DefaultCellStyle.Font = UIHelper.FontRegular;
            dgvNhanvien.AlternatingRowsDefaultCellStyle.Font = null;
            HoTen.DefaultCellStyle.Font = UIHelper.FontBold;
            MaNV.FillWeight = 64;
            HoTen.FillWeight = 125;
            HoTen.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            TrangThai.FillWeight = 121;
            ApplyRoundedCorners();
            dgvNhanvien.CellPainting += dgvNhanvien_CellPainting;

            cbVaitro.Items.Clear();
            cbVaitro.Items.AddRange(["Tất cả", "Phục vụ", "Thu ngân", "Quản kho", "Pha chế", "Quản lý"]);
            lbVaitrochinhsua.AutoSize = true;
            lbVaitrochinhsua.Text = "Vai trò · Xem quyền";
            lbVaitrochinhsua.Cursor = Cursors.Hand;
            lbVaitrochinhsua.Click += (_, _) => MessageBox.Show(
                "Phục vụ, Thu ngân, Quản kho và Pha chế\n" +
                "Dùng sơ đồ bàn, bán hàng, đơn hàng, hóa đơn và lịch cá nhân. Không được sửa cấu hình bàn hoặc xếp ca.\n\n" +
                "Quản lý\n" +
                "Có các quyền trên và được quản lý bàn, khu vực, món, kho, voucher, nhân viên, xếp ca và xem báo cáo.\n\n" +
                "Tài khoản bị khóa không thể đăng nhập.",
                "Quyền theo vai trò", MessageBoxButtons.OK, MessageBoxIcon.Information);
            tbVaitro.Items.Clear();
            tbVaitro.Items.AddRange(["Phục vụ", "Thu ngân", "Quản kho", "Pha chế", "Quản lý"]);
            cbTrangthai.Items.Clear();
            cbTrangthai.Items.AddRange(["Tất cả", "Đang làm việc", "Tạm khóa"]);
            cbVaitro.SelectedIndex = cbTrangthai.SelectedIndex = 0;
        }

        private void InitializeEvents()
        {
            cbVaitro.SelectedIndexChanged += (_, _) => ApplyFilters();
            cbTrangthai.SelectedIndexChanged += (_, _) => ApplyFilters();
            tbSearch.TextChanged += (_, _) => ApplyFilters();
            dgvNhanvien.SelectionChanged += (_, _) => LoadSelectedEmployee();
            btnLuu.Click += (_, _) => RunAction(SaveSelectedEmployee);
            btnKhoa.Click += (_, _) => RunAction(() => ChangeAccount(false));
            btnXoa.Click += (_, _) => RunAction(() => ChangeAccount(true));
            btnDatlaimatkhau.Click += (_, _) => RunAction(ResetSelectedEmployeePassword);
            btnHuy.Click += (_, _) => CancelEmployeeEdit();
        }

        private void RunAction(Action action)
        {
            try { action(); }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal void LoadEmployee(int? selectedId = null, bool resetFilters = false)
        {
            refreshing = true;
            try
            {
                employees.Clear();
                RunAction(() => employees = _accountBll.GetEmployees());
                int active = employees.Count(e => e.IsActive);
                lblEmployeeStats.Text = $"{employees.Count} nhân viên  ·  {active} đang làm việc  ·  {employees.Count - active} tạm khóa";
                if (resetFilters)
                {
                    tbSearch.Text = string.Empty;
                    cbVaitro.SelectedIndex = cbTrangthai.SelectedIndex = 0;
                }
            }
            finally { refreshing = false; }
            ApplyFilters(selectedId);
        }

        private void BtnExportExcel_Click(object? sender, EventArgs e)
        {
            var exportList = new List<EmployeeAccount>();
            foreach (DataGridViewRow row in dgvNhanvien.Rows)
            {
                if (row.Tag is EmployeeAccount emp)
                    exportList.Add(emp);
            }

            if (exportList.Count == 0)
            {
                MessageBox.Show("Không có nhân viên nào để xuất Excel.", "Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách nhân viên ra tệp Excel",
                Filter = "Tệp Excel (*.xlsx)|*.xlsx",
                FileName = $"DanhSachNhanVien_MocCafe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog(FindForm()) != DialogResult.OK)
                return;

            if (ExcelHelper.ExportEmployeesToExcel(sfd.FileName, exportList, out string err))
            {
                var res = MessageBox.Show(
                    $"Đã xuất {exportList.Count} nhân viên ra tệp Excel thành công!\nĐường dẫn: {sfd.FileName}\n\nBạn có muốn mở tệp ngay không?",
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
                MessageBox.Show($"Lỗi khi xuất tệp Excel: {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters(int? selectedId = null)
        {
            if (refreshing) return;
            selectedId ??= SelectedEmployee?.EmployeeId;
            refreshing = true;
            try
            {
                dgvNhanvien.Rows.Clear();
                string query = tbSearch.Text.Trim();
                int selectedIndex = 0;
                foreach (var employee in employees)
                {
                    string status = employee.IsActive ? "Đang làm việc" : "Tạm khóa";
                    if (cbVaitro.SelectedIndex > 0 && employee.RoleName != cbVaitro.Text) continue;
                    if (cbTrangthai.SelectedIndex > 0 && status != cbTrangthai.Text) continue;
                    string text = $"{employee.Code} {employee.FullName} {employee.Phone}";
                    if (!text.Contains(query, StringComparison.CurrentCultureIgnoreCase)) continue;

                    int index = dgvNhanvien.Rows.Add(employee.Code.ToUpperInvariant(), employee.FullName, employee.Phone,
                        employee.RoleName, status);
                    dgvNhanvien.Rows[index].Tag = employee;
                    dgvNhanvien.Rows[index].Cells[VaiTro.Index].ToolTipText = !employee.IsActive
                        ? "Tài khoản bị khóa"
                        : employee.RoleName == "Quản lý"
                            ? "Được cấu hình bàn, quản lý nhân viên và xếp ca"
                            : "Được dùng sơ đồ bàn và xem lịch cá nhân. Không được cấu hình bàn hoặc xếp ca.";
                    if (employee.EmployeeId == selectedId) selectedIndex = index;
                }
                if (dgvNhanvien.Rows.Count > 0)
                {
                    dgvNhanvien.CurrentCell = dgvNhanvien.Rows[selectedIndex].Cells[MaNV.Index];
                    dgvNhanvien.Rows[selectedIndex].Selected = true;
                }
            }
            finally { refreshing = false; }
            LoadSelectedEmployee();
        }

        private void LoadSelectedEmployee()
        {
            if (refreshing) return;
            var employee = SelectedEmployee;
            pnlTrong.Visible = employee == null;
            pnlChinhsua.Visible = employee != null;
            if (employee == null) return;

            tbManhanvien.Text = lbManvmain.Text = employee.Code.ToUpperInvariant();
            tbHoten.Text = LbTennvmain.Text = employee.FullName;
            textBox2.Text = employee.Phone;
            tbVaitro.SelectedItem = employee.RoleName;
            dateTimePicker1.Value = employee.HireDate ?? DateTime.Today;
            tbEmail.Text = employee.Email;
            tbUsername.Text = employee.Username;
            btnKhoa.Text = employee.IsActive ? "Khóa" : "Mở khóa";
            btnKhoa.Enabled = btnXoa.Enabled = tbVaitro.Enabled = employee.EmployeeId != Session.EmployeeId;
        }

        private void SaveSelectedEmployee()
        {
            if (SelectedEmployee is not { } employee) return;
            string name = tbHoten.Text.Trim();
            string phone = textBox2.Text.Trim();
            string email = tbEmail.Text.Trim();
            if (name.Length == 0 || phone.Length == 0 || tbVaitro.SelectedItem is not string role)
            {
                MessageBox.Show("Vui lòng nhập họ tên, số điện thoại và chọn vai trò.");
                return;
            }
            if (email.Length > 0 && !System.Net.Mail.MailAddress.TryCreate(email, out _))
            {
                MessageBox.Show("Email chưa đúng định dạng.");
                return;
            }
            if (!_accountBll.UpdateEmployee(employee, name, phone, email, dateTimePicker1.Value.Date,
                RoleId(role), out string error))
            {
                MessageBox.Show(error, "Quản lý nhân viên");
                return;
            }
            LoadEmployee(employee.EmployeeId);
        }

        private void ResetSelectedEmployeePassword()
        {
            if (SelectedEmployee is not { } employee)
                return;

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập mật khẩu mới cho tài khoản " + employee.Username,
                "Đặt lại mật khẩu",
                "");
            if (string.IsNullOrEmpty(password))
                return;

            if (!_accountBll.AdminResetPassword(employee.EmployeeId, password, password, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Đã đặt lại mật khẩu tài khoản.", "Đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static int RoleId(string role) => role switch
        {
            "Thu ngân" => 2,
            "Quản kho" => 3,
            "Pha chế" => 4,
            "Quản lý" => 5,
            _ => 1
        };

        private void ChangeAccount(bool delete)
        {
            if (SelectedEmployee is not { } employee || employee.EmployeeId == Session.EmployeeId) return;
            string action = delete ? "Xóa vĩnh viễn" : employee.IsActive ? "Khóa" : "Mở khóa";
            if (MessageBox.Show($"{action} tài khoản {employee.Username} ({employee.FullName})?",
                "Quản lý nhân viên", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            try
            {
                bool success = delete ? _accountBll.DeleteEmployee(employee.EmployeeId)
                    : _accountBll.SetEmployeeActive(employee.EmployeeId, !employee.IsActive);
                if (!success) MessageBox.Show("Không thể cập nhật tài khoản.");
            }
            catch (SqlException ex) when (delete && ex.Number == 547)
            {
                MessageBox.Show("Nhân viên đã có dữ liệu liên quan nên không thể xóa. Bạn có thể khóa tài khoản để ngừng đăng nhập.");
                return;
            }
            LoadEmployee(employee.EmployeeId);
        }

        private void CancelEmployeeEdit()
        {
            dgvNhanvien.CurrentCell = null;
            dgvNhanvien.ClearSelection();
        }

        private void dgvNhanvien_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || (e.ColumnIndex != VaiTro.Index && e.ColumnIndex != TrangThai.Index))
                return;

            var value = e.FormattedValue?.ToString() ?? string.Empty;
            var isRole = e.ColumnIndex == VaiTro.Index;
            e.PaintBackground(e.CellBounds, true);
            if (!isRole)
            {
                var (statusBg, statusText) = value switch
                {
                    "Đang làm việc" => (UIHelper.BadgeGreenBg, UIHelper.BadgeGreenText),
                    "Tạm khóa" => (UIHelper.BadgeRedBg, UIHelper.BadgeRedText),
                    _ => (UIHelper.BadgeGrayBg, UIHelper.BadgeGrayText)
                };
                UIHelper.DrawStatusBadge(e.Graphics, e.CellBounds, value, statusBg, statusText,
                    statusText, UIHelper.FontStatusBadge);
                e.Handled = true;
                return;
            }

            var (background, foreground) = value switch
            {
                "Quản lý" or "Admin" => (Color.FromArgb(80, 48, 39), Color.White),
                "Thu ngân" => (Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 145)),
                "Phục vụ" => (Color.FromArgb(204, 251, 241), Color.FromArgb(17, 94, 89)),
                "Quản kho" => (Color.FromArgb(237, 233, 254), Color.FromArgb(91, 33, 160)),
                "Pha chế" => (Color.FromArgb(255, 237, 205), Color.FromArgb(146, 64, 14)),
                _ => (UIHelper.BadgeGrayBg, UIHelper.BadgeGrayText)
            };
            var font = UIHelper.FontStatusBadge;
            var textSize = TextRenderer.MeasureText(value, font, Size.Empty, TextFormatFlags.NoPadding);
            var pillWidth = Math.Min(e.CellBounds.Width - 16, textSize.Width + 18);
            var pillHeight = Math.Min(28, e.CellBounds.Height - 12);
            var pillBounds = new Rectangle(
                e.CellBounds.Left + 8,
                e.CellBounds.Top + (e.CellBounds.Height - pillHeight) / 2,
                pillWidth,
                pillHeight);

            using var pillPath = CreateRoundedPath(pillBounds, pillHeight / 2);
            using var backgroundBrush = new SolidBrush(background);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(backgroundBrush, pillPath);

            var textBounds = new Rectangle(pillBounds.Left + 9, pillBounds.Top, pillBounds.Width - 18, pillBounds.Height);
            TextRenderer.DrawText(e.Graphics, value, font, textBounds,
                foreground, TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.Handled = true;
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ApplyRoundedCorners()
        {
            SetRoundedCorners(pnlDanhsachnhanvien, 14);
            SetRoundedCorners(pnlChinhsua, 14);
            SetRoundedCorners(pnlHeaderchinhsua, 12);


            foreach (var button in new[] { btnThemnhanvien, btnXuatexcelnhanvien, btnDatlaimatkhau, btnLuu, btnKhoa, btnXoa, btnHuy })
            {
                SetRoundedCorners(button, 8);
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

        private void btnThemnhanvien_Click(object sender, EventArgs e)
        {
            RunAction(AddEmployee);
        }

        private void AddEmployee()
        {
            using (var frm = new dlgAddEmployee(GenerateNextEmployeeCode()))
            {
                if (frm.ShowDialog(this.FindForm()) != DialogResult.OK || frm.EmployeeData is not { } employee)
                    return;

                var account = new EmployeeAccount
                {
                    Code = employee.Code,
                    FullName = employee.Name,
                    Phone = employee.Phone,
                    Email = employee.Email,
                    HireDate = employee.HireDate,
                    Username = employee.Username,
                    RoleId = RoleId(employee.Role),
                    RoleName = employee.Role,
                    IsActive = true
                };

                if (!_accountBll.CreateEmployee(account, employee.Password, out string errorMessage))
                {
                    MessageBox.Show(errorMessage, "Thêm nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoadEmployee(account.EmployeeId, resetFilters: true);
            }
        }

        private string GenerateNextEmployeeCode()
        {
            var maxNumber = 0;
            foreach (var employee in employees)
            {
                var code = employee.Code;
                if (code is not null && code.StartsWith("NV", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(code.AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
                {
                    maxNumber = Math.Max(maxNumber, number);
                }
            }

            return $"NV{maxNumber + 1:000}";
        }
    }
}