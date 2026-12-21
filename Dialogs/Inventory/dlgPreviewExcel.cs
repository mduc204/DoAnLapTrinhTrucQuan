using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Inventory;

namespace DoAnLapTrinhTrucQuan.Forms
{
    public partial class dlgPreviewExcel : Form
    {
        public dlgPreviewExcel(string title, string subtitle, List<Ingredient> Ingredient)
        {
            InitializeComponent();

            lblTitle.Text = title;
            lblSubtitle.Text = subtitle;
            lblCount.Text = $"Tổng cộng: {Ingredient.Count} nguyên liệu";

            SetupGrid(Ingredient);
            btnDong.Click += (s, e) => Close();
        }

        private void SetupGrid(List<Ingredient> Ingredient)
        {
            UIHelper.StyleDataGridView(dgvPreview);
            dgvPreview.ScrollBars = ScrollBars.Vertical;
            dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreview.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPreview.ColumnHeadersHeight = 42;
            dgvPreview.CellPainting += DgvPreview_CellPainting;

            dgvPreview.Columns.Clear();
            dgvPreview.Columns.Add("colMa", "MÃ NL");
            dgvPreview.Columns.Add("colTen", "TÊN NGUYÊN LIỆU");
            dgvPreview.Columns.Add("colNhom", "NHÓM");
            dgvPreview.Columns.Add("colDVT", "ĐƠN VỊ TÍNH");
            dgvPreview.Columns.Add("colTon", "TỒN KHO");
            dgvPreview.Columns.Add("colMin", "TỐI THIỂU");
            dgvPreview.Columns.Add("colGia", "ĐƠN GIÁ NHẬP");
            dgvPreview.Columns.Add("colTrangThai", "TRẠNG THÁI");

            dgvPreview.Columns["colMa"].FillWeight = 10;
            dgvPreview.Columns["colMa"].MinimumWidth = 80;
            dgvPreview.Columns["colMa"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colMa"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colTen"].FillWeight = 28;
            dgvPreview.Columns["colTen"].MinimumWidth = 200;
            dgvPreview.Columns["colTen"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvPreview.Columns["colNhom"].FillWeight = 11;
            dgvPreview.Columns["colNhom"].MinimumWidth = 90;
            dgvPreview.Columns["colNhom"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colNhom"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colDVT"].FillWeight = 11;
            dgvPreview.Columns["colDVT"].MinimumWidth = 95;
            dgvPreview.Columns["colDVT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colDVT"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colTon"].FillWeight = 10;
            dgvPreview.Columns["colTon"].MinimumWidth = 85;
            dgvPreview.Columns["colTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colTon"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colMin"].FillWeight = 10;
            dgvPreview.Columns["colMin"].MinimumWidth = 85;
            dgvPreview.Columns["colMin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colMin"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colGia"].FillWeight = 12;
            dgvPreview.Columns["colGia"].MinimumWidth = 105;
            dgvPreview.Columns["colGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colGia"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvPreview.Columns["colTrangThai"].FillWeight = 13;
            dgvPreview.Columns["colTrangThai"].MinimumWidth = 120;
            dgvPreview.Columns["colTrangThai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPreview.Columns["colTrangThai"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (var ing in Ingredient)
            {
                dgvPreview.Rows.Add(
                    ing.IngredientId,
                    ing.IngredientName,
                    ing.GroupName,
                    ing.Unit,
                    ing.StockQuantity.ToString("#,##0"),
                    ing.MinStock.ToString("#,##0"),
                    $"{ing.ImportPrice:#,##0} đ",
                    ing.StockStatus
                );
            }
        }

        private void DgvPreview_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvPreview.Columns[e.ColumnIndex].Name != "colTrangThai")
                return;

            string status = e.FormattedValue?.ToString() ?? string.Empty;
            Color background = status switch
            {
                "An toàn" => UIHelper.BadgeGreenBg,
                "Sắp hết" => UIHelper.BadgeOrangeBg,
                "Hết hàng" => UIHelper.BadgeRedBg,
                _ => UIHelper.BadgeGrayBg
            };
            Color foreground = status switch
            {
                "An toàn" => UIHelper.BadgeGreenText,
                "Sắp hết" => UIHelper.BadgeOrangeText,
                "Hết hàng" => UIHelper.BadgeRedText,
                _ => UIHelper.BadgeGrayText
            };

            e.PaintBackground(e.CellBounds, true);
            UIHelper.DrawStatusBadge(e.Graphics, e.CellBounds, status, background, foreground, foreground);
            e.Handled = true;
        }
    }
}
