-- Tạo cấu trúc Mộc Cafe hoặc bổ sung bảng còn thiếu. Không nạp dữ liệu mẫu.
USE master;
GO
IF DB_ID('MocCafeDB') IS NULL
    EXEC(N'CREATE DATABASE MocCafeDB');
GO
USE MocCafeDB;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_WARNINGS ON;
SET ANSI_PADDING ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

IF OBJECT_ID('dbo.Employees','U') IS NOT NULL OR OBJECT_ID('dbo.Ingredients','U') IS NOT NULL
    THROW 51000, N'Phát hiện phiên bản dùng tên bảng số nhiều. Cần chuyển đổi dữ liệu trước.', 1;

BEGIN TRANSACTION;

-- 1. Role: Lưu các vai trò nhân viên (Phục vụ, Thu ngân, Quản kho, Pha chế, Quản lý)
IF OBJECT_ID('dbo.Role', 'U') IS NULL
CREATE TABLE dbo.Role (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name   NVARCHAR(50) NOT NULL UNIQUE
);

-- 2. Employee: Thông tin nhân viên và tài khoản đăng nhập hệ thống
IF OBJECT_ID('dbo.Employee', 'U') IS NULL
CREATE TABLE dbo.Employee (
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
    Code         VARCHAR(10) NOT NULL UNIQUE,      -- Mã nhân viên (VD: NV001)
    FullName     NVARCHAR(100) NOT NULL,
    Username     VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(100) NOT NULL,
    Phone        VARCHAR(15) UNIQUE,
    Email        VARCHAR(100) UNIQUE,
    BirthDate    DATE,
    Address      NVARCHAR(200),
    HireDate     DATE,
    RoleId       INT NOT NULL,
    IsActive     BIT NOT NULL DEFAULT 1,           -- 1: Đang làm việc, 0: Khóa / Nghỉ việc
    FOREIGN KEY (RoleId) REFERENCES dbo.Role(RoleId)
);

-- 3. PasswordResetOtp: Lưu mã OTP khi nhân viên sử dụng chức năng quên mật khẩu
IF OBJECT_ID('dbo.PasswordResetOtp', 'U') IS NULL
CREATE TABLE dbo.PasswordResetOtp (
    OtpId        INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL,
    OtpCode      VARCHAR(100) NOT NULL,
    ExpiresAt    DATETIME NOT NULL,                -- Thời điểm hết hạn OTP (thường +5 phút)
    AttemptCount INT NOT NULL DEFAULT 0,           -- Số lần nhập sai
    IsUsed       BIT NOT NULL DEFAULT 0,           -- 1: Đã sử dụng
    CreatedAt    DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId)
);

-- 4. Area: Khu vực bàn trong quán (Tầng 1, Tầng 2, Sân vườn...)
IF OBJECT_ID('dbo.Area', 'U') IS NULL
CREATE TABLE dbo.Area (
    AreaId   INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(50) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);

-- 5. DiningTable: Danh sách bàn phục vụ tại quán
IF OBJECT_ID('dbo.DiningTable', 'U') IS NULL
CREATE TABLE dbo.DiningTable (
    TableId  INT IDENTITY(1,1) PRIMARY KEY,
    Code     VARCHAR(10) NOT NULL UNIQUE,          -- Mã bàn (VD: A01, B03)
    AreaId   INT NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),    -- Số chỗ ngồi
    Status   VARCHAR(20) NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'Occupied', 'Reserved')),
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (AreaId) REFERENCES dbo.Area(AreaId)
);

-- 6. Category: Danh mục nhóm món trong thực đơn
IF OBJECT_ID('dbo.Category', 'U') IS NULL
CREATE TABLE dbo.Category (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50) NOT NULL UNIQUE,
    IsActive   BIT NOT NULL DEFAULT 1
);

-- 7. MenuItem: Danh sách món ăn / đồ uống bán tại quán
IF OBJECT_ID('dbo.MenuItem', 'U') IS NULL
CREATE TABLE dbo.MenuItem (
    MenuItemId  INT IDENTITY(1,1) PRIMARY KEY,
    Code        VARCHAR(10) NOT NULL UNIQUE,       -- Mã món (VD: CF01, TE01)
    Name        NVARCHAR(100) NOT NULL,
    CategoryId  INT NOT NULL,
    Price       DECIMAL(18, 0) NOT NULL CHECK (Price >= 0),
    ImageUrl    NVARCHAR(300),
    Description NVARCHAR(300),
    IsActive    BIT NOT NULL DEFAULT 1,            -- 1: Đang bán, 0: Tạm ngưng
    FOREIGN KEY (CategoryId) REFERENCES dbo.Category(CategoryId)
);

-- 8. Ingredient: Danh sách nguyên vật liệu trong kho
IF OBJECT_ID('dbo.Ingredient', 'U') IS NULL
CREATE TABLE dbo.Ingredient (
    IngredientId      INT IDENTITY(1,1) PRIMARY KEY,
    Code              VARCHAR(10) NOT NULL UNIQUE,     -- Mã nguyên liệu (VD: NL001)
    Name              NVARCHAR(100) NOT NULL,
    GroupName         NVARCHAR(50) NOT NULL DEFAULT N'Cà phê',
    Unit              NVARCHAR(20) NOT NULL,           -- Đơn vị tính (gram (g), ml, kg, hộp, lon...)
    ImportPrice       DECIMAL(18, 2) NOT NULL DEFAULT 0, -- Giá vốn / đơn vị
    StockQuantity     DECIMAL(18, 3) NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0), -- Tồn kho hiện tại
    MinStock          DECIMAL(18, 3) NOT NULL DEFAULT 0, -- Mức tối thiểu cảnh báo sắp hết
    WarehouseLocation NVARCHAR(100) NOT NULL DEFAULT N'Kho mát quầy Bar',
    IsActive          BIT NOT NULL DEFAULT 1
);

-- 9. Recipe: Định lượng nguyên liệu cho từng món (bảng nối nhiều-nhiều MenuItem - Ingredient)
IF OBJECT_ID('dbo.Recipe', 'U') IS NULL
CREATE TABLE dbo.Recipe (
    MenuItemId   INT NOT NULL,
    IngredientId INT NOT NULL,
    Quantity     DECIMAL(18, 3) NOT NULL CHECK (Quantity > 0), -- Lượng dùng cho 1 ly/phần
    PRIMARY KEY (MenuItemId, IngredientId),
    FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItem(MenuItemId),
    FOREIGN KEY (IngredientId) REFERENCES dbo.Ingredient(IngredientId)
);

-- 10. Supplier: Danh sách nhà cung cấp nguyên liệu
IF OBJECT_ID('dbo.Supplier', 'U') IS NULL
CREATE TABLE dbo.Supplier (
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    Phone      VARCHAR(15),
    Address    NVARCHAR(200),
    IsActive   BIT NOT NULL DEFAULT 1
);

-- 11. StockTransaction: Phiếu nhập kho, xuất kho hoặc điều chỉnh tồn kho
IF OBJECT_ID('dbo.StockTransaction', 'U') IS NULL
CREATE TABLE dbo.StockTransaction (
    StockTransactionId INT IDENTITY(1,1) PRIMARY KEY,
    Code               VARCHAR(15) NOT NULL UNIQUE, -- Mã phiếu (PN0001, PX0001)
    Type               VARCHAR(10) NOT NULL CHECK (Type IN ('Import', 'Export', 'Adjust')),
    SupplierId         INT NULL,                    -- Chỉ phiếu nhập mới có nhà cung cấp
    EmployeeId         INT NOT NULL,                -- Nhân viên lập phiếu
    Note               NVARCHAR(300),
    CreatedAt          DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (SupplierId) REFERENCES dbo.Supplier(SupplierId),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId)
);

-- 12. StockTransactionDetail: Chi tiết từng nguyên liệu trong phiếu kho
IF OBJECT_ID('dbo.StockTransactionDetail', 'U') IS NULL
CREATE TABLE dbo.StockTransactionDetail (
    DetailId           INT IDENTITY(1,1) PRIMARY KEY,
    StockTransactionId INT NOT NULL,
    IngredientId       INT NOT NULL,
    Quantity           DECIMAL(18, 3) NOT NULL,
    UnitCost           DECIMAL(18, 0),              -- Đơn giá nhập (chỉ dùng cho phiếu nhập)
    FOREIGN KEY (StockTransactionId) REFERENCES dbo.StockTransaction(StockTransactionId),
    FOREIGN KEY (IngredientId) REFERENCES dbo.Ingredient(IngredientId)
);

-- 13. Voucher: Chương trình khuyến mãi và mã giảm giá
IF OBJECT_ID('dbo.Voucher', 'U') IS NULL
CREATE TABLE dbo.Voucher (
    VoucherId      INT IDENTITY(1,1) PRIMARY KEY,
    Code           VARCHAR(20) NOT NULL UNIQUE,     -- Mã voucher (VD: MOC10)
    Name           NVARCHAR(100) NOT NULL,
    DiscountType   VARCHAR(10) NOT NULL CHECK (DiscountType IN ('Percent', 'Amount')), -- Giảm theo % hoặc tiền mặt
    DiscountValue  DECIMAL(18, 0) NOT NULL CHECK (DiscountValue > 0),
    MaxDiscount    DECIMAL(18, 0),                  -- Mức giảm tối đa (nếu giảm theo %)
    MinOrderAmount DECIMAL(18, 0) NOT NULL DEFAULT 0, -- Đơn tối thiểu để áp dụng
    Scope          NVARCHAR(50) NOT NULL DEFAULT N'Tất cả', -- Phạm vi áp dụng
    StartDate      DATETIME NOT NULL,
    EndDate        DATETIME NOT NULL,
    UsageLimit     INT NULL,                        -- NULL = không giới hạn lượt dùng
    UsedCount      INT NOT NULL DEFAULT 0,
    LimitPerOrder  INT NOT NULL DEFAULT 1,
    IsActive       BIT NOT NULL DEFAULT 1,
    Note           NVARCHAR(300),
    CHECK (EndDate >= StartDate)
);

-- 14. SaleOrder: Đơn hàng bán tại bàn hoặc mang đi
IF OBJECT_ID('dbo.SaleOrder', 'U') IS NULL
CREATE TABLE dbo.SaleOrder (
    OrderId        INT IDENTITY(1,1) PRIMARY KEY,
    Code           VARCHAR(15) NOT NULL UNIQUE,     -- Mã đơn hàng (VD: DH0001)
    TableId        INT NULL,                        -- NULL nếu khách mua mang đi
    EmployeeId     INT NOT NULL,
    VoucherId      INT NULL,
    Status         VARCHAR(15) NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'Paid', 'Cancelled')),
    Subtotal       DECIMAL(18, 0) NOT NULL DEFAULT 0, -- Tổng tiền trước giảm
    DiscountAmount DECIMAL(18, 0) NOT NULL DEFAULT 0, -- Số tiền được giảm
    TotalAmount    DECIMAL(18, 0) NOT NULL DEFAULT 0, -- Thành tiền khách phải trả
    Note           NVARCHAR(300),
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE(),
    PaidAt         DATETIME NULL,
    FOREIGN KEY (TableId) REFERENCES dbo.DiningTable(TableId),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId),
    FOREIGN KEY (VoucherId) REFERENCES dbo.Voucher(VoucherId)
);

-- 15. SaleOrderDetail: Chi tiết từng món được gọi trong đơn hàng
IF OBJECT_ID('dbo.SaleOrderDetail', 'U') IS NULL
CREATE TABLE dbo.SaleOrderDetail (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId       INT NOT NULL,
    MenuItemId    INT NOT NULL,
    Quantity      INT NOT NULL CHECK (Quantity > 0),
    UnitPrice     DECIMAL(18, 0) NOT NULL,          -- Lưu giá tại thời điểm bán
    Note          NVARCHAR(200),                    -- Ghi chú món (ít đá, ít đường...)
    FOREIGN KEY (OrderId) REFERENCES dbo.SaleOrder(OrderId),
    FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItem(MenuItemId)
);

-- 0: Đã nhận, 1: Đang chuẩn bị, 2: Sẵn sàng, 3: Đã phục vụ.
IF COL_LENGTH('dbo.SaleOrderDetail', 'KitchenStage') IS NULL
BEGIN
    ALTER TABLE dbo.SaleOrderDetail ADD KitchenStage TINYINT NOT NULL
        CONSTRAINT DF_SaleOrderDetail_KitchenStage DEFAULT (0) WITH VALUES;
    EXEC(N'ALTER TABLE dbo.SaleOrderDetail ADD CONSTRAINT CK_SaleOrderDetail_KitchenStage CHECK (KitchenStage BETWEEN 0 AND 3)');
    EXEC(N'UPDATE d SET KitchenStage=3 FROM dbo.SaleOrderDetail d
           JOIN dbo.SaleOrder o ON o.OrderId=d.OrderId WHERE o.Status=''Paid''');
END;

-- 16. Payment: Thông tin thanh toán của đơn hàng
IF OBJECT_ID('dbo.Payment', 'U') IS NULL
CREATE TABLE dbo.Payment (
    PaymentId      INT IDENTITY(1,1) PRIMARY KEY,
    OrderId        INT NOT NULL,
    Method         VARCHAR(15) NOT NULL CHECK (Method IN ('Cash', 'Transfer', 'Card')),
    Amount         DECIMAL(18, 0) NOT NULL CHECK (Amount > 0),
    AmountReceived DECIMAL(18, 0),                  -- Tiền khách đưa (dùng tính tiền thối)
    PaidAt         DATETIME NOT NULL DEFAULT GETDATE(),
    EmployeeId     INT NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES dbo.SaleOrder(OrderId),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId)
);

-- 17. Invoice: Hóa đơn xuất ra sau khi đơn hàng đã thanh toán (quan hệ 1-1 với SaleOrder)
IF OBJECT_ID('dbo.Invoice', 'U') IS NULL
CREATE TABLE dbo.Invoice (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    Code      VARCHAR(15) NOT NULL UNIQUE,          -- Mã hóa đơn (VD: HD0001)
    OrderId   INT NOT NULL UNIQUE,
    IssuedAt  DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES dbo.SaleOrder(OrderId)
);

-- 18. Shift: Các ca làm việc mẫu (Sáng, Chiều, Tối)
IF OBJECT_ID('dbo.Shift', 'U') IS NULL
CREATE TABLE dbo.Shift (
    ShiftId   INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(30) NOT NULL UNIQUE,
    StartTime TIME NOT NULL,
    EndTime   TIME NOT NULL
);

-- 19. CashHandover: Bàn giao tiền mặt theo ngày và ca
IF OBJECT_ID('dbo.CashHandover', 'U') IS NULL
CREATE TABLE dbo.CashHandover (
    BusinessDate date NOT NULL,
    ShiftId int NOT NULL REFERENCES dbo.Shift(ShiftId),
    ConfirmedBy int NOT NULL REFERENCES dbo.Employee(EmployeeId),
    Opening decimal(18,0) NOT NULL CHECK (Opening >= 0),
    Sales decimal(18,0) NOT NULL,
    Expenses decimal(18,0) NOT NULL CHECK (Expenses >= 0),
    Counted decimal(18,0) NULL CHECK (Counted >= 0),
    ConfirmedAt datetime2 NOT NULL DEFAULT SYSDATETIME(),
    PRIMARY KEY (BusinessDate, ShiftId)
);

-- 20. ShiftAssignment: Bảng xếp lịch ca làm việc cho nhân viên theo ngày
IF OBJECT_ID('dbo.ShiftAssignment', 'U') IS NULL
CREATE TABLE dbo.ShiftAssignment (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL,
    ShiftId      INT NOT NULL,
    WorkDate     DATE NOT NULL,
    Status       VARCHAR(15) NOT NULL DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'Completed', 'Absent')),
    UNIQUE (EmployeeId, ShiftId, WorkDate),         -- Tránh xếp trùng 1 nhân viên vào cùng ca trong ngày
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId),
    FOREIGN KEY (ShiftId) REFERENCES dbo.Shift(ShiftId)
);

-- 21. ShiftChangeRequest: Yêu cầu đổi ca và lịch sử xét duyệt
IF OBJECT_ID('dbo.ShiftChangeRequest', 'U') IS NULL
CREATE TABLE dbo.ShiftChangeRequest (
    RequestId       INT IDENTITY(1,1) PRIMARY KEY,
    AssignmentId    INT NULL REFERENCES dbo.ShiftAssignment(AssignmentId),
    EmployeeId      INT NULL REFERENCES dbo.Employee(EmployeeId),
    OriginalDate    DATE NULL,
    OriginalShiftId INT NULL REFERENCES dbo.Shift(ShiftId),
    TargetDate      DATE NULL,
    TargetShiftId   INT NULL REFERENCES dbo.Shift(ShiftId),
    Reason          NVARCHAR(500) NOT NULL,
    CreatedAt       DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Status          VARCHAR(15) NOT NULL DEFAULT 'Pending'
                    CHECK (Status IN ('Pending','Approved','Rejected')),
    ReviewerId      INT NULL REFERENCES dbo.Employee(EmployeeId),
    ReviewedAt      DATETIME2 NULL
);

-- Nâng cấp bàn giao ca cũ để cho phép ca chưa chốt.
IF COLUMNPROPERTY(OBJECT_ID('dbo.CashHandover'),'Counted','AllowsNull')=0
    ALTER TABLE dbo.CashHandover ALTER COLUMN Counted decimal(18,0) NULL;

-- Bổ sung thông tin ca gốc, ca đề nghị và người duyệt cho bảng đổi ca cũ.
IF COL_LENGTH('dbo.ShiftChangeRequest','TargetDate') IS NULL
BEGIN
    DROP INDEX IF EXISTS UX_ShiftChangePending ON dbo.ShiftChangeRequest;
    ALTER TABLE dbo.ShiftChangeRequest ALTER COLUMN AssignmentId INT NULL;
    ALTER TABLE dbo.ShiftChangeRequest ADD
        EmployeeId INT NULL REFERENCES dbo.Employee(EmployeeId),
        OriginalDate DATE NULL, OriginalShiftId INT NULL REFERENCES dbo.Shift(ShiftId),
        TargetDate DATE NULL, TargetShiftId INT NULL REFERENCES dbo.Shift(ShiftId),
        ReviewerId INT NULL REFERENCES dbo.Employee(EmployeeId), ReviewedAt DATETIME2 NULL;
    EXEC(N'UPDATE r SET EmployeeId=a.EmployeeId, OriginalDate=a.WorkDate, OriginalShiftId=a.ShiftId
           FROM dbo.ShiftChangeRequest r JOIN dbo.ShiftAssignment a ON r.AssignmentId=a.AssignmentId');
    UPDATE dbo.ShiftChangeRequest SET AssignmentId=NULL WHERE Status<>'Pending';
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.ShiftChangeRequest') AND name = 'UX_ShiftChangePending')
    CREATE UNIQUE INDEX UX_ShiftChangePending ON dbo.ShiftChangeRequest(AssignmentId)
        WHERE Status = 'Pending';

COMMIT;
GO
