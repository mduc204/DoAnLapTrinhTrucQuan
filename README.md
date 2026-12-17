Đồ án Lập trình trực quan - LTTQ Cafe

Hệ thống quản lý quán cafe (Windows Forms .NET 10).

Nhánh feature/m01-quanlymon

Phân hệ Quản lý món và Định lượng nguyên liệu (M01):

Danh sách món: Xem danh sách, tìm kiếm món, lọc theo danh mục và trạng thái (đang bán / tạm ngưng).
Thao tác món: Thêm món mới (FormThemMon), sửa thông tin món, bật/tắt tạm ngưng bán.
Định lượng (BOM): Chọn nguyên liệu từ kho (FormChonNguyenLieu), nhập định lượng, tự tính giá vốn và % lãi.
Xuất file: Xuất danh sách món ra file Excel/CSV.

## Cơ sở dữ liệu

Chạy từ thư mục gốc bằng PowerShell với SQL Server và Windows Authentication.
Sao lưu trước khi nâng cấp. Đóng các phiên ứng dụng cũ trong lúc chuyển đổi.

- Cài mới trên database trống bằng `sqlcmd -S localhost -E -C -b -i DB/Database_Schema.sql`. Nếu thư mục dữ liệu SQL Server bị nén, tạo trước MocCafeDB trống trong thư mục không nén.
- Với bản 19 bảng ban đầu, chạy `sqlcmd -S localhost -E -C -b -d MocCafeDB -i DB/Sales.sql`.
- Với bản 29 bảng mẫu, chạy `sqlcmd -S localhost -E -C -b -d MocCafeDB -i DB/Migrate29.sql`. Script chỉ dành cho bộ mẫu đã đối chiếu, dừng nếu Orders hoặc Inventories có giao dịch. Kiểm tra ánh xạ trong script trước khi dùng trên máy khác.
- Nếu Area đã có cột MapArea và chỉ còn 19 bảng, không cần chạy lại.

Món và kho dùng MenuItem, Recipe và Ingredient. POS dùng Area, DiningTable, SaleOrder, SaleOrderDetail, Payment và Invoice. Voucher được kiểm tra lại khi lưu và trừ lượt khi thanh toán.

Khi gộp dữ liệu mẫu, các mã nguyên liệu cũ NL001, NL002, NL008, NL014, NL016 lần lượt thành NL036–NL040. Công thức Blend dùng CF02B. Món trùng tên và giá giữ bản MenuItem, kể cả CF05 tương ứng PM02. Bàn B01–B03 trong DiningTable cũ thành LB01–LB03 để giữ mã POS. Bàn đặt trước được khóa, bàn có khách nhưng thiếu đơn mở được chuyển sang chờ dọn.
