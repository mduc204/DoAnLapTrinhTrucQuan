USE master;
GO

-- Xóa database cũ nếu đã tồn tại để chạy lại không bị trùng dữ liệu
IF DB_ID('MocCafeDB') IS NOT NULL
BEGIN
    ALTER DATABASE MocCafeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MocCafeDB;
END
GO

CREATE DATABASE MocCafeDB;
GO

USE MocCafeDB;
GO

-- 1. Role: Lưu các vai trò nhân viên (Phục vụ, Thu ngân, Quản kho, Pha chế, Quản lý)
CREATE TABLE Role (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name   NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- 2. Employee: Thông tin nhân viên và tài khoản đăng nhập hệ thống
CREATE TABLE Employee (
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
    FOREIGN KEY (RoleId) REFERENCES Role(RoleId)
);
GO

-- 3. PasswordResetOtp: Lưu mã OTP khi nhân viên sử dụng chức năng quên mật khẩu
CREATE TABLE PasswordResetOtp (
    OtpId        INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL,
    OtpCode      VARCHAR(100) NOT NULL,
    ExpiresAt    DATETIME NOT NULL,                -- Thời điểm hết hạn OTP (thường +5 phút)
    AttemptCount INT NOT NULL DEFAULT 0,           -- Số lần nhập sai
    IsUsed       BIT NOT NULL DEFAULT 0,           -- 1: Đã sử dụng
    CreatedAt    DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);
GO

-- 4. Area: Khu vực bàn trong quán (Tầng 1, Tầng 2, Sân vườn...)
CREATE TABLE Area (
    AreaId   INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(50) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- 5. DiningTable: Danh sách bàn phục vụ tại quán
CREATE TABLE DiningTable (
    TableId  INT IDENTITY(1,1) PRIMARY KEY,
    Code     VARCHAR(10) NOT NULL UNIQUE,          -- Mã bàn (VD: A01, B03)
    AreaId   INT NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),    -- Số chỗ ngồi
    Status   VARCHAR(20) NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'Occupied', 'Reserved')),
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (AreaId) REFERENCES Area(AreaId)
);
GO

-- 6. Category: Danh mục nhóm món trong thực đơn
CREATE TABLE Category (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50) NOT NULL UNIQUE,
    IsActive   BIT NOT NULL DEFAULT 1
);
GO

-- 7. MenuItem: Danh sách món ăn / đồ uống bán tại quán
CREATE TABLE MenuItem (
    MenuItemId  INT IDENTITY(1,1) PRIMARY KEY,
    Code        VARCHAR(10) NOT NULL UNIQUE,       -- Mã món (VD: CF01, TE01)
    Name        NVARCHAR(100) NOT NULL,
    CategoryId  INT NOT NULL,
    Price       DECIMAL(18, 0) NOT NULL CHECK (Price >= 0),
    ImageUrl    NVARCHAR(300),
    Description NVARCHAR(300),
    IsActive    BIT NOT NULL DEFAULT 1,            -- 1: Đang bán, 0: Tạm ngưng
    FOREIGN KEY (CategoryId) REFERENCES Category(CategoryId)
);
GO

-- 8. Ingredient: Danh sách nguyên vật liệu trong kho
CREATE TABLE Ingredient (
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
GO

-- 9. Recipe: Định lượng nguyên liệu cho từng món (bảng nối nhiều-nhiều MenuItem - Ingredient)
CREATE TABLE Recipe (
    MenuItemId   INT NOT NULL,
    IngredientId INT NOT NULL,
    Quantity     DECIMAL(18, 3) NOT NULL CHECK (Quantity > 0), -- Lượng dùng cho 1 ly/phần
    PRIMARY KEY (MenuItemId, IngredientId),
    FOREIGN KEY (MenuItemId) REFERENCES MenuItem(MenuItemId),
    FOREIGN KEY (IngredientId) REFERENCES Ingredient(IngredientId)
);
GO

-- 10. Supplier: Danh sách nhà cung cấp nguyên liệu
CREATE TABLE Supplier (
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    Phone      VARCHAR(15),
    Address    NVARCHAR(200),
    IsActive   BIT NOT NULL DEFAULT 1
);
GO

-- 11. StockTransaction: Phiếu nhập kho, xuất kho hoặc điều chỉnh tồn kho
CREATE TABLE StockTransaction (
    StockTransactionId INT IDENTITY(1,1) PRIMARY KEY,
    Code               VARCHAR(15) NOT NULL UNIQUE, -- Mã phiếu (PN0001, PX0001)
    Type               VARCHAR(10) NOT NULL CHECK (Type IN ('Import', 'Export', 'Adjust')),
    SupplierId         INT NULL,                    -- Chỉ phiếu nhập mới có nhà cung cấp
    EmployeeId         INT NOT NULL,                -- Nhân viên lập phiếu
    Note               NVARCHAR(300),
    CreatedAt          DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (SupplierId) REFERENCES Supplier(SupplierId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);
GO

-- 12. StockTransactionDetail: Chi tiết từng nguyên liệu trong phiếu kho
CREATE TABLE StockTransactionDetail (
    DetailId           INT IDENTITY(1,1) PRIMARY KEY,
    StockTransactionId INT NOT NULL,
    IngredientId       INT NOT NULL,
    Quantity           DECIMAL(18, 3) NOT NULL,
    UnitCost           DECIMAL(18, 0),              -- Đơn giá nhập (chỉ dùng cho phiếu nhập)
    FOREIGN KEY (StockTransactionId) REFERENCES StockTransaction(StockTransactionId),
    FOREIGN KEY (IngredientId) REFERENCES Ingredient(IngredientId)
);
GO

-- 13. Voucher: Chương trình khuyến mãi và mã giảm giá
CREATE TABLE Voucher (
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
GO

-- 14. SaleOrder: Đơn hàng bán tại bàn hoặc mang đi
CREATE TABLE SaleOrder (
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
    FOREIGN KEY (TableId) REFERENCES DiningTable(TableId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId),
    FOREIGN KEY (VoucherId) REFERENCES Voucher(VoucherId)
);
GO

-- 15. SaleOrderDetail: Chi tiết từng món được gọi trong đơn hàng
CREATE TABLE SaleOrderDetail (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId       INT NOT NULL,
    MenuItemId    INT NOT NULL,
    Quantity      INT NOT NULL CHECK (Quantity > 0),
    UnitPrice     DECIMAL(18, 0) NOT NULL,          -- Lưu giá tại thời điểm bán
    Note          NVARCHAR(200),                    -- Ghi chú món (ít đá, ít đường...)
    FOREIGN KEY (OrderId) REFERENCES SaleOrder(OrderId),
    FOREIGN KEY (MenuItemId) REFERENCES MenuItem(MenuItemId)
);
GO

-- 16. Payment: Thông tin thanh toán của đơn hàng
CREATE TABLE Payment (
    PaymentId      INT IDENTITY(1,1) PRIMARY KEY,
    OrderId        INT NOT NULL,
    Method         VARCHAR(15) NOT NULL CHECK (Method IN ('Cash', 'Transfer', 'Card')),
    Amount         DECIMAL(18, 0) NOT NULL CHECK (Amount > 0),
    AmountReceived DECIMAL(18, 0),                  -- Tiền khách đưa (dùng tính tiền thối)
    PaidAt         DATETIME NOT NULL DEFAULT GETDATE(),
    EmployeeId     INT NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES SaleOrder(OrderId),
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);
GO

-- 17. Invoice: Hóa đơn xuất ra sau khi đơn hàng đã thanh toán (quan hệ 1-1 với SaleOrder)
CREATE TABLE Invoice (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    Code      VARCHAR(15) NOT NULL UNIQUE,          -- Mã hóa đơn (VD: HD0001)
    OrderId   INT NOT NULL UNIQUE,
    IssuedAt  DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES SaleOrder(OrderId)
);
GO

-- 18. Shift: Các ca làm việc mẫu (Sáng, Chiều, Tối)
CREATE TABLE Shift (
    ShiftId   INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(30) NOT NULL UNIQUE,
    StartTime TIME NOT NULL,
    EndTime   TIME NOT NULL
);
GO


IF OBJECT_ID('dbo.CashHandover','U') IS NULL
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
GO



-- 19. ShiftAssignment: Bảng xếp lịch ca làm việc cho nhân viên theo ngày
CREATE TABLE ShiftAssignment (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL,
    ShiftId      INT NOT NULL,
    WorkDate     DATE NOT NULL,
    Status       VARCHAR(15) NOT NULL DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'Completed', 'Absent')),
    UNIQUE (EmployeeId, ShiftId, WorkDate),         -- Tránh xếp trùng 1 nhân viên vào cùng ca trong ngày
    FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId),
    FOREIGN KEY (ShiftId) REFERENCES Shift(ShiftId)
);
GO

-- Yêu cầu đổi ca và lịch sử xét duyệt
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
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
-- Mỗi phân công chỉ có một yêu cầu đang chờ duyệt.
CREATE UNIQUE INDEX UX_ShiftChangePending ON dbo.ShiftChangeRequest(AssignmentId)
    WHERE Status='Pending';
GO

-- ================= DỮ LIỆU MẪU (khớp với dữ liệu trên giao diện WinForms) =================

-- RoleId: 1 = Phục vụ, 2 = Thu ngân, 3 = Quản kho, 4 = Pha chế, 5 = Quản lý
INSERT INTO Role (Name) VALUES
(N'Phục vụ'),   -- RoleId = 1
(N'Thu ngân'),  -- RoleId = 2
(N'Quản kho'),  -- RoleId = 3
(N'Pha chế'),   -- RoleId = 4
(N'Quản lý');   -- RoleId = 5
GO

-- Nhân viên (khớp UcM05 và tài khoản đăng nhập A01Login / A03Personalinfo, mật khẩu mẫu: Cafe@123 đã hash PBKDF2-SHA256)
INSERT INTO Employee (Code, FullName, Username, PasswordHash, Phone, Email, BirthDate, Address, HireDate, RoleId, IsActive) VALUES
('NV001', N'Nguyễn Văn Hưng', 'hung.nguyen', 'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0908123456', 'hung.nguyen@moccafe.vn',  '1996-05-12', N'Quận 1, TP.HCM',     '2022-03-01', 5, 1), -- Quản lý
('NV002', N'Lê Mỹ Hạnh',      'hanh.le',     'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0912345678', 'hanh.le@moccafe.vn',      '2000-09-20', N'Quận 3, TP.HCM',     '2022-06-15', 2, 1), -- Thu ngân
('NV003', N'Trần Đình Nam',   'nam.tran',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0988567890', 'nam.tran@moccafe.vn',     '2001-11-04', N'Bình Thạnh, TP.HCM', '2023-01-10', 1, 1), -- Phục vụ
('NV004', N'Ngô Thùy Linh',   'linh.ngo',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0934998112', 'linh.ngo@moccafe.vn',     '2002-02-18', N'Thủ Đức, TP.HCM',    '2023-05-20', 3, 1), -- Quản kho
('NV005', N'Võ Minh Trí',     'tri.vo',      'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0977441230', 'tri.vo@moccafe.vn',       '1999-07-10', N'Gò Vấp, TP.HCM',     '2023-08-01', 4, 0), -- Pha chế (Tạm khóa)
('NV006', N'Hoàng Bách',      'bach.hoang',  'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0903881772', 'bach.hoang@moccafe.vn',   '2001-04-22', N'Phú Nhuận, TP.HCM',  '2023-10-15', 1, 1), -- Phục vụ
('NV007', N'Đỗ Quỳnh Nga',    'nga.do',      'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0918776554', 'nga.do@moccafe.vn',       '2002-12-01', N'Quận 7, TP.HCM',     '2024-01-08', 2, 1), -- Thu ngân
('NV014', N'Phan Tuấn Anh',   'anh.phan',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0966223901', 'anh.phan@moccafe.vn',     '1998-03-14', N'Tân Bình, TP.HCM',   '2021-07-01', 1, 0), -- Phục vụ (Đã nghỉ)
('NV000', N'Trần Văn An',     'an.tran',     'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0909998877', 'tranvanan.pos@lltqcafe.vn','1995-08-15',N'Quận 10, TP.HCM',    '2023-08-15', 5, 1); -- Quản lý (Acc demo login)
GO

-- AreaId: 1 = Tầng 1, 2 = Tầng 2, 3 = Sân vườn
INSERT INTO Area (Name) VALUES
(N'Tầng 1'),
(N'Tầng 2'),
(N'Sân vườn');
GO

INSERT INTO DiningTable (Code, AreaId, Capacity, Status) VALUES
('A01', 1, 4, 'Available'), -- Tầng 1
('A02', 1, 4, 'Available'),
('A03', 1, 2, 'Occupied'),
('B01', 2, 4, 'Available'), -- Tầng 2
('B02', 2, 6, 'Reserved'),
('B03', 2, 4, 'Available'),
('S01', 3, 4, 'Available'), -- Sân vườn
('S02', 3, 6, 'Available');
GO

-- CategoryId: 1 = Cà phê truyền thống, 2 = Cà phê pha máy, 3 = Trà trái cây nhiệt đới, 4 = Trà sữa & Macchiato, 5 = Đá xay & Sinh tố, 6 = Bánh tươi & Ăn nhẹ
INSERT INTO Category (Name) VALUES
(N'Cà phê truyền thống'),
(N'Cà phê pha máy'),
(N'Trà trái cây nhiệt đới'),
(N'Trà sữa & Macchiato'),
(N'Đá xay & Sinh tố'),
(N'Bánh tươi & Ăn nhẹ');
GO

-- Món (khớp MockDataService)
INSERT INTO MenuItem (Code, Name, CategoryId, Price, Description, IsActive) VALUES
('CF01', N'Cà phê đen đá phin truyền thống', 1, 29000, N'Cà phê Robusta Đắk Lắk đậm đà pha phin thủ công truyền thống.', 1),
('CF02', N'Cà phê sữa phin truyền thống',    1, 35000, N'Cà phê Robusta pha phin hòa quyện sữa đặc thơm béo.', 1),
('CF03', N'Bạc xỉu Mộc cốt dừa thơm',       1, 39000, N'Cà phê phin kết hợp sữa đặc, sữa tươi và cốt dừa tươi.', 1),
('CF04', N'Cà phê muối xứ Huế',             1, 42000, N'Cà phê phin thơm nồng kết hợp lớp kem muối béo nhẹ.', 1),
('PM01', N'Espresso đơn (Single Shot)',       2, 29000, N'1 shot Espresso chiết xuất từ hạt Arabica Cầu Đất.', 1),
('PM02', N'Espresso đúp (Double Shot)',       2, 35000, N'2 shot Espresso hạt Arabica Cầu Đất nguyên chất.', 1),
('PM03', N'Cappuccino Mộc Café',             2, 55000, N'Espresso đúp cân bằng cùng sữa tươi đánh bông mịn.', 1),
('TE01', N'Trà đào cam sả hạt chia',         3, 42000, N'Trà đào thanh ngọt kết hợp cam tươi, sả và hạt chia.', 1),
('TE02', N'Trà chanh leo nhiệt đới',          3, 39000, N'Chanh dây kết hợp trà Ceylon tươi mát.', 1),
('BK01', N'Bánh sừng bò Croissant bơ tỏi',  6, 32000, N'Bánh nướng nóng giòn vỏ ngàn lớp thơm bơ tỏi.', 1),
('BK02', N'Bánh phô mai việt quất New York', 6, 42000, N'Cheesecake phong cách New York phủ mứt việt quất.', 0); -- Tạm ngưng
GO

-- Nguyên liệu (khớp màn hình Quản lý kho M02)
-- IngredientId: 1=NL001, 2=NL014, 3=NL022, 4=NL005, 5=NL008, 6=NL018, 7=NL002, 8=NL016
INSERT INTO Ingredient (Code, Name, GroupName, Unit, ImportPrice, StockQuantity, MinStock, WarehouseLocation) VALUES
('NL001', N'Cà phê hạt Cầu Đất Arabica',       N'Cà phê',  N'gram (g)',   320, 1200, 2000, N'Kho mát quầy Bar'), -- Sắp hết
('NL014', N'Sữa đặc Ngôi Sao Phương Nam',      N'Sữa',     N'lon',      24000,    4,   10, N'Tủ trữ sữa quầy Bar'), -- Sắp hết
('NL022', N'Trà đen Phúc Long Hảo Hạng',      N'Trà',     N'gram (g)',   450,  300,  500, N'Kệ trà & syrup'), -- Sắp hết
('NL005', N'Sữa tươi thanh trùng Barista',     N'Sữa',     N'hộp',      35000,    0,    6, N'Tủ trữ sữa quầy Bar'), -- Hết hàng
('NL008', N'Đường mía Biên Hòa',               N'Đường',   N'kg',       26000,   15,    5, N'Kho khô'), -- An toàn
('NL018', N'Trái đào ngâm Kronos',             N'Topping', N'hộp',      42000,    8,    3, N'Kệ nguyên liệu Bar'), -- An toàn
('NL002', N'Hạt Cà Phê Robusta Buôn Ma Thuột', N'Cà phê',  N'gram (g)',   240, 8500, 2000, N'Kho mát quầy Bar'), -- An toàn
('NL016', N'Đá viên tinh khiết lọc RO',        N'Đá',      N'kg',        3300,  120,   30, N'Thùng đá Barista'); -- An toàn
GO

-- Định lượng món: (MenuItemId, IngredientId, Quantity)
INSERT INTO Recipe (MenuItemId, IngredientId, Quantity) VALUES
(1, 7, 20.000), -- CF01: 20g Robusta
(1, 8,  0.150), -- CF01: 0.15kg Đá
(2, 1, 20.000), -- CF02: 20g Arabica
(2, 2,  0.100), -- CF02: 0.1 lon Sữa đặc
(2, 8,  0.150), -- CF02: 0.15kg Đá
(8, 3,  5.000), -- TE01: 5g Trà đen
(8, 6,  0.200), -- TE01: 0.2 hộp Đào ngâm
(8, 8,  0.200); -- TE01: 0.2kg Đá
GO

INSERT INTO Supplier (Name, Phone, Address) VALUES
(N'Cầu Đất Farm',   '02633888999', N'Xuân Trường, Đà Lạt, Lâm Đồng'),
(N'NPP Vinamilk',   '02854155555', N'Quận 7, TP.HCM'),
(N'Phúc Long Tea',  '02862630377', N'Quận 1, TP.HCM');
GO

-- Phiếu nhập / xuất kho mẫu (EmployeeId 1 = NV001 Nguyễn Văn Hưng)
INSERT INTO StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES
('PN0001', 'Import', 1,    1, N'Nhập hàng định kỳ NCC Cầu Đất Farm'),
('PX0001', 'Export', NULL, 1, N'Xuất hủy (ẩm mốc) do túi thủng');
GO

INSERT INTO StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES
(1, 1, 1500.000, 320),  -- Nhập 1500g NL001
(2, 1,  500.000, NULL); -- Xuất hủy 500g NL001
GO

-- Voucher (khớp MockDataService M04)
INSERT INTO Voucher (Code, Name, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount, StartDate, EndDate, UsageLimit, UsedCount, IsActive) VALUES
('MOC10',      N'Ưu đãi giá vàng Mộc Café - Giảm 10%', 'Percent', 10,    30000, 100000, '2026-01-01', '2026-12-31 23:59:59', 200,  68,  1),
('CHAOBANMOI', N'Tặng khách hàng mới',                   'Amount',  20000, NULL,   50000, '2026-01-01', '2026-12-31 23:59:59', 500,  42,  1),
('HAPPYHOUR',  N'Giảm 15% khung 14h-17h',                'Percent', 15,    NULL,   80000, '2026-01-01', '2026-12-31 23:59:59', NULL, 312, 1),
('TRIANKHACH', N'Tri ân khách hàng thân thiết VIP',      'Percent', 25,    50000, 150000, '2026-01-01', '2026-12-31 23:59:59', 100,  0,   1),
('KHUVUC20K',  N'Khai trương khu vườn tầng 2',           'Amount',  20000, NULL,   90000, '2026-01-01', '2026-12-31 23:59:59', 150,  24,  0),
('CUOITUAN20', N'Bùng nổ tiệc cà phê cuối tuần',         'Percent', 20,    50000, 120000, '2026-01-01', '2026-12-31 23:59:59', 300,  110, 1);
GO

-- Ca làm việc: 1 = Sáng, 2 = Chiều, 3 = Tối
INSERT INTO Shift (Name, StartTime, EndTime) VALUES
(N'Sáng',  '07:00', '12:00'),
(N'Chiều', '12:00', '17:00'),
(N'Tối',   '17:00', '22:00');
GO

INSERT INTO ShiftAssignment (EmployeeId, ShiftId, WorkDate, Status) VALUES
(2, 1, '2026-11-30', 'Scheduled'), -- NV002 Lê Mỹ Hạnh - Ca Sáng
(3, 2, '2026-11-30', 'Scheduled'); -- NV003 Trần Đình Nam - Ca Chiều
GO

-- Đơn hàng mẫu (TableId 3 = A03, EmployeeId 2 = NV002 Lê Mỹ Hạnh, VoucherId 1 = MOC10)
INSERT INTO SaleOrder (Code, TableId, EmployeeId, VoucherId, Status, Subtotal, DiscountAmount, TotalAmount, PaidAt) VALUES
('DH0001', 3, 2, 1, 'Paid', 112000, 11200, 100800, GETDATE());
GO

-- Chi tiết đơn: 2x CF02 (MenuItemId=2) + 1x TE01 (MenuItemId=8)
INSERT INTO SaleOrderDetail (OrderId, MenuItemId, Quantity, UnitPrice, Note) VALUES
(1, 2, 2, 35000, N'Ít đá'),
(1, 8, 1, 42000, N'Ít đường');
GO

INSERT INTO Payment (OrderId, Method, Amount, AmountReceived, EmployeeId) VALUES
(1, 'Cash', 100800, 110000, 2);
GO

INSERT INTO Invoice (Code, OrderId) VALUES
('HD0001', 1);
GO
