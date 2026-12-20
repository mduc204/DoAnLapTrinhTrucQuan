using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Forms;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan
{
    public partial class ucEmployee : UserControl
    {
        private readonly AccountDAL _accountDal = new();
        private readonly AccountBLL _accountBll = new();
        private DataGridViewRow? selectedEmployeeRow;

        private void LayoutEmployeePage()
        {
            int right = ClientSize.Width - 16;
            int height = Math.Max(240, ClientSize.Height - 84);
            int detailWidth = LogicalToDeviceUnits(408);
            int listWidth = Math.Max(320, right - detailWidth - 28);
            lbQuanlynhanvien.Location = new Point(16, 20);
            btnXuatexcelnhanvien.SetBounds(right - 120, 20, 120, 36);
            btnThemnhanvien.SetBounds(right - 288, 20, 160, 36);
            pnlDanhsachnhanvien.SetBounds(16, 68, listWidth, height - 96);
            pnlTongnhanvien.Location = new Point(16, pnlDanhsachnhanvien.Bottom + 12);
            pnlDanglamviec.Location = new Point(pnlTongnhanvien.Right + 12, pnlTongnhanvien.Top);
            pnlChinhsua.SetBounds(right - detailWidth, 68, detailWidth, height);
            pnlTrong.Bounds = pnlChinhsua.Bounds;
        }

        public ucEmployee()
        {
            InitializeComponent();
            BackColor = UIHelper.BgMain;
            lbQuanlynhanvien.Font = UIHelper.FontTitleLarge;
            lbQuanlynhanvien.ForeColor = UIHelper.TextMain;
            btnXuatexcelnhanvien.Text = "Xuất Excel";
            btnThemnhanvien.Text = "+ Thêm nhân viên";
            SalesStyle.ActionButton(btnThemnhanvien, true);
            SalesStyle.ActionButton(btnXuatexcelnhanvien);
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
            dgvNhanvien.DefaultCellStyle.Font = dgvNhanvien.AlternatingRowsDefaultCellStyle.Font ?? UIHelper.FontBold;
            dgvNhanvien.AlternatingRowsDefaultCellStyle.Font = dgvNhanvien.DefaultCellStyle.Font;
            MaNV.DefaultCellStyle.Font = new Font(dgvNhanvien.DefaultCellStyle.Font, FontStyle.Regular);
            MaNV.FillWeight = 64;
            HoTen.FillWeight = 125;
            HoTen.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            TrangThai.FillWeight = 121;
            ApplyRoundedCorners();
            dgvNhanvien.CellPainting += dgvNhanvien_CellPainting;

            cbVaitro.Items.Clear();
            cbVaitro.Items.AddRange(["Tất cả", "Phục vụ", "Thu ngân", "Quản kho", "Pha chế", "Quản lý"]);
            tbVaitro.Items.Clear();
            tbVaitro.Items.AddRange(["Phục vụ", "Thu ngân", "Quản kho", "Pha chế", "Quản lý"]);
            LoadEmployees();

            cbTrangthai.Items.Insert(0, "Tất cả");
            cbVaitro.SelectedIndex = 0;
            cbTrangthai.SelectedIndex = 0;
            cbVaitro.SelectedIndexChanged += (_, _) => ApplyFilters();
            cbTrangthai.SelectedIndexChanged += (_, _) => ApplyFilters();
            dgvNhanvien.SelectionChanged += (_, _) => LoadSelectedEmployee();
            btnLuu.Click += (_, _) => SaveSelectedEmployee();
            btnKhoa.Click += (_, _) => LockSelectedEmployee();
            btnDatlaimatkhau.Click += (_, _) => ResetSelectedEmployeePassword();
            tbSearch.TextChanged += (_, _) => ApplyFilters();
            btnHuy.Click += (_, _) => CancelEmployeeEdit();
            pnlTrong.Visible = false;
            if (dgvNhanvien.Rows.Count > 0) dgvNhanvien.Rows[0].Selected = true;
            LoadSelectedEmployee();
        }

        private void LayoutResponsive()
        {
            const int margin = 18;
            const int gap = 20;
            const int contentTop = 95;

            int availableWidth = Math.Max(0, ClientSize.Width - margin * 2 - gap);
            int editorWidth = Math.Min(447, Math.Max(360, (int)(availableWidth * 0.35)));
            int listWidth = Math.Max(0, availableWidth - editorWidth);
            int listHeight = Math.Max(300, ClientSize.Height - contentTop - 150);
            int editorHeight = Math.Max(779, ClientSize.Height - contentTop - 20);

            pnlDanhsachnhanvien.Location = new Point(margin, contentTop);
            pnlDanhsachnhanvien.Size = new Size(listWidth, listHeight);
            pnlChinhsua.Location = new Point(margin + listWidth + gap, contentTop);
            pnlChinhsua.Size = new Size(editorWidth, editorHeight);
            pnlTrong.Location = pnlChinhsua.Location;
            pnlTrong.Size = pnlChinhsua.Size;

            btnXuatexcelnhanvien.Location = new Point(Math.Max(margin, ClientSize.Width - margin - btnXuatexcelnhanvien.Width), 26);
            btnThemnhanvien.Location = new Point(Math.Max(margin, btnXuatexcelnhanvien.Left - 15 - btnThemnhanvien.Width), 25);

            int cardWidth = Math.Max(180, (listWidth - 18) / 2);
            int cardTop = contentTop + listHeight + 18;
            pnlTongnhanvien.Location = new Point(margin, cardTop);
            pnlTongnhanvien.Size = new Size(cardWidth, 112);
            picTongnhanvien.Location = new Point(cardWidth - picTongnhanvien.Width - 29, picTongnhanvien.Top);
            pnlDanglamviec.Location = new Point(margin + cardWidth + 18, cardTop);
            pnlDanglamviec.Size = new Size(cardWidth, 112);
            picDanglamviec.Location = new Point(cardWidth - picDanglamviec.Width - 27, picDanglamviec.Top);

            int fieldWidth = Math.Max(0, editorWidth - pnlChinhsua.Padding.Horizontal);
            foreach (Control control in new Control[] { tbHoten, textBox2, tbEmail, tbVaitro, tbUsername, btnDatlaimatkhau })
                control.Width = fieldWidth;
            pnlHeaderchinhsua.Width = fieldWidth;
            LbTennvmain.AutoSize = false;
            LbTennvmain.Width = Math.Max(80, fieldWidth - LbTennvmain.Left - 8);
            LbTennvmain.AutoEllipsis = true;

            int halfFieldWidth = Math.Max(0, (fieldWidth - 16) / 2);
            tbManhanvien.Width = halfFieldWidth;
            dateTimePicker1.Location = new Point(tbManhanvien.Left + halfFieldWidth + 16, dateTimePicker1.Top);
            dateTimePicker1.Width = halfFieldWidth;

            int buttonGap = 6;
            int saveWidth = Math.Max(110, (fieldWidth - buttonGap * 2) * 46 / 100);
            int lockWidth = Math.Max(80, (fieldWidth - buttonGap * 2) * 26 / 100);
            btnLuu.Location = new Point(20, btnLuu.Top);
            btnLuu.Width = saveWidth;
            btnKhoa.Location = new Point(btnLuu.Right + buttonGap, btnKhoa.Top);
            btnKhoa.Width = lockWidth;
            btnHuy.Location = new Point(btnKhoa.Right + buttonGap, btnHuy.Top);
            btnHuy.Width = Math.Max(70, fieldWidth - (btnHuy.Left - 20));
            btnDatlaimatkhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void LoadSelectedEmployee()
        {
            if (dgvNhanvien.SelectedRows.Count == 0)
                return;

            var row = dgvNhanvien.SelectedRows[0];
            selectedEmployeeRow = row;
            tbManhanvien.Text = (row.Cells[MaNV.Index].Value?.ToString() ?? string.Empty).ToLowerInvariant();
            tbHoten.Text = row.Cells[HoTen.Index].Value?.ToString() ?? string.Empty;
            textBox2.Text = row.Cells[SDT.Index].Value?.ToString() ?? string.Empty;
            var employee = row.Tag as EmployeeAccount;
            var role = employee?.RoleName ?? row.Cells[VaiTro.Index].Value?.ToString();
            tbVaitro.SelectedItem = role;
            lbManvmain.Text = tbManhanvien.Text;
            LbTennvmain.Text = tbHoten.Text;

            var employeeData = row.Tag as NewEmployeeData;
            dateTimePicker1.Value = employee?.HireDate ?? ParseHireDate(employeeData?.HireDate ?? row.Tag) ?? DateTime.Today;
            tbEmail.Text = employee?.Email ?? employeeData?.Email ?? string.Empty;
            tbUsername.Text = employee?.Username ?? employeeData?.Username ?? string.Empty;

            pnlTrong.Visible = false;
            pnlChinhsua.Visible = true;
            pnlChinhsua.BringToFront();
            btnKhoa.Enabled = row.Cells[TrangThai.Index].Value?.ToString() != "Tạm khóa";
        }

        private void SaveSelectedEmployee()
        {
            if (selectedEmployeeRow is null)
                return;

            var name = tbHoten.Text.Trim();
            var phone = textBox2.Text.Trim();
            var role = tbVaitro.SelectedItem?.ToString() ?? string.Empty;
            DateTime? hireDate = dateTimePicker1.Value.Date;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)
                || string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Vui lòng nhập họ tên, số điện thoại và chọn vai trò.", "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedEmployeeRow.Tag is EmployeeAccount employee)
            {
                int roleId = RoleId(role);
                string email = tbEmail.Text.Trim();
                if (!_accountDal.UpdateEmployee(employee.EmployeeId, name, phone, email, hireDate, roleId))
                {
                    MessageBox.Show("Không thể lưu thay đổi nhân viên vào cơ sở dữ liệu.", "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                employee.FullName = name;
                employee.Phone = phone;
                employee.Email = email;
                employee.HireDate = hireDate;
                employee.RoleId = roleId;
                employee.RoleName = role;
            }

            selectedEmployeeRow.Cells[HoTen.Index].Value = name;
            selectedEmployeeRow.Cells[SDT.Index].Value = phone;
            selectedEmployeeRow.Cells[VaiTro.Index].Value = RoleDisplay(role);
            selectedEmployeeRow.Tag = selectedEmployeeRow.Tag is NewEmployeeData employeeData
                ? employeeData with { Name = name, Phone = phone, HireDate = hireDate ?? employeeData.HireDate, Role = role }
                : hireDate;
            dateTimePicker1.Value = hireDate ?? DateTime.Today;
            lbManvmain.Text = tbManhanvien.Text;
            LbTennvmain.Text = name;

            var savedRow = selectedEmployeeRow;
            ApplyFilters();
            if (savedRow.Visible)
                savedRow.Selected = true;
            MessageBox.Show("Đã lưu thay đổi thông tin nhân viên.", "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadEmployees()
        {
            dgvNhanvien.Rows.Clear();
            foreach (System.Data.DataRow row in _accountDal.GetAllEmployees().Rows)
            {
                var employee = new EmployeeAccount
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    Code = row["Code"]?.ToString() ?? string.Empty,
                    FullName = row["FullName"]?.ToString() ?? string.Empty,
                    Username = row["Username"]?.ToString() ?? string.Empty,
                    PasswordHash = row["PasswordHash"]?.ToString() ?? string.Empty,
                    Phone = row["Phone"] == DBNull.Value ? string.Empty : row["Phone"]?.ToString() ?? string.Empty,
                    Email = row["Email"] == DBNull.Value ? string.Empty : row["Email"]?.ToString() ?? string.Empty,
                    HireDate = row["HireDate"] == DBNull.Value ? null : Convert.ToDateTime(row["HireDate"]),
                    RoleId = Convert.ToInt32(row["RoleId"]),
                    RoleName = row["RoleName"]?.ToString() ?? string.Empty,
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };

                int rowIndex = dgvNhanvien.Rows.Add(
                    employee.Code,
                    employee.FullName,
                    employee.Phone,
                    RoleDisplay(employee.RoleName),
                    employee.IsActive ? "Đang làm việc" : "Tạm khóa");
                dgvNhanvien.Rows[rowIndex].Tag = employee;
            }

            pnlTrong.Visible = dgvNhanvien.Rows.Count == 0;
            if (dgvNhanvien.Rows.Count > 0)
            {
                if (dgvNhanvien.Rows.Count > 0) dgvNhanvien.Rows[0].Selected = true;
                LoadSelectedEmployee();
            }
        }

        private void ResetSelectedEmployeePassword()
        {
            if (selectedEmployeeRow?.Tag is not EmployeeAccount employee)
                return;

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập mật khẩu mới cho tài khoản " + employee.Username,
                "Đặt lại mật khẩu",
                "");
            if (string.IsNullOrEmpty(password))
                return;

            if (!_accountBll.ResetPassword(employee.EmployeeId, password, password, out string errorMessage))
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

        private static string RoleDisplay(string role) => role == "Quản lý" ? "Quản lý" : "Nhân viên";

        private static DateTime? ParseHireDate(object? value)
        {
            if (value is NewEmployeeData employeeData)
                value = employeeData.HireDate;

            if (value is DateTime date)
                return date;

            return TryParseHireDate(value?.ToString(), out var parsedDate) ? parsedDate : null;
        }

        private static bool TryParseHireDate(string? value, out DateTime date)
        {
            return DateTime.TryParseExact(value?.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"],
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private void LockSelectedEmployee()
        {
            if (selectedEmployeeRow is null)
                return;

            if (selectedEmployeeRow.Tag is EmployeeAccount employee
                && !_accountDal.SetEmployeeActive(employee.EmployeeId, false))
            {
                MessageBox.Show("Không thể khóa tài khoản trong cơ sở dữ liệu.", "Quản lý nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (selectedEmployeeRow.Tag is EmployeeAccount lockedEmployee)
                lockedEmployee.IsActive = false;
            selectedEmployeeRow.Cells[TrangThai.Index].Value = "Tạm khóa";
            var lockedRow = selectedEmployeeRow;
            ApplyFilters();
            if (lockedRow.Visible)
                lockedRow.Selected = true;
        }

        private void CancelEmployeeEdit()
        {
            selectedEmployeeRow = null;
            dgvNhanvien.ClearSelection();
            dgvNhanvien.CurrentCell = null;
            pnlChinhsua.Visible = false;
            pnlTrong.Visible = true;
            pnlTrong.BringToFront();
        }

        private void ApplyFilters()
        {
            var selectedRole = cbVaitro.SelectedItem?.ToString() ?? "Tất cả";
            var selectedStatus = cbTrangthai.SelectedItem?.ToString() ?? "Tất cả";

            dgvNhanvien.ClearSelection();
            dgvNhanvien.CurrentCell = null;

            string query = tbSearch.Text.Trim();
            foreach (DataGridViewRow row in dgvNhanvien.Rows)
            {
                var role = row.Cells[VaiTro.Index].Value?.ToString();
                var status = row.Cells[TrangThai.Index].Value?.ToString();
                var roleMatches = selectedRole == "Tất cả"
                    || (selectedRole == "Quản lý" && role is "Quản lý" or "Admin")
                    || selectedRole == role;
                var statusMatches = selectedStatus == "Tất cả" || selectedStatus == status;
                string searchable = string.Join(" ", row.Cells[MaNV.Index].Value, row.Cells[HoTen.Index].Value, row.Cells[SDT.Index].Value);
                bool searchMatches = string.IsNullOrEmpty(query)
                    || searchable.Contains(query, StringComparison.CurrentCultureIgnoreCase);
                row.Visible = roleMatches && statusMatches && searchMatches;
            }
        }

        private void dgvNhanvien_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == MaNV.Index)
            {
                e.PaintBackground(e.CellBounds, true);

                var code = (e.FormattedValue?.ToString() ?? string.Empty).ToLowerInvariant();
                var regularFont = e.CellStyle.Font ?? UIHelper.FontRegular;
                using var zeroFont = new Font(regularFont, FontStyle.Bold);
                var x = e.CellBounds.Left + 8;
                foreach (var character in code)
                {
                    var text = character.ToString();
                    var codeFont = character == '0' ? zeroFont : regularFont;
                    var glyphSize = TextRenderer.MeasureText(text, codeFont, Size.Empty, TextFormatFlags.NoPadding);
                    var glyphBounds = new Rectangle(x, e.CellBounds.Top, glyphSize.Width, e.CellBounds.Height);
                    TextRenderer.DrawText(e.Graphics, text, codeFont, glyphBounds, e.CellStyle.ForeColor,
                        TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
                    x += glyphSize.Width;
                }

                e.Handled = true;
                return;
            }

            if (e.RowIndex < 0 || (e.ColumnIndex != VaiTro.Index && e.ColumnIndex != TrangThai.Index))
                return;

            var value = e.FormattedValue?.ToString() ?? string.Empty;
            var isRole = e.ColumnIndex == VaiTro.Index;
            var background = isRole
                ? value is "Quản lý" or "Admin" ? Color.FromArgb(62, 39, 35) : Color.FromArgb(255, 220, 196)
                : value == "Đang làm việc" ? UIHelper.BadgeGreenBg
                : value == "Tạm khóa" ? UIHelper.BadgeRedBg
                : UIHelper.BadgeGrayBg;
            var foreground = isRole && value is "Quản lý" or "Admin" ? Color.White
                : value == "Đang làm việc" ? UIHelper.BadgeGreenText
                : value == "Tạm khóa" ? UIHelper.BadgeRedText
                : UIHelper.BadgeGrayText;

            e.PaintBackground(e.CellBounds, true);

            if (!isRole)
            {
                var dotColor = value == "Đang làm việc" ? UIHelper.BadgeGreenText
                    : value == "Tạm khóa" ? UIHelper.BadgeRedText
                    : UIHelper.BadgeGrayText;
                UIHelper.DrawStatusBadge(e.Graphics, e.CellBounds, value, background, foreground, dotColor);
                e.Handled = true;
                return;
            }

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
            SetRoundedCorners(pnlTongnhanvien, 12);
            SetRoundedCorners(pnlDanglamviec, 12);

            foreach (var button in new[] { btnThemnhanvien, btnXuatexcelnhanvien, btnDatlaimatkhau, btnLuu, btnKhoa, btnHuy })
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

                LoadEmployees();
                cbVaitro.SelectedIndex = 0;
                cbTrangthai.SelectedIndex = 0;
                ApplyFilters();

            }
        }

        private string GenerateNextEmployeeCode()
        {
            var maxNumber = 0;
            foreach (DataGridViewRow row in dgvNhanvien.Rows)
            {
                var code = row.Cells[MaNV.Index].Value?.ToString();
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