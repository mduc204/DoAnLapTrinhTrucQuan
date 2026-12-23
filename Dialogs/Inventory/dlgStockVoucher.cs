using System;
using System.Drawing;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Inventory;

namespace DoAnLapTrinhTrucQuan.Forms
{
    public partial class dlgStockVoucher : Form
    {
        private readonly Ingredient _ingredient;
        private readonly bool _isImport;

        public decimal SoLuongNhapXuat => nudSoLuong.Value;
        public decimal DonGiaNhap => nudDonGia.Value;
        public string LyDoXuat => cboLyDoXuat.SelectedItem?.ToString() ?? "Xuất kho";
        private readonly BLL.InventoryBLL inventory = new();
        private readonly RoundedButton addSupplier = new() { Text = "+ Thêm", Name = "btnAddSupplier" };
        public string GhiChu => txtGhiChu.Text.Trim();
        public int SupplierId => cboNhaCungCap.SelectedValue is int id ? id : 0;

        private void LoadSuppliers(int selected = 0)
        {
            var rows = inventory.Suppliers();
            cboNhaCungCap.DisplayMember = "Name";
            cboNhaCungCap.ValueMember = "SupplierId";
            cboNhaCungCap.DataSource = rows;
            if (selected > 0) cboNhaCungCap.SelectedValue = selected;
            else cboNhaCungCap.SelectedIndex = -1;
            cboNhaCungCap.DropDownWidth = Math.Max(360, rows.Rows.Cast<System.Data.DataRow>()
                .Select(r => TextRenderer.MeasureText(r["Name"].ToString(), cboNhaCungCap.Font).Width + 32)
                .DefaultIfEmpty(0).Max());
        }

        private void AddSupplier()
        {
            using var dialog = new Form
            {
                Text = "Thêm nhà cung cấp", StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                ClientSize = new Size(440, 315), Font = UIHelper.FontRegular, BackColor = UIHelper.BgMain
            };
            TextBox Field(string caption, int y, int max)
            {
                dialog.Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(20,y) });
                var field = new TextBox { MaxLength = max, Location = new Point(20,y+25), Width = 400 };
                dialog.Controls.Add(field);
                return field;
            }
            var name = Field("Tên nhà cung cấp *", 14, 100);
            var phone = Field("Số điện thoại", 86, 15);
            var address = Field("Địa chỉ", 158, 200);
            var save = new RoundedButton { Text = "Lưu và chọn" };
            var cancel = new RoundedButton { Text = "Hủy", DialogResult = DialogResult.Cancel };
            SalesStyle.ActionButton(save,true);
            SalesStyle.ActionButton(cancel);
            save.SetBounds(248,250,172,42);
            cancel.SetBounds(130,250,106,42);
            dialog.Controls.AddRange([save,cancel]);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            int id = 0;
            save.Click += (_,_) =>
            {
                try
                {
                    id = inventory.AddSupplier(name.Text,phone.Text,address.Text);
                    dialog.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) when (ex is InvalidOperationException or Microsoft.Data.SqlClient.SqlException)
                {
                    MessageBox.Show(dialog,DbHelper.Error(ex),dialog.Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try { LoadSuppliers(id); }
                catch (Microsoft.Data.SqlClient.SqlException) { MessageBox.Show(this,"Đã lưu nhà cung cấp. Hãy mở lại phiếu để tải danh sách."); }
            }
        }

        public dlgStockVoucher(Ingredient ingredient, bool isImport)
        {
            InitializeComponent();
            SalesStyle.DialogActions(lblHeaderTitle, btnHuy, btnXacNhan);
            _ingredient = ingredient;
            _isImport = isImport;

            Text = isImport ? "Phiếu nhập kho" : "Phiếu xuất kho";
            lblHeaderTitle.Text = isImport ? "📦 PHIẾU NHẬP KHO" : "📤 PHIẾU XUẤT KHO";
            lblHeaderSub.Text = $"[{ingredient.IngredientId}] {ingredient.IngredientName}";
            lblThongTinTon.Text = $"Tồn kho hiện tại: {ingredient.StockQuantity:N0} {ingredient.Unit}";
            lblDVT.Text = ingredient.Unit;

            txtNguoiThucHien.Text = Session.FullName;

            if (isImport)
            {
                pnlImport.Controls.Add(addSupplier);
                SalesStyle.ActionButton(addSupplier);
                addSupplier.Click += (_,_) => AddSupplier();
                LoadSuppliers();
                nudDonGia.Value = ingredient.ImportPrice > 0 ? ingredient.ImportPrice : 1000;
                btnXacNhan.Text = "Xác nhận nhập";
                btnXacNhan.BackColor = Color.FromArgb(85, 55, 34);
            }
            else
            {
                if (cboLyDoXuat.Items.Count > 0)
                {
                    cboLyDoXuat.SelectedIndex = 0;
                }

                nudSoLuong.Maximum = Math.Max(1000000, ingredient.StockQuantity);
                nudSoLuong.Value = nudSoLuong.Minimum;

                btnXacNhan.Text = "Xác nhận xuất";
                btnXacNhan.NormalBackColor = UIHelper.DangerRed;
                btnXacNhan.HoverBackColor = Color.FromArgb(180, 50, 40);
                btnXacNhan.DownBackColor = Color.FromArgb(160, 40, 30);
            }

            btnXacNhan.Click += BtnXacNhan_Click;
            CapNhatBoCucGiaoDien();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CapNhatBoCucGiaoDien();
        }

        private void CapNhatBoCucGiaoDien()
        {
            pnlBody.SuspendLayout();

            int contentWidth = pnlBody.ClientSize.Width > 100 ? pnlBody.ClientSize.Width - 48 : 416;

            // 1. Thẻ tồn kho hiện tại
            lblThongTinTon.Location = new Point(24, 14);
            lblThongTinTon.Size = new Size(contentWidth, 38);

            // 2. Số lượng nhập/xuất
            lblSoLuong.Location = new Point(24, lblThongTinTon.Bottom + 14);
            nudSoLuong.Location = new Point(24, lblSoLuong.Bottom + 6);
            nudSoLuong.Size = new Size(260, 28);
            lblDVT.Location = new Point(nudSoLuong.Right + 12, nudSoLuong.Top + (nudSoLuong.Height - lblDVT.Height) / 2);

            int currentY = nudSoLuong.Bottom + 16;

            if (_isImport)
            {
                pnlImport.Visible = true;
                pnlExport.Visible = false;

                lblDonGia.Location = new Point(0, 0);
                nudDonGia.Location = new Point(0, lblDonGia.Bottom + 6);
                nudDonGia.Size = new Size(contentWidth, 28);

                lblNhaCungCap.Location = new Point(0, nudDonGia.Bottom + 12);
                cboNhaCungCap.Location = new Point(0, lblNhaCungCap.Bottom + 6);
                int width = LogicalToDeviceUnits(90);
                cboNhaCungCap.Width = contentWidth - width - 8;
                addSupplier.SetBounds(contentWidth-width, cboNhaCungCap.Top, width, cboNhaCungCap.Height);

                pnlImport.Location = new Point(24, currentY);
                pnlImport.Size = new Size(contentWidth, cboNhaCungCap.Bottom + 4);

                currentY = pnlImport.Bottom + 14;
            }
            else
            {
                pnlImport.Visible = false;
                pnlExport.Visible = true;

                lblLyDo.Location = new Point(0, 0);
                cboLyDoXuat.Location = new Point(0, lblLyDo.Bottom + 6);
                cboLyDoXuat.Size = new Size(contentWidth, 28);

                pnlExport.Location = new Point(24, currentY);
                pnlExport.Size = new Size(contentWidth, cboLyDoXuat.Bottom + 4);

                currentY = pnlExport.Bottom + 14;
            }

            // 3. Người thực hiện
            lblNguoiThucHien.Location = new Point(24, currentY);
            txtNguoiThucHien.Location = new Point(24, lblNguoiThucHien.Bottom + 6);
            txtNguoiThucHien.Size = new Size(contentWidth, 28);

            currentY = txtNguoiThucHien.Bottom + 14;

            // 4. Ghi chú
            lblGhiChu.Location = new Point(24, currentY);
            txtGhiChu.Location = new Point(24, lblGhiChu.Bottom + 6);
            txtGhiChu.Size = new Size(contentWidth, 68);

            currentY = txtGhiChu.Bottom + 18;

            pnlBody.ResumeLayout(true);

            // Điều chỉnh chiều cao form vừa vặn, không bị co giật hay tràn khung
            int totalFormHeight = pnlHeader.Height + currentY + pnlFooter.Height + 10;
            ClientSize = new Size(480, Math.Max(_isImport ? 570 : 510, totalFormHeight));
        }

        private void BtnXacNhan_Click(object? sender, EventArgs e)
        {
            if (nudSoLuong.Value <= 0)
            {
                MessageHelper.ShowWarning("Vui lòng nhập số lượng lớn hơn 0!", "Thông báo");
                nudSoLuong.Focus();
                return;
            }

            if (!_isImport)
            {
                if (nudSoLuong.Value > _ingredient.StockQuantity)
                {
                    MessageHelper.ShowWarning("Số lượng xuất vượt tồn kho hiện tại.", "Xuất kho");
                    nudSoLuong.Focus();
                    return;
                }

                if (cboLyDoXuat.SelectedIndex < 0)
                {
                    MessageHelper.ShowWarning("Vui lòng chọn lý do xuất kho!", "Thông báo");
                    cboLyDoXuat.Focus();
                    return;
                }
            }

            if (_isImport && SupplierId <= 0)
            {
                MessageHelper.ShowWarning("Chọn nhà cung cấp hoặc nhấn + Thêm để tạo mới.", "Nhập kho");
                cboNhaCungCap.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNguoiThucHien.Text))
            {
                MessageHelper.ShowWarning("Vui lòng nhập tên người thực hiện!", "Thông báo");
                txtNguoiThucHien.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
