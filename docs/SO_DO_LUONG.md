# Sơ đồ luồng hệ thống - Mộc Café POS

Tài liệu tổng hợp sơ đồ luồng hoạt động của hệ thống **Mộc Café POS** (WinForms .NET 10 + SQL Server `MocCafeDB`), dùng để **đưa vào slide thuyết trình** và **kiểm thử / chụp màn hình**.

> Cách đưa vào slide nhanh: Mở file này trên GitHub (hoặc VS Code / mermaid.live), Mermaid tự render thành ảnh sơ đồ rõ nét -> xuất PNG / chụp ảnh dán thẳng vào PowerPoint / Canva.

---

## 1. Sơ đồ tổng quan hệ thống & Phân quyền

```mermaid
flowchart TD
    Start([Mở ứng dụng]) --> Login[dlgLogin<br/>Đăng nhập hệ thống]
    Login -->|Quên mật khẩu| Forgot[dlgForgotPassword<br/>Nhập Username + SĐT/Email]
    Forgot --> OTP[dlgOTP<br/>Xác thực mã OTP 6 số]
    OTP --> ChangePw[dlgChangePassword<br/>Đặt mật khẩu mới]
    ChangePw --> Login

    Login -->|Xác thực PBKDF2 thành công| Session[Khởi tạo Session<br/>EmployeeId, Role, IsAdmin]
    Session --> Main[frmMain<br/>ApplyRolePermissions]

    Main -->|IsAdmin = true<br/>Quản lý| AdminDefault[Mặc định: M02 Nguyên liệu, Kho]
    Main -->|IsAdmin = false<br/>Nhân viên| StaffDefault[Mặc định: Sơ đồ bàn]

    AdminDefault --> AdminMenu[Đầy đủ menu vận hành + quản trị:<br/>M01 Món, Danh mục, M02 Kho,<br/>M04 Voucher, M05 Nhân viên,<br/>M06 Xếp ca, M07 Quản lý bàn,<br/>M08 Báo cáo thống kê]
    StaffDefault --> StaffMenu[Chỉ hiện menu vận hành:<br/>Sơ đồ bàn, Bán hàng POS,<br/>Đơn hàng, Hóa đơn,<br/>Lịch làm của tôi, Hồ sơ cá nhân]

    Main -->|Bấm Đăng xuất| Logout[Session.Logout<br/>Khởi động lại về dlgLogin]
```

---

## 2. Luồng Đăng nhập & Quên mật khẩu (OTP)

```mermaid
flowchart TD
    A([dlgLogin]) --> B{Nhập Username & Password}
    B --> C[AccountBLL.Login<br/>Kiểm tra DB bảng Employee]
    C --> D{Tài khoản tồn tại<br/>và IsActive = 1?}
    D -->|Không| E[Báo lỗi đăng nhập<br/>tài khoản sai hoặc đã khóa]
    D -->|Có| F{Kiểm tra mật khẩu<br/>PBKDF2 PasswordHelper}
    F -->|Sai| E
    F -->|Đúng| G[Lưu Session & mở frmMain]

    A -->|Bấm Quên mật khẩu| H[dlgForgotPassword<br/>Nhập Username + Email/SĐT]
    H --> I[Sinh OTP 6 số<br/>Lưu bảng PasswordResetOtp<br/>hạn 5 phút]
    I --> J[dlgOTP<br/>Nhập mã OTP 6 số]
    J --> K{Mã đúng, chưa dùng<br/>và còn hạn?}
    K -->|Sai / quá số lần| L[Cảnh báo / vô hiệu hóa]
    K -->|Đúng| M[Đánh dấu IsUsed = 1<br/>Đặt lại mật khẩu mới<br/>hash PBKDF2 vào Employee]
    M --> A
```

---

## 3. Luồng Bán hàng POS, Áp Voucher & Thanh toán (S01 - S05)

```mermaid
flowchart LR
    Map[ucTableMap<br/>Sơ đồ bàn] -->|Chọn bàn trống / đang phục vụ| POS[ucPos<br/>Gọi món, số lượng, ghi chú]
    POS -->|Lưu đơn| OrderDB[(SaleOrder & SaleOrderDetail<br/>Status: Open)]
    OrderDB --> Orders[ucOrders<br/>Danh sách đơn hàng]
    Orders -->|Mở lại sửa món| POS
    Orders -->|Hủy đơn| Cancel[(SaleOrder Status: Cancelled<br/>Trả bàn về trống)]

    POS -->|Bấm Thanh toán| Pay[dlgPayment<br/>Chọn phương thức:<br/>Cash / Transfer / Card]
    Pay -->|Áp mã giảm giá| VoucherCheck{Kiểm tra Voucher<br/>hạn, đơn tối thiểu, lượt dùng}
    VoucherCheck -->|Hợp lệ| Calc[Tính giảm giá & tiền thối]
    VoucherCheck -->|Không hợp lệ| Pay
    Calc -->|Xác nhận thanh toán| SavePay[(Lưu Payment + Invoice<br/>SaleOrder -> Paid<br/>Voucher.UsedCount + 1)]
    SavePay --> Receipt[dlgReceipt<br/>In / xem hóa đơn]
    SavePay --> Invoices[ucInvoices<br/>Tra cứu lịch sử hóa đơn]
```

---

## 4. Luồng Quản lý Thực đơn & Định lượng BOM (M01)

```mermaid
flowchart TD
    M01[ucProduct<br/>Quản lý món] --> Filter[Tìm kiếm & lọc theo<br/>Danh mục / Trạng thái]
    M01 --> Add[dlgAddProduct<br/>Thêm món mới]
    Add --> AutoCode[Tự sinh mã món theo danh mục<br/>VD: CF05, PM04, TE03]
    AutoCode --> SaveProd[(INSERT / UPDATE MenuItem)]
    M01 --> Toggle[Bật / tắt trạng thái<br/>Đang bán / Tạm ngưng]
    Toggle --> SaveProd
    M01 --> SelectIng[dlgSelectIngredient<br/>Chọn nguyên liệu từ kho]
    SelectIng --> CalcBOM[Tính giá vốn BOM & % lãi]
    CalcBOM --> SaveBOM[(Cập nhật bảng Recipe)]
```

---

## 5. Luồng Quản lý Kho, Nhập/Xuất & Excel (M02 - M03)

```mermaid
flowchart TD
    M02[ucInventory<br/>Quản lý kho] --> Status[Cảnh báo trạng thái tồn:<br/>= 0: Hết hàng - Đỏ<br/><= MinStock: Sắp hết - Cam<br/>> MinStock: An toàn - Xanh]
    M02 --> VoucherDlg[dlgStockVoucher<br/>Phiếu nhập / xuất kho]
    VoucherDlg -->|Nhập kho PN...| Import[(Tăng Ingredient.StockQuantity<br/>Ghi StockTransaction Type=Import<br/>+ StockTransactionDetail)]
    VoucherDlg -->|Xuất kho PX...| Export{Kiểm tra tồn đủ?}
    Export -->|Không đủ| Err[Cảnh báo không đủ tồn]
    Export -->|Đủ| SaveExp[(Giảm Ingredient.StockQuantity<br/>Ghi StockTransaction Type=Export<br/>+ StockTransactionDetail)]

    M02 --> AddIng[dlgAddIngredient<br/>Popup 2 Tab]
    AddIng --> Tab1[Tab 1: Thêm thủ công<br/>Tự sinh mã NL tiếp theo]
    AddIng --> Tab2[Tab 2: Nhập / Xuất Excel .xlsx]
    Tab2 --> Preview[dlgPreviewExcel<br/>Xem trước dữ liệu]
    Preview -->|Xác nhận nhập| Sync[(Đồng bộ Ingredient<br/>Ghi StockTransaction Type=Adjust)]
    Import --> Card[Cập nhật Thẻ kho / Lịch sử]
    SaveExp --> Card
    Sync --> Card
```

---

## 6. Luồng Quản lý Voucher & Khuyến mãi (M04)

```mermaid
flowchart LR
    V[ucVoucher<br/>Danh sách Voucher] --> AddV[Tạo voucher mới<br/>Tự sinh mã KM..]
    V --> EditV[Chỉnh sửa thông tin,<br/>mức giảm %, VNĐ,<br/>đơn tối thiểu, hạn dùng]
    V --> ToggleV[Bật / Tạm dừng<br/>IsActive]
    AddV --> Validate{Kiểm tra hợp lệ:<br/>DiscountValue > 0<br/>EndDate >= StartDate}
    EditV --> Validate
    Validate -->|OK| DBV[(Lưu bảng Voucher)]
    ToggleV --> DBV
    DBV --> AutoStatus[Tự cập nhật hiển thị:<br/>Đang hiệu lực / Sắp diễn ra /<br/>Hết lượt / Hết hạn / Tạm dừng]
```

---

## 7. Luồng Nhân sự, Ca làm việc & Báo cáo (M05, M06, S06, M08)

```mermaid
flowchart TD
    subgraph NhanSu [Quản lý nhân sự & Ca làm]
        Emp[ucEmployee M05<br/>Danh sách, lọc, khóa/mở TK] --> AddEmp[dlgAddEmployee<br/>Tạo NV mới + Role]
        AddEmp --> EmpDB[(Bảng Employee & Role)]
        Shift[ucShiftSchedule M06<br/>Xếp ca & duyệt yêu cầu đổi ca] --> ShiftDlg[dlgShiftDay / dlgShiftRequests]
        ShiftDlg --> ShiftDB[(Shift & ShiftAssignment)]
        MyShift[ucMySchedule S06<br/>Lịch làm cá nhân & xin đổi ca] --> ShiftDB
        Cash[dlgCashHandover<br/>Bàn giao tiền mặt cuối ca] --> CashDB[(Bảng CashHandover)]
    end

    subgraph BaoCao [Báo cáo thống kê M08]
        Rep[ucStatisticReport] --> ReadDB[(Chỉ đọc dữ liệu từ<br/>SaleOrder, Payment,<br/>SaleOrderDetail, MenuItem)]
        ReadDB --> Charts[Doanh thu theo ngày,<br/>Top món bán chạy,<br/>Cơ cấu thanh toán]
    end
```

---

## 8. Bảng phân quyền & Tài khoản test (dùng để chụp màn hình)

| Nhóm quyền | Tài khoản mẫu | Trạng thái | Màn hình hiển thị |
|---|---|---|---|
| **Quản lý (`IsAdmin = true`)** | `an.tran` / `hung.nguyen` | Đang hoạt động | Full menu: Sơ đồ bàn, Bán hàng, Đơn hàng, Hóa đơn, Lịch làm của tôi, Hồ sơ cá nhân + Quản lý món, Danh mục, Nguyên liệu & Kho, Voucher, Quản lý nhân viên, Xếp ca, Quản lý bàn, Báo cáo thống kê |
| **Thu ngân (`IsAdmin = false`)** | `hanh.le` / `nga.do` | Đang hoạt động | Chỉ menu vận hành: Sơ đồ bàn, Bán hàng, Đơn hàng, Hóa đơn, Lịch làm của tôi, Hồ sơ cá nhân |
| **Phục vụ (`IsAdmin = false`)** | `nam.tran` / `bach.hoang` | Đang hoạt động | Chỉ menu vận hành (giống nhân viên) |
| **Quản kho (`IsAdmin = false`)** | `linh.ngo` | Đang hoạt động | Chỉ menu vận hành (giống nhân viên) |
| **Pha chế (đang khóa)** | `tri.vo` | `IsActive = 0` | Dùng test chặn đăng nhập tài khoản bị khóa |

> Mật khẩu mặc định của dữ liệu mẫu được mã hóa bằng **PBKDF2** (`PasswordHelper`).

### Checklist chụp màn hình gợi ý cho slide
1. `dlgLogin` (đăng nhập) + `dlgForgotPassword` + `dlgOTP` + `dlgChangePassword`
2. `frmMain` khi đăng nhập **Quản lý** (thấy đủ toàn bộ menu sidebar)
3. `frmMain` khi đăng nhập **Nhân viên** (chỉ thấy 5 menu vận hành — minh họa phân quyền)
4. `ucTableMap` -> `ucPos` -> `dlgPayment` -> `dlgReceipt` -> `ucOrders` / `ucInvoices`
5. `ucProduct` (kèm BOM) & `dlgAddProduct`
6. `ucInventory` & `dlgStockVoucher` & `dlgAddIngredient` (Tab 1 + Tab 2 Excel)
7. `ucVoucher`
8. `ucEmployee` (M05), `ucShiftSchedule` (M06), `ucMySchedule` (S06)
9. `ucStatisticReport` (M08) & `ucPersonalInfo` (Hồ sơ cá nhân)
