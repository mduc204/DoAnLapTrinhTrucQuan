using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.UserControls;
using DoAnLapTrinhTrucQuan.UserControls.Sales;
using DoAnLapTrinhTrucQuan.Models;
using DoAnLapTrinhTrucQuan.UserControls.Staff;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan
{
    public partial class frmMain : Form
    {
        private ucPersonalInfo? profileControl;
        private string currentUsername = "Quản lý ca";
        private Button? _activeNavButton = null;
        private System.Windows.Forms.Timer? _clockTimer;

        public frmMain() : this(Session.FullName)
        {
        }

        public frmMain(string username)
        {
            InitializeComponent();

            currentUsername = !string.IsNullOrWhiteSpace(Session.FullName)
                ? Session.FullName
                : (string.IsNullOrWhiteSpace(username) ? "Quản lý ca" : username);
            WindowState = FormWindowState.Maximized;

            // Hiển thị tên & vai trò người dùng trên topbar
            if (lbTentopbar != null)
            {
                lbTentopbar.Text = currentUsername;
            }
            if (lbRoletopbar != null && !string.IsNullOrWhiteSpace(Session.Role))
            {
                lbRoletopbar.Text = Session.Role;
            }

            // Cấu hình layout sidebar & topbar
            flowLayoutPanel1.Dock = DockStyle.None;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnThongtincanhan.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            ApplyRolePermissions();

            Shown += (_, _) => LayoutSidebar();
            pnlSidebar.Resize += (_, _) => LayoutSidebar();
            pnlTopbar.Resize += (_, _) => LayoutTopbar();
            LayoutSidebar();
            LayoutTopbar();

            // Sidebar navigation
            KhoiTaoSuKien();
            KhoiTaoDongHo();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = Session.IsAdmin;

            // Các chức năng quản trị chỉ hiển thị với Quản lý (IsAdmin = true)
            btnQuanlymon.Visible = isAdmin;
            btnDanhmuc.Visible = isAdmin;
            btnNguyenlieukho.Visible = isAdmin;
            btnVoucher.Visible = isAdmin;
            btnQuanlynhanvien.Visible = isAdmin;
            btnXepca.Visible = isAdmin;
            btnQuanlyban.Visible = isAdmin;
            btnBaocao.Visible = isAdmin;

            // Các chức năng vận hành hiển thị cho tất cả nhân viên
            btnSodoban.Visible = true;
            btnBanhang.Visible = true;
            btnDonhang.Visible = true;
            btnHoadon.Visible = true;
            btnLichlam.Visible = true;
        }

        private readonly ucTableMap tableMap = new();
        private readonly ucPos pos = new();
        private readonly ucOrders orders = new();
        private readonly ucInvoices invoices = new();

        private bool ReloadSales() => SalesDAL.Run(() =>
        {
            tableMap.LoadTables();
            pos.Reload(tableMap.Tables);
        });

        private void ShowTables()
        {
            if (!ReloadSales()) return;
            tableMap.RefreshOrders();
            LoadControl(tableMap, btnSodoban);
        }

        private void OpenSale(DiningTable? table, bool pay)
        {
            if (!ReloadSales() || !SalesDAL.Run(() => pos.OpenSale(tableMap.Tables, table))) return;
            LoadControl(pos, btnBanhang);
            if (pay) pos.PayOrder();
        }

        private void ShowOrders()
        {
            if (!ReloadSales()) return;
            orders.LoadOrders(pos.GetOrders(tableMap.Tables));
            LoadControl(orders, btnDonhang);
        }
        private void KhoiTaoSuKien()
        {
            // Hồ sơ cá nhân & Đăng xuất
            btnThongtincanhan.Click += (_, _) => ShowProfile();
            btnDangxuatsidebar.Click += (_, _) => ConfirmLogout();

            // Module M05: Quản lý nhân viên (Click đã gắn trong Designer)

            // Module M01: Quản lý món
            btnQuanlymon.Click += (_, _) => OpenModule(() => new ucProduct(), btnQuanlymon);

            // Module M04: Quản lý Voucher & Khuyến mãi
            btnVoucher.Click += (_, _) => OpenModule(() => new ucVoucher(), btnVoucher);

            // Module Danh mục
            btnDanhmuc.Click += (_, _) => OpenModule(() => new ucDanhMuc(), btnDanhmuc);

            // Module M02 & M03: Tồn kho, Nguyên liệu & Nhập xuất Excel
            btnNguyenlieukho.Click += (_, _) => OpenModule(() => new ucInventory(), btnNguyenlieukho);

            // Module Bán hàng & Sơ đồ bàn (UcS01 của thành viên cùng nhóm)
            components ??= new System.ComponentModel.Container();
            foreach (var screen in new UserControl[] { tableMap, pos, orders, invoices })
                components.Add(screen);

            pos.Cashier = currentUsername;
            tableMap.RefreshRequested += ShowTables;
            tableMap.ConfigureRequested += () => btnQuanlyban.PerformClick();
            tableMap.SaleRequested += OpenSale;
            pos.ReturnRequested += ShowTables;
            orders.SaleRequested += table => OpenSale(table, false);
            orders.CancelRequested += record =>
            {
                pos.CancelOrder(record);
                ShowOrders();
            };
            btnSodoban.Click += (_, _) => ShowTables();
            btnBanhang.Click += (_, _) => OpenSale(null, false);
            btnDonhang.Click += (_, _) => ShowOrders();
            btnHoadon.Click += (_, _) =>
            {
                if (!ReloadSales()) return;
                invoices.LoadInvoices(pos.Invoices);
                LoadControl(invoices, btnHoadon);
            };

            // Module M08: Báo cáo thống kê
            btnBaocao.Click += (_, _) => LoadControl(new ucStatisticReport(), btnBaocao);

            // Module M07: Quản lý bàn & khu vực
            btnQuanlyban.Click += (_, _) => LoadControl(new ucTable(), btnQuanlyban);

            Shown += (_, _) =>
            {
                if (Session.IsAdmin)
                    btnNguyenlieukho.PerformClick();
                else
                    ShowTables();
            };
        }

        private void OpenModule(Func<UserControl> create, Button button)
        {
            try
            {
                LoadControl(create(), button);
            }
            catch (SqlException ex)
            {
                string hint = ex.Number is 207 or 208
                    ? "Kiểm tra cấu trúc MocCafeDB theo DB/DataBase_DoAn.sql."
                    : "Kiểm tra kết nối SQL Server và quyền truy cập MocCafeDB.";
                var error = new UserControl();
                error.Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(24),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = $"Không tải được {button.Text.Trim()}.\n{hint}\nChọn lại mục này trong menu để thử lại.\n\nLỗi SQL {ex.Number}: {ex.Message}"
                });
                LoadControl(error, button);
            }
        }

        // ── Load profile panel ──────────────────────────────────────────
        private void ShowProfile()
        {
            if (profileControl == null)
            {
                profileControl = new ucPersonalInfo();
                profileControl.ProfileUpdated += (name, _) =>
                {
                    if (lbTentopbar != null) lbTentopbar.Text = name;
                    currentUsername = name;
                };
            }
            LoadControl(profileControl, btnThongtincanhan);
        }

        // ── Logout ──────────────────────────────────────────────────────
        private void ConfirmLogout()
        {
            var result = MessageBox.Show(
                "Bạn có muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Logout();
                Application.Restart();
            }
        }

        // ── Layout helpers ───────────────────────────────────────────────
        private void LayoutSidebar()
        {
            btnThongtincanhan.Height = btnSodoban.Height;
            flowLayoutPanel1.Location = new Point(0, pnlLogo.Height);
            flowLayoutPanel1.Size = new Size(
                pnlSidebar.ClientSize.Width,
                Math.Max(0, pnlSidebar.ClientSize.Height
                    - pnlLogo.Height
                    - panel1.Height
                    - btnThongtincanhan.Height));
            btnThongtincanhan.Location = new Point(
                0,
                pnlSidebar.ClientSize.Height - panel1.Height - btnThongtincanhan.Height);
            btnThongtincanhan.Width = pnlSidebar.ClientSize.Width;
            int rowHeight = btnSodoban.Height + btnSodoban.Margin.Vertical;
            if (rowHeight > 0 && flowLayoutPanel1.Height >= rowHeight)
                flowLayoutPanel1.Height -= flowLayoutPanel1.Height % rowHeight;
            int menuHeight = flowLayoutPanel1.Controls.Cast<Control>()
                .Where(item => item.Visible).Sum(item => item.Height + item.Margin.Vertical);
            int width = flowLayoutPanel1.Width;
            if (menuHeight > flowLayoutPanel1.Height)
                width -= SystemInformation.VerticalScrollBarWidth;
            foreach (Control item in flowLayoutPanel1.Controls)
                item.Width = Math.Max(0, width - item.Margin.Horizontal);
        }

        private void LayoutTopbar()
        {
            const int rightInset = 16;
            picAvttopbar.Location = new Point(
                pnlTopbar.ClientSize.Width - picAvttopbar.Width - rightInset, 12);

            lbTentopbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbTentopbar.AutoSize = false;
            lbTentopbar.TextAlign = ContentAlignment.MiddleRight;
            lbTentopbar.Size = new Size(160, 26);
            lbTentopbar.Location = new Point(picAvttopbar.Left - lbTentopbar.Width - 12, 0);

            lbRoletopbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbRoletopbar.AutoSize = false;
            lbRoletopbar.TextAlign = ContentAlignment.MiddleRight;
            lbRoletopbar.Size = new Size(160, 26);
            lbRoletopbar.Location = new Point(picAvttopbar.Left - lbRoletopbar.Width - 12, 24);
        }

        // ── Load UserControl into content panel ──────────────────────────
        private void LoadControl(UserControl uc, Button? navBtn = null)
        {
            if (navBtn != null && !Session.IsAdmin && navBtn.Name is
                "btnQuanlymon" or "btnDanhmuc" or "btnNguyenlieukho" or "btnVoucher" or
                "btnQuanlynhanvien" or "btnXepca" or "btnQuanlyban" or "btnBaocao")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();
            // Giữ đủ chỗ cho biểu mẫu và bảng khi cửa sổ nhỏ hoặc DPI cao.
            Size minimum = uc switch
            {
                ucProduct => new Size(1140, 790),
                ucInventory => new Size(1140, 640),
                ucVoucher => new Size(1140, 650),
                ucEmployee => new Size(1140, 665),
                ucMySchedule or ucShiftSchedule => new Size(1150, 730),
                ucTable or ucStatisticReport => new Size(1140, 620),
                ucPersonalInfo => new Size(1010, 590),
                ucPos => new Size(980, 615),
                ucOrders => new Size(860, 500),
                _ => new Size(860, 480)
            };
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMinSize = LogicalToDeviceUnits(minimum);
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            pnlContent.ResumeLayout();
            pnlContent.AutoScrollPosition = Point.Empty;

            if (navBtn != null)
            {
                SetActiveNavButton(navBtn);
            }
        }

        private void SetActiveNavButton(Button btn)
        {
            if (_activeNavButton != null && _activeNavButton != btn)
            {
                _activeNavButton.BackColor = Color.FromArgb(85, 55, 34);
                _activeNavButton.ForeColor = Color.FromArgb(238, 193, 164);
                _activeNavButton.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            }

            _activeNavButton = btn;
            _activeNavButton.BackColor = Color.FromArgb(106, 80, 63);
            _activeNavButton.ForeColor = Color.White;
            _activeNavButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        private void KhoiTaoDongHo()
        {
            _clockTimer = new System.Windows.Forms.Timer();
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (s, e) =>
            {
                DateTime now = DateTime.Now;
                string thu = now.DayOfWeek switch
                {
                    DayOfWeek.Monday => "Thứ 2",
                    DayOfWeek.Tuesday => "Thứ 3",
                    DayOfWeek.Wednesday => "Thứ 4",
                    DayOfWeek.Thursday => "Thứ 5",
                    DayOfWeek.Friday => "Thứ 6",
                    DayOfWeek.Saturday => "Thứ 7",
                    _ => "Chủ nhật"
                };
                if (lblThoigian != null)
                {
                    lblThoigian.Text = $"{thu}, {now:dd/MM/yyyy HH:mm}";
                }
            };
            _clockTimer.Start();
        }

        private void btnQuanlynhanvien_Click(object? sender, EventArgs e)
        {
            LoadControl(new ucEmployee(), btnQuanlynhanvien);
        }

        private void btnXepca_Click(object sender, EventArgs e)
        {
            LoadControl(new ucShiftSchedule(), btnXepca);
        }

        private void btnLichlam_Click(object sender, EventArgs e)
        {
            LoadControl(new ucMySchedule(), btnLichlam);
        }
    }
}

