using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using DoAnLapTrinhTrucQuan.Models.Account;
using DoAnLapTrinhTrucQuan.Models.Catalog;
using DoAnLapTrinhTrucQuan.Models.Inventory;

namespace DoAnLapTrinhTrucQuan.Helpers
{
    /// <summary>
    /// Tiện ích đọc và ghi tệp Excel chuẩn (.xlsx) sử dụng thư viện ClosedXML
    /// </summary>
    public static class ExcelHelper
    {
        internal static void FormatReportSheet(IXLWorksheet sheet, string title, string period, params string[] headers)
        {
            int columns = headers.Length;
            int last = Math.Max(4, sheet.LastRowUsed()?.RowNumber() ?? 4);
            var coffee = XLColor.FromArgb(111, 78, 55);
            var cream = XLColor.FromArgb(246, 239, 230);
            sheet.ShowGridLines = false;
            sheet.Range(1, 1, 1, columns).Merge().Value = title + " - MỘC CAFE";
            sheet.Range(2, 1, 2, columns).Merge().Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}  |  Người xuất: {Session.FullName}";
            sheet.Range(3, 1, 3, columns).Merge().Value = period;
            var heading = sheet.Range(1, 1, 3, columns);
            heading.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            heading.Style.Font.FontColor = coffee;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(1, 1).Style.Font.FontSize = 14;
            sheet.Row(1).Height = 34;
            sheet.Rows(2, last).Height = 22;
            sheet.Row(4).Height = 28;
            for (int i = 0; i < columns; i++)
                sheet.Cell(4, i + 1).Value = headers[i];
            var header = sheet.Range(4, 1, 4, columns);
            header.Style.Fill.BackgroundColor = coffee;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Font.Bold = true;
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            sheet.Range(1, 1, last, columns).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            for (int row = 6; row <= last; row += 2)
                sheet.Range(row, 1, row, columns).Style.Fill.BackgroundColor = cream;
            sheet.SheetView.FreezeRows(4);
            sheet.PageSetup.FitToPages(1, 0);
        }

        /// <summary>
        /// Xuất danh sách nguyên liệu ra tệp Excel (.xlsx) với định dạng bảng Mộc Cafe chuyên nghiệp
        /// </summary>
        public static bool ExportIngredientToExcel(string filePath, IEnumerable<Ingredient> Ingredient, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("NguyenLieu_MocCafe");
                    ws.ShowGridLines = true;

                    // Tiêu đề lớn
                    ws.Cell("A1").Value = "BẢNG THỐNG KÊ TỒN KHO NGUYÊN LIỆU - MỘC CAFE";
                    ws.Range("A1:I1").Merge();
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 14;
                    ws.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(111, 78, 55);
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Row(1).Height = 35;

                    ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Người lập: Nguyễn Văn Hưng (Quản lý ca)";
                    ws.Range("A2:I2").Merge();
                    ws.Cell("A2").Style.Font.Italic = true;
                    ws.Cell("A2").Style.Font.FontSize = 9.5;
                    ws.Cell("A2").Style.Font.FontColor = XLColor.FromArgb(126, 110, 101);
                    ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Row(2).Height = 20;

                    // Header cột
                    string[] headers = {
                        "MÃ NL", "TÊN NGUYÊN LIỆU", "NHÓM", "ĐƠN VỊ TÍNH",
                        "TỒN KHO", "MỨC TỐI THIỂU", "ĐƠN GIÁ NHẬP", "VỊ TRÍ KHO", "TRẠNG THÁI"
                    };

                    int headerRow = 4;
                    ws.Row(headerRow).Height = 28;

                    for (int c = 0; c < headers.Length; c++)
                    {
                        var cell = ws.Cell(headerRow, c + 1);
                        cell.Value = headers[c];
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 10;
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(111, 78, 55); // Nâu cà phê
                        cell.Style.Alignment.Horizontal = (c == 0 || c == 3 || c == 8)
                            ? XLAlignmentHorizontalValues.Center
                            : (c == 4 || c == 5 || c == 6)
                                ? XLAlignmentHorizontalValues.Right
                                : XLAlignmentHorizontalValues.Left;
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(85, 55, 34);
                    }

                    // Dữ liệu
                    int currentRow = headerRow + 1;
                    foreach (var ing in Ingredient)
                    {
                        ws.Row(currentRow).Height = 22;

                        ws.Cell(currentRow, 1).Value = ing.IngredientId;
                        ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        ws.Cell(currentRow, 1).Style.Font.Bold = true;

                        ws.Cell(currentRow, 2).Value = ing.IngredientName;
                        ws.Cell(currentRow, 3).Value = ing.GroupName;

                        ws.Cell(currentRow, 4).Value = ing.Unit;
                        ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(currentRow, 5).Value = (double)ing.StockQuantity;
                        ws.Cell(currentRow, 5).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        if (ing.StockQuantity <= 0)
                        {
                            ws.Cell(currentRow, 5).Style.Font.FontColor = XLColor.FromArgb(211, 47, 47);
                            ws.Cell(currentRow, 5).Style.Font.Bold = true;
                        }
                        else if (ing.StockQuantity <= ing.MinStock)
                        {
                            ws.Cell(currentRow, 5).Style.Font.FontColor = XLColor.FromArgb(217, 119, 6);
                            ws.Cell(currentRow, 5).Style.Font.Bold = true;
                        }

                        ws.Cell(currentRow, 6).Value = (double)ing.MinStock;
                        ws.Cell(currentRow, 6).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(currentRow, 7).Value = (double)ing.ImportPrice;
                        ws.Cell(currentRow, 7).Style.NumberFormat.Format = "#,##0 \"đ\"";
                        ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(currentRow, 8).Value = ing.WarehouseLocation;

                        ws.Cell(currentRow, 9).Value = ing.StockStatus;
                        ws.Cell(currentRow, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        // Tô màu dòng so le
                        var rowRange = ws.Range(currentRow, 1, currentRow, 9);
                        if (currentRow % 2 == 1)
                        {
                            rowRange.Style.Fill.BackgroundColor = XLColor.FromArgb(253, 250, 246);
                        }
                        rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        rowRange.Style.Border.InsideBorderColor = XLColor.FromArgb(240, 235, 230);
                        rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        rowRange.Style.Border.OutsideBorderColor = XLColor.FromArgb(232, 223, 213);
                        rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        currentRow++;
                    }

                    // Tự động căn chỉnh độ rộng các cột
                    ws.Columns().AdjustToContents();
                    for (int i = 1; i <= 9; i++)
                    {
                        ws.Column(i).Width = Math.Max(ws.Column(i).Width + 4, 12);
                    }

                    workbook.SaveAs(filePath);
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Tạo tệp mẫu Excel (.xlsx) chuẩn để người dùng nhập liệu danh sách nguyên liệu
        /// </summary>
        public static bool GenerateTemplateExcel(string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Mau_Nhap_NguyenLieu");
                    ws.ShowGridLines = true;

                    // Tiêu đề mẫu
                    ws.Cell("A1").Value = "MẪU NHẬP DANH SÁCH NGUYÊN LIỆU - MỘC CAFE";
                    ws.Range("A1:G1").Merge();
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 13;
                    ws.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(111, 78, 55);
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Row(1).Height = 30;

                    ws.Cell("A2").Value = "Lưu ý: Các cột đánh dấu (*) là bắt buộc. Mã nguyên liệu để trống sẽ được hệ thống tự động sinh tiếp theo.";
                    ws.Range("A2:G2").Merge();
                    ws.Cell("A2").Style.Font.Italic = true;
                    ws.Cell("A2").Style.Font.FontSize = 9;
                    ws.Cell("A2").Style.Font.FontColor = XLColor.FromArgb(180, 83, 9);
                    ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Row(2).Height = 20;

                    // Header cột
                    string[] headers = {
                        "MÃ NL", "TÊN NGUYÊN LIỆU (*)", "NHÓM (*)", "ĐƠN VỊ TÍNH (*)",
                        "TỒN BAN ĐẦU (*)", "MỨC TỐI THIỂU (*)", "GIÁ VỐN / ĐƠN VỊ (*)"
                    };

                    int headerRow = 4;
                    ws.Row(headerRow).Height = 26;

                    for (int c = 0; c < headers.Length; c++)
                    {
                        var cell = ws.Cell(headerRow, c + 1);
                        cell.Value = headers[c];
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontSize = 9.5;
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(111, 78, 55);
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(85, 55, 34);
                    }

                    // 3 Dòng dữ liệu mẫu
                    var sampleData = new[]
                    {
                        new { Ma = "NL040", Ten = "Hạt Macca sấy nứt vỏ Đắk Lắk", Nhom = "Topping", DVT = "gram (g)", Ton = 500, Min = 200, Gia = 280 },
                        new { Ma = "NL041", Ten = "Bột Matcha Uji Shizuoka", Nhom = "Bột", DVT = "gram (g)", Ton = 1000, Min = 300, Gia = 450 },
                        new { Ma = "NL042", Ten = "Syrup Monin Vani Pháp chai 700ml", Nhom = "Syrup", DVT = "chai", Ton = 6, Min = 2, Gia = 195000 }
                    };

                    int r = headerRow + 1;
                    foreach (var s in sampleData)
                    {
                        ws.Row(r).Height = 22;
                        ws.Cell(r, 1).Value = s.Ma;
                        ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(r, 2).Value = s.Ten;
                        ws.Cell(r, 3).Value = s.Nhom;

                        ws.Cell(r, 4).Value = s.DVT;
                        ws.Cell(r, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(r, 5).Value = s.Ton;
                        ws.Cell(r, 5).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(r, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(r, 6).Value = s.Min;
                        ws.Cell(r, 6).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(r, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell(r, 7).Value = s.Gia;
                        ws.Cell(r, 7).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(r, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        var rowRange = ws.Range(r, 1, r, 7);
                        rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        rowRange.Style.Border.InsideBorderColor = XLColor.FromArgb(240, 235, 230);
                        rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        rowRange.Style.Border.OutsideBorderColor = XLColor.FromArgb(232, 223, 213);

                        r++;
                    }

                    ws.Columns().AdjustToContents();
                    for (int i = 1; i <= 7; i++)
                    {
                        ws.Column(i).Width = Math.Max(ws.Column(i).Width + 4, 15);
                    }

                    workbook.SaveAs(filePath);
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Đọc và chuyển đổi danh sách nguyên liệu từ tệp Excel (.xlsx)
        /// </summary>
        public static bool ImportIngredientFromExcel(string filePath, out List<Ingredient> importedList, out string errorMessage)
        {
            importedList = new List<Ingredient>();
            errorMessage = string.Empty;

            if (!File.Exists(filePath))
            {
                errorMessage = "Tệp không tồn tại!";
                return false;
            }

            try
            {
                using (var workbook = new XLWorkbook(filePath))
                {
                    var ws = workbook.Worksheets.FirstOrDefault();
                    if (ws == null)
                    {
                        errorMessage = "Tệp Excel không chứa sheet dữ liệu nào!";
                        return false;
                    }

                    // Tìm đúng dòng Header (dòng có nhiều ô tiêu đề cột nhất, tránh nhầm dòng tiêu đề lớn gộp ô)
                    int headerRow = -1;
                    int bestScore = 0;
                    int maxScanRow = Math.Min(15, ws.LastRowUsed()?.RowNumber() ?? 10);
                    for (int r = 1; r <= maxScanRow; r++)
                    {
                        int score = 0;
                        var usedCols = new HashSet<string>();
                        for (int c = 1; c <= 15; c++)
                        {
                            var cell = ws.Cell(r, c);
                            if (cell.IsMerged() && cell.MergedRange().ColumnCount() > 1)
                                continue;

                            string val = cell.GetString().Trim().ToUpperInvariant();
                            if (string.IsNullOrEmpty(val)) continue;

                            if (val.Contains("MÃ") && usedCols.Add("MA")) score++;
                            else if ((val.Contains("TÊN NGUYÊN") || val == "TÊN NL" || val.StartsWith("TÊN")) && usedCols.Add("TEN")) score++;
                            else if (val.Contains("NHÓM") && usedCols.Add("NHOM")) score++;
                            else if ((val.Contains("ĐƠN VỊ") || val.Contains("ĐVT")) && usedCols.Add("DVT")) score++;
                            else if (val.Contains("TỒN") && usedCols.Add("TON")) score++;
                            else if ((val.Contains("TỐI THIỂU") || val.Contains("ĐỊNH MỨC")) && usedCols.Add("MIN")) score++;
                            else if ((val.Contains("GIÁ") || val.Contains("VỐN")) && usedCols.Add("GIA")) score++;
                        }

                        if (score >= 3 && score > bestScore)
                        {
                            bestScore = score;
                            headerRow = r;
                        }
                    }

                    if (headerRow == -1)
                    {
                        errorMessage = "Không tìm thấy tiêu đề cột nguyên liệu. Hãy dùng tệp mẫu.";
                        return false;
                    }

                    // Xác định vị trí các cột
                    int colMa = -1, colTen = -1, colNhom = -1, colDVT = -1, colTon = -1, colMin = -1, colGia = -1;

                    for (int c = 1; c <= 15; c++)
                    {
                        string headerText = ws.Cell(headerRow, c).GetString().Trim().ToUpperInvariant();
                        if (string.IsNullOrEmpty(headerText)) continue;

                        if (colMa == -1 && headerText.Contains("MÃ")) colMa = c;
                        else if (colTen == -1 && headerText.Contains("TÊN")) colTen = c;
                        else if (colNhom == -1 && headerText.Contains("NHÓM")) colNhom = c;
                        else if (headerText.Contains("GIÁ") || headerText.Contains("VỐN")) colGia = c;
                        else if (headerText.Contains("ĐƠN VỊ") || headerText.Contains("ĐVT")) colDVT = c;
                        else if (colTon == -1 && headerText.Contains("TỒN")) colTon = c;
                        else if (colMin == -1 && (headerText.Contains("TỐI THIỂU") || headerText.Contains("ĐỊNH MỨC"))) colMin = c;
                    }

                    var missing = new List<string>();
                    if (colTen < 0) missing.Add("Tên nguyên liệu");
                    if (colNhom < 0) missing.Add("Nhóm");
                    if (colDVT < 0) missing.Add("Đơn vị tính");
                    if (colTon < 0) missing.Add("Tồn kho");
                    if (colMin < 0) missing.Add("Mức tối thiểu");
                    if (colGia < 0) missing.Add("Giá vốn");
                    if (missing.Count > 0)
                    {
                        errorMessage = "Thiếu cột bắt buộc: " + string.Join(", ", missing);
                        return false;
                    }

                    var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var errors = new List<string>();
                    var validRows = new List<Ingredient>();
                    int lastRow = ws.LastRowUsed()?.RowNumber() ?? headerRow;
                    for (int r = headerRow + 1; r <= lastRow; r++)
                    {
                        if (ws.Row(r).IsEmpty()) continue;
                        string tenNL = ws.Cell(r, colTen).GetString().Trim();
                        string maNL = colMa > 0 ? ws.Cell(r, colMa).GetString().Trim() : "";
                        string nhom = ws.Cell(r, colNhom).GetString().Trim();
                        string dvt = ws.Cell(r, colDVT).GetString().Trim();

                        int before = errors.Count;
                        if (maNL.Length > 0 && !codes.Add(maNL)) errors.Add($"Dòng {r}: trùng mã {maNL}.");
                        if (tenNL.Length == 0) errors.Add($"Dòng {r}: thiếu tên nguyên liệu.");
                        if (nhom.Length == 0) errors.Add($"Dòng {r}: thiếu nhóm.");
                        if (dvt.Length == 0) errors.Add($"Dòng {r}: thiếu đơn vị tính.");
                        decimal tonKho = ParseDecimalCell(ws.Cell(r, colTon), -1);
                        decimal minStock = ParseDecimalCell(ws.Cell(r, colMin), -1);
                        decimal giaVon = ParseDecimalCell(ws.Cell(r, colGia), -1);
                        if (tonKho < 0) errors.Add($"Dòng {r}: tồn kho phải là số không âm.");
                        if (minStock < 0) errors.Add($"Dòng {r}: mức tối thiểu phải là số không âm.");
                        if (giaVon < 0) errors.Add($"Dòng {r}: giá vốn phải là số không âm.");
                        if (errors.Count > before) continue;

                        var ing = new Ingredient
                        {
                            IngredientId = maNL,
                            IngredientName = tenNL,
                            GroupName = nhom,
                            Unit = dvt,
                            StockQuantity = tonKho,
                            MinStock = minStock,
                            ImportPrice = giaVon,
                            WarehouseLocation = "Kho quầy Bar",
                            IsActive = true
                        };

                        validRows.Add(ing);
                    }

                    if (errors.Count > 0)
                    {
                        errorMessage = string.Join(Environment.NewLine, errors.Take(10));
                        if (errors.Count > 10) errorMessage += $"\nCòn {errors.Count - 10} lỗi khác.";
                        return false;
                    }

                    importedList = validRows;
                    if (importedList.Count == 0)
                    {
                        errorMessage = "Không tìm thấy dòng nguyên liệu hợp lệ nào trong tệp Excel!";
                        return false;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static void ExportProductsToExcel(string path, IReadOnlyList<Product> products)
        {
            using var book = new XLWorkbook();
            var sheet = book.AddWorksheet("Danh sách món");
            int row = 5;
            foreach (var product in products)
            {
                sheet.Cell(row, 1).Value = product.ProductId;
                sheet.Cell(row, 2).Value = product.ProductName;
                sheet.Cell(row, 3).Value = product.CategoryName;
                sheet.Cell(row, 4).Value = product.Price;
                sheet.Cell(row, 5).Value = product.CostPrice;
                sheet.Cell(row, 6).Value = product.ProfitMargin / 100m;
                sheet.Cell(row, 7).Value = product.Status;
                row++;
            }

            FormatReportSheet(sheet, "DANH SÁCH MÓN", $"{products.Count} món",
                "Mã món", "Tên món", "Danh mục", "Giá bán (đ)", "Giá vốn (đ)", "Tỷ lệ lãi", "Trạng thái");
            sheet.Columns(4, 5).Style.NumberFormat.Format = "#,##0";
            sheet.Column(6).Style.NumberFormat.Format = "0%";
            sheet.Columns(1, 7).AdjustToContents(4, row - 1, 16, 80);
            book.SaveAs(path);
        }

        public static bool ExportVouchersToExcel(string filePath, IEnumerable<Voucher> vouchers, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Voucher_MocCafe");
                ws.ShowGridLines = true;

                ws.Cell("A1").Value = "DANH SÁCH VOUCHER & KHUYẾN MÃI - MỘC CAFE";
                ws.Range("A1:I1").Merge();
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 14;
                ws.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(111, 78, 55);
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Row(1).Height = 34;

                ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Người xuất: {Session.FullName}";
                ws.Range("A2:I2").Merge();
                ws.Cell("A2").Style.Font.Italic = true;
                ws.Cell("A2").Style.Font.FontSize = 9.5;
                ws.Cell("A2").Style.Font.FontColor = XLColor.FromArgb(126, 110, 101);
                ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(2).Height = 20;

                string[] headers = {
                    "MÃ VOUCHER", "TÊN CHƯƠNG TRÌNH", "LOẠI GIẢM", "GIÁ TRỊ GIẢM",
                    "GIẢM TỐI ĐA", "ĐƠN TỐI THIỂU", "LƯỢT DÙNG", "THỜI GIAN", "TRẠNG THÁI"
                };

                int headerRow = 4;
                ws.Row(headerRow).Height = 28;
                for (int c = 0; c < headers.Length; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = headers[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontSize = 10;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(111, 78, 55);
                    cell.Style.Alignment.Horizontal = c == 1 ? XLAlignmentHorizontalValues.Left : XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(85, 55, 34);
                }

                int currentRow = headerRow + 1;
                foreach (var v in vouchers)
                {
                    ws.Row(currentRow).Height = 22;

                    ws.Cell(currentRow, 1).Value = v.VoucherCode;
                    ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(currentRow, 1).Style.Font.Bold = true;

                    ws.Cell(currentRow, 2).Value = v.ProgramName;

                    ws.Cell(currentRow, 3).Value = v.DiscountType == "PhanTram" ? "Phần trăm (%)" : "Tiền mặt (VNĐ)";
                    ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 4).Value = v.DiscountType == "PhanTram" ? $"{v.DiscountValue:0.##}%" : $"{v.DiscountValue:#,##0} đ";
                    ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 5).Value = v.MaxDiscount > 0 ? $"{v.MaxDiscount:#,##0} đ" : "Không giới hạn";
                    ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 6).Value = v.MinOrder > 0 ? $"{v.MinOrder:#,##0} đ" : "0 đ";
                    ws.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 7).Value = v.TotalUsage > 0 ? $"{v.UsedCount} / {v.TotalUsage}" : $"{v.UsedCount} / ∞";
                    ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 8).Value = $"{v.StartDate:dd/MM/yyyy} - {v.EndDate:dd/MM/yyyy}";
                    ws.Cell(currentRow, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 9).Value = v.Status;
                    ws.Cell(currentRow, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    var rowRange = ws.Range(currentRow, 1, currentRow, 9);
                    if (currentRow % 2 == 1)
                        rowRange.Style.Fill.BackgroundColor = XLColor.FromArgb(253, 250, 246);
                    rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.InsideBorderColor = XLColor.FromArgb(240, 235, 230);
                    rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.OutsideBorderColor = XLColor.FromArgb(232, 223, 213);
                    rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    currentRow++;
                }

                ws.Columns().AdjustToContents();
                for (int i = 1; i <= 9; i++)
                    ws.Column(i).Width = Math.Max(ws.Column(i).Width + 4, 14);

                workbook.SaveAs(filePath);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool ExportEmployeesToExcel(string filePath, IEnumerable<EmployeeAccount> employees, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("NhanVien_MocCafe");
                ws.ShowGridLines = true;

                ws.Cell("A1").Value = "DANH SÁCH NHÂN VIÊN - MỘC CAFE";
                ws.Range("A1:I1").Merge();
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 14;
                ws.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(111, 78, 55);
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Row(1).Height = 34;

                ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Người xuất: {Session.FullName}";
                ws.Range("A2:I2").Merge();
                ws.Cell("A2").Style.Font.Italic = true;
                ws.Cell("A2").Style.Font.FontSize = 9.5;
                ws.Cell("A2").Style.Font.FontColor = XLColor.FromArgb(126, 110, 101);
                ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(2).Height = 20;

                string[] headers = {
                    "MÃ NV", "HỌ VÀ TÊN", "TÊN ĐĂNG NHẬP", "VAI TRÒ",
                    "SỐ ĐIỆN THOẠI", "EMAIL", "NGÀY VÀO LÀM", "ĐỊA CHỈ", "TRẠNG THÁI"
                };

                int headerRow = 4;
                ws.Row(headerRow).Height = 28;
                for (int c = 0; c < headers.Length; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = headers[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontSize = 10;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(111, 78, 55);
                    cell.Style.Alignment.Horizontal = (c == 1 || c == 5 || c == 7) ? XLAlignmentHorizontalValues.Left : XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(85, 55, 34);
                }

                int currentRow = headerRow + 1;
                foreach (var emp in employees)
                {
                    ws.Row(currentRow).Height = 22;

                    ws.Cell(currentRow, 1).Value = emp.Code.ToUpperInvariant();
                    ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(currentRow, 1).Style.Font.Bold = true;

                    ws.Cell(currentRow, 2).Value = emp.FullName;

                    ws.Cell(currentRow, 3).Value = emp.Username;
                    ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 4).Value = emp.RoleName;
                    ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 5).Value = emp.Phone;
                    ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 6).Value = emp.Email;

                    ws.Cell(currentRow, 7).Value = emp.HireDate.HasValue ? emp.HireDate.Value.ToString("dd/MM/yyyy") : "";
                    ws.Cell(currentRow, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 8).Value = emp.Address;

                    ws.Cell(currentRow, 9).Value = emp.IsActive ? "Đang làm việc" : "Tạm khóa";
                    ws.Cell(currentRow, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    var rowRange = ws.Range(currentRow, 1, currentRow, 9);
                    if (currentRow % 2 == 1)
                        rowRange.Style.Fill.BackgroundColor = XLColor.FromArgb(253, 250, 246);
                    rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.InsideBorderColor = XLColor.FromArgb(240, 235, 230);
                    rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.OutsideBorderColor = XLColor.FromArgb(232, 223, 213);
                    rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    currentRow++;
                }

                ws.Columns().AdjustToContents();
                for (int i = 1; i <= 9; i++)
                    ws.Column(i).Width = Math.Max(ws.Column(i).Width + 4, 14);

                workbook.SaveAs(filePath);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool ExportTablesToExcel(string filePath, IEnumerable<(string Code, string Name, string Area, string TableType, int Seats, int MaxSeats, string Status)> tables, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("KhuVuc_Ban_MocCafe");
                ws.ShowGridLines = true;

                ws.Cell("A1").Value = "DANH SÁCH KHU VỰC & BÀN - MỘC CAFE";
                ws.Range("A1:F1").Merge();
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 14;
                ws.Cell("A1").Style.Font.FontColor = XLColor.FromArgb(111, 78, 55);
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Row(1).Height = 34;

                ws.Cell("A2").Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Người xuất: {Session.FullName}";
                ws.Range("A2:F2").Merge();
                ws.Cell("A2").Style.Font.Italic = true;
                ws.Cell("A2").Style.Font.FontSize = 9.5;
                ws.Cell("A2").Style.Font.FontColor = XLColor.FromArgb(126, 110, 101);
                ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(2).Height = 20;

                string[] headers = { "MÃ BÀN", "TÊN HIỂN THỊ", "KHU VỰC", "LOẠI BÀN", "SỨC CHỨA", "TRẠNG THÁI" };
                int headerRow = 4;
                ws.Row(headerRow).Height = 28;
                for (int c = 0; c < headers.Length; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = headers[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontSize = 10;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(111, 78, 55);
                    cell.Style.Alignment.Horizontal = c == 1 ? XLAlignmentHorizontalValues.Left : XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(85, 55, 34);
                }

                int currentRow = headerRow + 1;
                foreach (var t in tables)
                {
                    ws.Row(currentRow).Height = 22;

                    ws.Cell(currentRow, 1).Value = t.Code;
                    ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(currentRow, 1).Style.Font.Bold = true;

                    ws.Cell(currentRow, 2).Value = t.Name;

                    ws.Cell(currentRow, 3).Value = t.Area;
                    ws.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 4).Value = t.TableType;
                    ws.Cell(currentRow, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 5).Value = $"{t.Seats} chỗ";
                    ws.Cell(currentRow, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(currentRow, 6).Value = t.Status;
                    ws.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    var rowRange = ws.Range(currentRow, 1, currentRow, 6);
                    if (currentRow % 2 == 1)
                        rowRange.Style.Fill.BackgroundColor = XLColor.FromArgb(253, 250, 246);
                    rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.InsideBorderColor = XLColor.FromArgb(240, 235, 230);
                    rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    rowRange.Style.Border.OutsideBorderColor = XLColor.FromArgb(232, 223, 213);
                    rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    currentRow++;
                }

                ws.Columns().AdjustToContents();
                for (int i = 1; i <= 6; i++)
                    ws.Column(i).Width = Math.Max(ws.Column(i).Width + 4, 14);

                workbook.SaveAs(filePath);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private static decimal ParseDecimalCell(IXLCell cell, decimal defaultValue)
        {
            if (cell == null || cell.IsEmpty()) return defaultValue;
            if (cell.TryGetValue(out double numericValue))
            {
                return (decimal)numericValue;
            }

            string raw = cell.GetString()
                .Replace("đ", "", StringComparison.OrdinalIgnoreCase)
                .Replace("VND", "", StringComparison.OrdinalIgnoreCase)
                .Replace(",", "")
                .Replace(".", "")
                .Trim();

            return decimal.TryParse(raw, out decimal parsed) ? parsed : defaultValue;
        }
    }
}
