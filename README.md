# Mộc Cafe

**Phần mềm bán hàng và quản lý quán cà phê trên Windows**

Đồ án Lập trình trực quan · C# · WinForms · .NET 10 · SQL Server

Mộc Cafe giúp nhân viên nhận đơn tại bàn hoặc mang đi, chuyển món cho quầy pha chế và thanh toán trên cùng một ứng dụng. Quản lý có thể theo dõi doanh thu, kiểm tra tồn kho và xếp lịch cho nhân viên.

![Màn hình bán hàng với thực đơn, giỏ hàng và tổng tiền](Screenshots/01-Man-hinh-chinh/02-Ban-hang.png)

[Chức năng](#chức-năng) · [Cài đặt](#cài-đặt) · [Tài khoản mẫu](#tài-khoản-mẫu) · [Chạy thử](#chạy-thử) · [Thư viện ảnh](Screenshots/)

## Chức năng

| Phân hệ | Thao tác chính |
| --- | --- |
| Bán hàng | Xem sơ đồ bàn, gọi món, đổi hoặc gộp bàn, áp dụng voucher và in phiếu tạm tính |
| Đơn hàng và hóa đơn | Theo dõi tiến độ pha chế, thanh toán bằng tiền mặt, thẻ hoặc chuyển khoản, tra cứu hóa đơn |
| Thực đơn và kho | Quản lý món, định lượng nguyên liệu, nhập xuất kho và trao đổi dữ liệu qua Excel |
| Khuyến mãi | Tạo voucher, kiểm tra điều kiện áp dụng và xem lịch sử sử dụng |
| Nhân sự | Quản lý tài khoản, xếp ca, xem lịch cá nhân và xử lý yêu cầu đổi ca |
| Báo cáo | Xem doanh thu theo thời gian, món đã bán, phương thức thanh toán và bàn giao tiền mặt theo ca |

| Sơ đồ bàn | Báo cáo doanh thu |
| --- | --- |
| ![Sơ đồ bàn theo khu vực và trạng thái](Screenshots/01-Man-hinh-chinh/01-So-do-ban.png) | ![Báo cáo doanh thu theo kỳ](Screenshots/01-Man-hinh-chinh/12-Doanh-thu.png) |

[Xem đủ 13 màn hình chính](Screenshots/01-Man-hinh-chinh/) · [Xem quy trình đổi ca](Screenshots/05-Nhan-su/)

## Cài đặt

Cần Windows, **.NET 10 SDK** và **SQL Server**. Dùng SQL Server Management Studio (SSMS) hoặc `sqlcmd` để chạy script. Mở PowerShell tại thư mục chứa [DoAnLapTrinhTrucQuan.slnx](DoAnLapTrinhTrucQuan.slnx).

### 1. Chọn máy chủ SQL Server

Ứng dụng mặc định kết nối `localhost\SQLEXPRESS` vào database `MocCafeDB` bằng tài khoản Windows. Kiểm tra các dịch vụ đã cài bằng lệnh sau.

```powershell
Get-Service -Name 'MSSQL*'
```

| Dịch vụ đang chạy | Tên máy chủ trong SSMS | Cấu hình trong chuỗi C# |
| --- | --- | --- |
| SQL Server (MSSQLSERVER) | `localhost` | `Server=localhost;` |
| SQL Server (SQLEXPRESS) | `localhost\SQLEXPRESS` | `Server=localhost\\SQLEXPRESS;` |

Nếu dùng máy chủ mặc định (MSSQLSERVER), sửa phần `Server` trong [Helpers/DbHelper.cs](Helpers/DbHelper.cs) và đặt `$server` bên dưới thành `'localhost'`. Ứng dụng và script phải cùng trỏ đến một máy chủ.

### 2. Chuẩn bị dữ liệu

| Trường hợp | Thứ tự chạy trong SSMS |
| --- | --- |
| Cài mới để chạy thử | [DataBase_DoAn.sql](DB/DataBase_DoAn.sql), sau đó [SeedData.sql](DB/SeedData.sql) |
| Đã có dữ liệu của nhóm | Sao lưu `MocCafeDB`, đóng ứng dụng và chỉ chạy [DataBase_DoAn.sql](DB/DataBase_DoAn.sql) |
| Chỉ cần cấu trúc trống | Chạy file đầu tiên. Database trống chưa có tài khoản đăng nhập |

Nếu dùng PowerShell thay cho SSMS, chạy từng lệnh và dừng nếu có lỗi.

```powershell
$server = 'localhost\SQLEXPRESS'
sqlcmd -S $server -E -C -I -b -f 65001 -i .\DB\DataBase_DoAn.sql
```

File cấu trúc tạo database nếu chưa có, bổ sung bảng còn thiếu trong bộ 21 bảng và nâng cấp `CashHandover` cùng `ShiftChangeRequest`. Nếu bản cũ dùng tên bảng số nhiều như `Employees` hoặc `Ingredients`, cần chuyển đổi riêng trước khi chạy.

**Chỉ chạy lệnh dưới đây trên database thử nghiệm mới tạo.** Mặc định, file mẫu thêm 9 nhân viên, thực đơn, nguyên liệu, bàn, lịch làm việc và các đơn hàng mô phỏng. Báo cáo có dữ liệu của 14 ngày trước, mỗi ngày từ 8 đến 12 đơn. Script bỏ qua bước nạp nếu đã có ID tự tăng được sử dụng.

```powershell
sqlcmd -S $server -E -C -I -b -f 65001 -i .\DB\SeedData.sql
```

### 3. Khởi chạy

```powershell
dotnet build .\DoAnLapTrinhTrucQuan.csproj
dotnet run --project .\DoAnLapTrinhTrucQuan.csproj --no-build
```

Hoặc mở solution trong Visual Studio có hỗ trợ .NET 10 và nhấn **F5**. Sau khi đăng nhập, ứng dụng mở **Thông tin cá nhân** và hiển thị menu theo quyền của tài khoản.

## Tài khoản mẫu

Mật khẩu chung trên bản thử nghiệm là `Cafe@123`. Chỉ sử dụng các tài khoản này trong môi trường thử nghiệm.

| Vai trò | Tên đăng nhập | Chức năng nên thử |
| --- | --- | --- |
| Quản lý | `an.tran` | Xếp lịch, duyệt đổi ca, xem doanh thu |
| Thu ngân | `hanh.le` | Thanh toán, xem hóa đơn, bàn giao ca |
| Phục vụ | `nam.tran` | Chọn bàn, thêm món, theo dõi đơn |
| Quản kho | `linh.ngo` | Kiểm tra tồn kho, nhập và xuất nguyên liệu |
| Pha chế | `tri.vo` | Theo dõi đơn sau khi quản lý mở khóa tài khoản mẫu này |

## Chạy thử

**Bán một đơn mang đi.** Đăng nhập bằng `hanh.le`, mở **Bán hàng**, chọn **Mang về**, thêm món và lưu đơn. Thanh toán bằng tiền mặt, sau đó mở **Hóa đơn** để kiểm tra mã đơn và số tiền. Giao dịch này sẽ được lưu vào database thử nghiệm.

**Đổi ca làm việc.** Dùng `an.tran` xếp cho nhân viên một ca chưa bắt đầu. Đăng nhập bằng tài khoản nhân viên, mở **Lịch làm của tôi → Xin đổi ca**, chọn ca khác và nhập lý do. Quản lý mở **Xếp lịch ca làm việc → Yêu cầu đổi ca** để xử lý.

- [Khi duyệt](Screenshots/05-Nhan-su/Quy-trinh-doi-ca/), lịch nhân viên chuyển sang ca mới.
- [Khi từ chối](Screenshots/05-Nhan-su/Tu-choi-doi-ca/), nhân viên vẫn giữ ca ban đầu.

## Cấu hình email khôi phục mật khẩu

Để gửi OTP, mỗi bạn cần cấu hình Gmail trên máy chạy ứng dụng bằng tài khoản Windows dùng để mở Mộc Cafe.

1. Bật xác minh hai bước cho Gmail dùng để **gửi** thư, rồi tạo [mật khẩu ứng dụng Google](https://myaccount.google.com/apppasswords) cho tài khoản đó.
2. Mở PowerShell tại thư mục gốc của dự án và chạy [Configure-Gmail.ps1](Configure-Gmail.ps1):

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File ".\Configure-Gmail.ps1"
   ```

3. Nhập địa chỉ Gmail gửi thư và mật khẩu ứng dụng 16 ký tự khi script yêu cầu. Không nhập mật khẩu đăng nhập Gmail. Giữ kín mật khẩu ứng dụng và không đưa nó vào Git.
4. Trong hồ sơ nhân viên, cập nhật địa chỉ email **nhận** OTP. Ở màn hình đăng nhập, chọn **Quên mật khẩu**, nhập tên đăng nhập và email đã đăng ký, rồi kiểm tra hộp thư nhận.

Nếu PowerShell báo không tìm thấy script, dùng `cd` để chuyển vào thư mục chứa `Configure-Gmail.ps1` rồi chạy lại. Nếu gửi thư thất bại, kiểm tra kết nối mạng, địa chỉ Gmail gửi, mật khẩu ứng dụng và chạy lại script để lưu cấu hình mới.

Ứng dụng gửi thư qua `smtp.gmail.com` cổng 587 với STARTTLS. Windows DPAPI mã hóa cấu hình tại `%LOCALAPPDATA%\MocCafe\gmail.dat` theo người dùng hiện tại. Chỉ thiết lập trên máy tin cậy. Chạy lại script để đổi cấu hình và thu hồi mật khẩu ứng dụng trên Google khi ngừng sử dụng.

Mã có hiệu lực 5 phút. Sau 5 lần nhập sai, người dùng cần xin mã mới. Mỗi lần gửi cách nhau ít nhất 60 giây và mã mới thay thế mã trước.

## Cấu trúc dự án

| Thư mục | Nội dung |
| --- | --- |
| [Forms](Forms/), [UserControls](UserControls/), [Dialogs](Dialogs/) | Cửa sổ chính, màn hình chức năng và hộp thoại |
| [BLL](BLL/) | Quy tắc nghiệp vụ và kiểm tra dữ liệu |
| [DAL](DAL/), [Models](Models/) | Truy vấn SQL và mô hình dữ liệu |
| [Helpers](Helpers/), [Resources](Resources/) | Kết nối, định dạng, Excel, thành phần giao diện và hình ảnh |
| [DB](DB/) | Cấu trúc database và dữ liệu mẫu |

## Xử lý lỗi thường gặp

| Hiện tượng | Cách kiểm tra |
| --- | --- |
| Đăng nhập báo lỗi kết nối | Kiểm tra dịch vụ SQL Server đang chạy, tên máy chủ và quyền truy cập `MocCafeDB` trong SSMS. Build lại sau khi sửa `DbHelper.cs`. |
| Không đăng nhập được bằng tài khoản mẫu | Kiểm tra đã nạp dữ liệu vào đúng máy chủ và tài khoản còn hoạt động. |
| Không tải được lịch hoặc bàn giao ca | Kiểm tra hai bảng `ShiftChangeRequest` và `CashHandover`. Sao lưu rồi chạy lại file cấu trúc nếu thiếu bảng. |
| Không nhận được OTP | Kiểm tra email hồ sơ, thư rác và cấu hình Gmail của tài khoản Windows hiện tại. |
