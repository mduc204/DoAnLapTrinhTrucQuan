Đồ án Lập trình trực quan - LTTQ Cafe

Hệ thống quản lý quán cafe (Windows Forms .NET 10).

## Gửi OTP khi quên mật khẩu

1. Dùng tài khoản Gmail dành cho cửa hàng. Bật xác minh hai bước rồi [tạo mật khẩu ứng dụng Google](https://myaccount.google.com/apppasswords). Một số tài khoản tổ chức có thể bị giới hạn bởi quản trị viên.
2. Mở PowerShell tại thư mục dự án bằng tài khoản Windows chạy ứng dụng. Chạy `.\Configure-Gmail.ps1`, nhập địa chỉ gửi và mật khẩu ứng dụng 16 ký tự. Không dùng mật khẩu đăng nhập Gmail.
3. Kiểm tra nhân viên có email đã đăng ký và tài khoản đang hoạt động. Tại màn hình đăng nhập, chọn **Quên mật khẩu**, nhập tên đăng nhập và email. Kiểm tra cả thư rác nếu chưa nhận được mã.

Ứng dụng dùng SMTP qua STARTTLS trên `smtp.gmail.com` cổng 587. Cấu hình nằm tại `%LOCALAPPDATA%\MocCafe\gmail.dat`, được Windows DPAPI mã hóa cho người dùng hiện tại. Chạy lại script để thay đổi cấu hình. Chỉ triển khai trên máy tin cậy vì ứng dụng chạy dưới tài khoản Windows này có thể giải mã cấu hình. Thu hồi mật khẩu ứng dụng trên Google khi ngừng sử dụng.

Mã có hiệu lực 5 phút tính từ lúc tạo. Hoàn tất đổi mật khẩu trong thời gian này. Sau 5 lần nhập sai phải xin mã mới. Mỗi tài khoản cần chờ 60 giây giữa hai yêu cầu. Mã mới thay thế mã trước đó. Dùng bảng `PasswordResetOtp` hiện có trong `DB/DataBase_DoAn.sql`.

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
