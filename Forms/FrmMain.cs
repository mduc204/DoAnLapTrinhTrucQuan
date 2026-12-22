using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Data;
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
        private static readonly Font MenuRegular = new("Segoe UI", 11F);
        private static readonly Font MenuBold = new("Segoe UI", 11F, FontStyle.Bold);
        private bool compactMenu;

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
            btnQuanlymon.Visible = btnNguyenlieukho.Visible = Session.CanViewStock;
            btnVoucher.Visible = btnHoadon.Visible = btnBaocao.Visible = Session.CanCollect;
            if (!Session.CanManage) btnBaocao.Text = "Bàn giao ca";
            btnQuanlynhanvien.Visible = btnXepca.Visible = btnQuanlyban.Visible = Session.CanManage;
            btnSodoban.Visible = btnBanhang.Visible = Session.CanSell;
            btnDonhang.Visible = Session.CanViewOrders;
            btnLichlam.Visible = true;
        }

        private bool Allowed(Button button) => button.Name switch
        {
            "btnQuanlymon" or "btnNguyenlieukho" => Session.CanViewStock,
            "btnVoucher" or "btnHoadon" or "btnBaocao" => Session.CanCollect,
            "btnQuanlynhanvien" or "btnXepca" or "btnQuanlyban" => Session.CanManage,
            "btnSodoban" or "btnBanhang" => Session.CanSell,
            "btnDonhang" => Session.CanViewOrders,
            _ => Session.IsLoggedIn
        };

        private readonly ucTableMap tableMap = new();
        private readonly ucPos pos = new();
        private readonly ucOrders orders = new();
        private readonly ucInvoices invoices = new();

        private int navigationVersion;

        private void ShowTables() => NavigateSales(tableMap);
        private void ShowOrders() => NavigateSales(orders);
        private void OpenSale(DiningTable? table, bool pay) => NavigateSales(pos, table, pay);

        private async void NavigateSales(UserControl target, DiningTable? table = null, bool pay = false)
        {
            if (target == orders ? !Session.CanViewOrders : !Session.CanSell) return;
            int version = ++navigationVersion;
            bool history = target == orders;
            bool sale = target == pos;
            currentScreen?.Hide();
            Cursor = Cursors.WaitCursor;
            try
            {
                // Only detached data crosses threads. Apply it after checking navigation.
                var data = await Task.Run(() => (
                    Tables: SalesDAL.Tables(),
                    Orders: SalesDAL.LoadOrders(history),
                    Products: sale ? SalesDAL.Products() : null,
                    Code: sale ? SalesDAL.NextCode() : null));
                if (IsDisposed || Disposing || version != navigationVersion) return;

                tableMap.LoadTables(data.Tables);
                pos.Reload(tableMap.Tables, data.Orders);
                if (sale)
                {
                    pos.OpenSale(tableMap.Tables, table, data.Products!, data.Code!);
                    LoadControl(pos, btnBanhang);
                    if (pay) pos.PayOrder();
                }
                else if (history)
                {
                    orders.LoadOrders(pos.GetOrders(tableMap.Tables));
                    LoadControl(orders, btnDonhang);
                }
                else
                {
                    tableMap.RefreshOrders();
                    LoadControl(tableMap, btnSodoban);
                }
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException)
            {
                if (!IsDisposed && version == navigationVersion)
                    MessageBox.Show(this, DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex), target.Name);
            }
            finally
            {
                if (!IsDisposed && version == navigationVersion)
                {
                    EndNavigation();
                    currentScreen?.Show();
                }
            }
        }

        private void EndNavigation()
        {
            navigationVersion++;
            Cursor = Cursors.Default;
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

            // Module M02 & M03: Tồn kho, Nguyên liệu & Nhập xuất Excel
            btnNguyenlieukho.Click += (_, _) => OpenModule(() => new ucInventory(), btnNguyenlieukho);

            // Module Bán hàng & Sơ đồ bàn (UcS01 của thành viên cùng nhóm)
            components ??= new System.ComponentModel.Container();
            foreach (var screen in new UserControl[] { tableMap, pos, orders, invoices })
                components.Add(screen);

            pos.Cashier = currentUsername;
            tableMap.RefreshRequested += ShowTables;
            tableMap.HasDraft = pos.HasDraft;
            tableMap.ConfigureRequested += () => btnQuanlyban.PerformClick();
            tableMap.SaleRequested += OpenSale;
            pos.ReturnRequested += ShowTables;
            orders.RefreshRequested += ShowOrders;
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
                if (!Session.CanCollect) return;
                invoices.LoadInvoices();
                LoadControl(invoices, btnHoadon);
            };

            // Module M08: Báo cáo thống kê
            btnBaocao.Click += (_, _) => {
                if (Session.CanManage) OpenModule(() => new ucStatisticReport(), btnBaocao);
                else if (Session.CanCollect) OpenCash();
            };

            // Module M07: Quản lý bàn & khu vực
            btnQuanlyban.Click += (_, _) => OpenModule(() => new ucTable(), btnQuanlyban);

            Shown += (_, _) =>
            {
                if (Session.CanStock) btnNguyenlieukho.PerformClick();
                else if (Session.CanSell) ShowTables();
                else if (Session.CanViewOrders) ShowOrders();
                else btnLichlam.PerformClick();
            };
        }

        private void OpenCash()
        {
            try
            {
                var row = ReportDAL.CurrentCash();
                if (row == null) { MessageBox.Show("Hiện không có ca làm việc.", "Bàn giao ca"); return; }
                if (!row.IsNull("Counted")) { MessageBox.Show("Ca này đã bàn giao.", "Bàn giao ca"); return; }
                using var dialog = new Dialogs.dlgCashHandover($"Ca {row["Name"]}", (decimal)row["CashSales"],
                    row.Field<decimal?>("Opening") ?? 0, row.Field<decimal?>("Expenses") ?? 0);
                var result = dialog.ShowDialog(this);
                if (result is not (DialogResult.OK or DialogResult.Retry)) return;
                ReportDAL.SaveCash(row, dialog.Opening, dialog.Expenses, result == DialogResult.OK ? dialog.Counted : null);
                MessageBox.Show("Đã lưu thông tin quỹ.", "Bàn giao ca");
            }
            catch (SqlException ex) { MessageBox.Show(DbHelper.Error(ex), "Bàn giao ca"); }
        }

        private readonly Dictionary<Button, UserControl> modules = new();
        private UserControl? currentScreen;
        private UserControl? errorScreen;

        private void OpenModule(Func<UserControl> create, Button button)
        {
            if (!Allowed(button)) return;
            try
            {
                if (!modules.TryGetValue(button, out var screen))
                {
                    screen = create();
                    modules.Add(button, screen);
                }
                else if (screen != currentScreen)
                {
                    switch (screen)
                    {
                        case ucInventory inventory: inventory.LoadData(); break;
                        case ucProduct product: product.RefreshData(); break;
                        case ucVoucher voucher: voucher.LoadVouchers(); break;
                        case ucTable tables: tables.RefreshData(); break;
                        case ucEmployee employees: employees.LoadEmployee(); break;
                        case ucShiftSchedule shifts: shifts.RefreshWeekDisplay(); break;
                        case ucMySchedule schedule: schedule.RefreshWeekDisplay(); break;
                        case ucStatisticReport report: report.RefreshData(); break;
                    }
                }
                LoadControl(screen, button);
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
                    Text = $"Không tải được {button.Text.Trim()}.\n{hint}\nChọn lại mục này trong menu để thử lại.\n\nLỗi SQL {ex.Number}: {DoAnLapTrinhTrucQuan.Helpers.DbHelper.Error(ex)}"
                });
                LoadControl(error, button);
                errorScreen = error;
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
            compactMenu = menuHeight > flowLayoutPanel1.Height;
            if (compactMenu)
                width -= SystemInformation.VerticalScrollBarWidth;
            foreach (Control item in flowLayoutPanel1.Controls)
            {
                item.Width = Math.Max(0, width - item.Margin.Horizontal);
                item.Font = MenuFontFor(item == _activeNavButton);
            }
        }

        private void LayoutTopbar()
        {
            int centerY = pnlTopbar.ClientSize.Height / 2;
            int size = picAvttopbar.Height;
            int avatarX = pnlTopbar.ClientSize.Width - LogicalToDeviceUnits(16) - size;
            picAvttopbar.SetBounds(avatarX, centerY - size / 2, size, size);

            int textWidth = LogicalToDeviceUnits(200);
            int textLeft = avatarX - LogicalToDeviceUnits(12) - textWidth;
            int lineHeight = Math.Min(centerY, Math.Max(lbTentopbar.Font.Height, lbRoletopbar.Font.Height) + 2);
            foreach (var label in new[] { lbTentopbar, lbRoletopbar })
            {
                label.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                label.AutoSize = false;
                label.TextAlign = ContentAlignment.MiddleRight;
                label.SetBounds(textLeft, label == lbTentopbar ? centerY - lineHeight : centerY, textWidth, lineHeight);
            }
        }

        // ── Load UserControl into content panel ──────────────────────────
        private void LoadControl(UserControl uc, Button? navBtn = null)
        {
            if (navBtn != null && !Allowed(navBtn))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EndNavigation();
            if (currentScreen == uc)
            {
                uc.Show();
                return;
            }
            // Giữ đủ chỗ cho biểu mẫu và bảng khi cửa sổ nhỏ hoặc DPI cao.
            Size minimum = uc switch
            {
                ucProduct or ucInventory or ucVoucher or ucEmployee => new Size(1120, 640),
                ucMySchedule or ucShiftSchedule => new Size(1080, 600),
                ucTable or ucStatisticReport => new Size(1140, 620),
                ucPersonalInfo => new Size(1010, 590),
                ucPos => new Size(980, 615),
                ucOrders => new Size(860, 500),
                _ => new Size(860, 480)
            };
            pnlContent.SuspendLayout();
            try
            {
                currentScreen?.Hide();
                errorScreen?.Dispose();
                errorScreen = null;
                pnlContent.AutoScroll = true;
                pnlContent.AutoScrollMinSize = LogicalToDeviceUnits(minimum);
                if (uc.Parent != pnlContent)
                {
                    uc.Dock = DockStyle.Fill;
                    pnlContent.Controls.Add(uc);
                }
                uc.Show();
                currentScreen = uc;
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
            pnlContent.AutoScrollPosition = Point.Empty;

            if (navBtn != null)
            {
                SetActiveNavButton(navBtn);
            }
        }

        private Font MenuFontFor(bool active)
        {
            if (compactMenu) return active ? UIHelper.FontBold : UIHelper.FontRegular;
            return active ? MenuBold : MenuRegular;
        }

        private void SetActiveNavButton(Button btn)
        {
            if (_activeNavButton != null && _activeNavButton != btn)
            {
                _activeNavButton.BackColor = Color.FromArgb(85, 55, 34);
                _activeNavButton.ForeColor = Color.FromArgb(238, 193, 164);
                _activeNavButton.Font = MenuFontFor(false);
            }

            _activeNavButton = btn;
            _activeNavButton.BackColor = Color.FromArgb(106, 80, 63);
            _activeNavButton.ForeColor = Color.White;
            _activeNavButton.Font = MenuFontFor(true);
        }

        private void KhoiTaoDongHo()
        {
            void CapNhatGio() => lblThoigian.Text = DateTime.Now.ToString("dd'/'MM'/'yyyy  HH:mm:ss");

            CapNhatGio();
            var timer = new System.Windows.Forms.Timer(components) { Interval = 1000 };
            timer.Tick += (_, _) => CapNhatGio();
            timer.Start();
        }

        private void btnQuanlynhanvien_Click(object? sender, EventArgs e)
        {
            OpenModule(() => new ucEmployee(), btnQuanlynhanvien);
        }

        private void btnXepca_Click(object sender, EventArgs e)
        {
            OpenModule(() => new ucShiftSchedule(), btnXepca);
        }

        private void btnLichlam_Click(object sender, EventArgs e)
        {
            OpenModule(() => new ucMySchedule(), btnLichlam);
        }
    }
}
