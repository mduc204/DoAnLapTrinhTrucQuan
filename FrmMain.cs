using DoAnLapTrinhTrucQuan.DAL;
using System;
using System.Drawing;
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

        public frmMain() : this("Quản lý ca")
        {
        }

        public frmMain(string username)
        {
            InitializeComponent();

            currentUsername = string.IsNullOrWhiteSpace(username) ? "Quản lý ca" : username;
            WindowState = FormWindowState.Maximized;

            // Hiển thị tên người dùng trên topbar
            if (lbTentopbar != null)
            {
                lbTentopbar.Text = currentUsername;
            }

            // Cấu hình layout sidebar & topbar
            flowLayoutPanel1.Dock = DockStyle.None;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThongtincanhan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlSidebar.Resize += (_, _) => LayoutSidebar();
            pnlTopbar.Resize += (_, _) => LayoutTopbar();
            LayoutSidebar();
            LayoutTopbar();

            // Sidebar navigation
            KhoiTaoSuKien();
            KhoiTaoDongHo();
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

            Shown += (_, _) => btnNguyenlieukho.PerformClick();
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
                Application.Restart();
            }
        }

        // ── Layout helpers ───────────────────────────────────────────────
        private void LayoutSidebar()
        {
            const int navItemHeight = 51;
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
            flowLayoutPanel1.AutoScrollMinSize =
                new Size(0, flowLayoutPanel1.Controls.Count * navItemHeight);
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
            lbTentopbar.Location = new Point(picAvttopbar.Left - lbTentopbar.Width - 12, 6);

            lbRoletopbar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lbRoletopbar.AutoSize = false;
            lbRoletopbar.TextAlign = ContentAlignment.MiddleRight;
            lbRoletopbar.Size = new Size(160, 26);
            lbRoletopbar.Location = new Point(picAvttopbar.Left - lbRoletopbar.Width - 12, 34);
        }

        // ── Load UserControl into content panel ──────────────────────────
        private void LoadControl(UserControl uc, Button? navBtn = null)
        {
            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            pnlContent.ResumeLayout();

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

