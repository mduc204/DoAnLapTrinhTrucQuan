using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.Dialogs
{
    public partial class FrmTestDatabase : Form
    {
        private readonly Dictionary<string, string> _queries = new Dictionary<string, string>
        {
            ["Thống kê 19 bảng"] = @"
                SELECT t.name AS TenBang, p.rows AS SoDong
                FROM sys.tables t
                JOIN sys.partitions p ON t.object_id = p.object_id
                WHERE p.index_id IN (0, 1)
                ORDER BY t.name",
            ["Nhân viên (Employee + Role)"] = @"
                SELECT e.Code AS MaNV, e.FullName AS HoTen, e.Username, r.Name AS VaiTro,
                       e.Phone AS SDT, e.Email, e.IsActive AS DangLam
                FROM Employee e
                JOIN Role r ON e.RoleId = r.RoleId
                ORDER BY e.EmployeeId",
            ["Thực đơn (MenuItem + Category)"] = @"
                SELECT m.Code AS MaMon, m.Name AS TenMon, c.Name AS DanhMuc,
                       m.Price AS GiaBan, m.IsActive AS DangBan
                FROM MenuItem m
                JOIN Category c ON m.CategoryId = c.CategoryId
                ORDER BY m.MenuItemId",
            ["Nguyên liệu kho (Ingredient)"] = @"
                SELECT Code AS MaNL, Name AS TenNguyenLieu, Unit AS DVT,
                       StockQuantity AS TonKho, MinStock AS MucToiThieu
                FROM Ingredient
                ORDER BY IngredientId",
            ["Định lượng (Recipe)"] = @"
                SELECT m.Code AS MaMon, m.Name AS TenMon, i.Name AS NguyenLieu,
                       r.Quantity AS DinhLuong, i.Unit AS DVT
                FROM Recipe r
                JOIN MenuItem m ON r.MenuItemId = m.MenuItemId
                JOIN Ingredient i ON r.IngredientId = i.IngredientId",
            ["Bàn (DiningTable + Area)"] = @"
                SELECT t.Code AS MaBan, a.Name AS KhuVuc, t.Capacity AS SoCho, t.Status AS TrangThai
                FROM DiningTable t
                JOIN Area a ON t.AreaId = a.AreaId
                ORDER BY t.TableId",
            ["Khuyến mãi (Voucher)"] = @"
                SELECT Code AS MaVoucher, Name AS ChuongTrinh, DiscountType AS LoaiGiam,
                       DiscountValue AS GiaTri, UsedCount AS DaDung, UsageLimit AS GioiHan, IsActive
                FROM Voucher",
            ["Đơn hàng (SaleOrder)"] = @"
                SELECT o.Code AS MaDon, dt.Code AS Ban, e.FullName AS NhanVien,
                       o.Status AS TrangThai, o.Subtotal AS TamTinh, o.DiscountAmount AS GiamGia, o.TotalAmount AS TongTien
                FROM SaleOrder o
                LEFT JOIN DiningTable dt ON o.TableId = dt.TableId
                JOIN Employee e ON o.EmployeeId = e.EmployeeId",
            ["Ca làm việc (ShiftAssignment)"] = @"
                SELECT e.Code AS MaNV, e.FullName AS NhanVien, s.Name AS CaLam,
                       s.StartTime AS BatDau, s.EndTime AS KetThuc, sa.WorkDate AS NgayLam, sa.Status AS TrangThai
                FROM ShiftAssignment sa
                JOIN Employee e ON sa.EmployeeId = e.EmployeeId
                JOIN Shift s ON sa.ShiftId = s.ShiftId"
        };

        public FrmTestDatabase()
        {
            InitializeComponent();

            txtConnectionString.Text = DbHelper.ConnectionString;
            foreach (var key in _queries.Keys)
            {
                cboTable.Items.Add(key);
            }
            cboTable.SelectedIndex = 0;

            btnTestConn.Click += (_, _) => RunConnectionTest();
            btnLoadData.Click += (_, _) => LoadSelectedData();
            cboTable.SelectedIndexChanged += (_, _) => LoadSelectedData();

            Shown += (_, _) =>
            {
                if (RunConnectionTest())
                {
                    LoadSelectedData();
                }
            };
        }

        private bool RunConnectionTest()
        {
            DbHelper.ConnectionString = txtConnectionString.Text.Trim();
            bool ok = DbHelper.TestConnection(out string msg);
            lblStatus.Text = msg;
            lblStatus.ForeColor = ok ? Color.FromArgb(22, 128, 57) : Color.FromArgb(185, 28, 28);
            return ok;
        }

        private void LoadSelectedData()
        {
            if (cboTable.SelectedItem is not string key || !_queries.TryGetValue(key, out string? sql))
                return;

            try
            {
                DbHelper.ConnectionString = txtConnectionString.Text.Trim();
                DataTable dt = DbHelper.ExecuteQuery(sql);
                dgvData.DataSource = dt;
                lblRowCount.Text = $"Tổng số dòng: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi truy vấn: " + ex.Message;
                lblStatus.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }
    }
}
