-- Mở trực tiếp trong SSMS, F5 toàn bộ file. Không cần SQLCMD mode.
-- Dừng ứng dụng trước khi chạy. Bản gốc của các bảng số nhiều được giữ trong Legacy.
USE master;
GO
IF DB_ID(N'MocCafeDB') IS NULL EXEC(N'CREATE DATABASE MocCafeDB');
GO
USE MocCafeDB;
GO
IF DB_NAME() <> N'MocCafeDB' OR @@TRANCOUNT <> 0
    THROW 50000, 'Select MocCafeDB and close any pending transaction first.', 1;
SET XACT_ABORT ON;
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET QUOTED_IDENTIFIER ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @lock int;
    EXEC @lock=sys.sp_getapplock @Resource='MocCafeDB.Sync', @LockMode='Exclusive', @LockTimeout=5000;
    IF @lock<0 THROW 50001,'Database sync is already running.',1;

    -- 1. Nhận diện bộ bảng của Hiệp và phần POS cũ. Không ghi đè bộ bảng dở dang.
    DECLARE @base int, @catalog int, @sales int;
    SELECT @base=COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') AND name IN
        ('Role','Employee','PasswordResetOtp','Area','DiningTable','Category','MenuItem','Ingredient','Recipe','Supplier','StockTransaction','StockTransactionDetail','Voucher','SaleOrder','SaleOrderDetail','Payment','Invoice','Shift','ShiftAssignment');
    SELECT @catalog=COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') AND name IN
        ('Categories','Products','Ingredients','RecipeBOMs','Inventories','Vouchers');
    SELECT @sales=COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo') AND name IN
        ('Areas','DiningTables','Orders','OrderDetails');
    IF @base NOT IN (0,19) OR @catalog NOT IN (0,6) OR @sales NOT IN (0,4)
        THROW 50002,'Incomplete schema. No changes made.',1;

    -- 2. Chỉ tạo cấu trúc khi thiếu bộ 19 bảng. Không nạp dữ liệu thử.
    IF @base=0
    BEGIN
    EXEC(N'
CREATE TABLE dbo.Role (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name   NVARCHAR(50) NOT NULL UNIQUE
);

-- 2. Employee: Thông tin nhân viên và tài khoản đăng nhập hệ thống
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
CREATE TABLE dbo.Area (
    AreaId   INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(50) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1
);

-- 5. DiningTable: Danh sách bàn phục vụ tại quán
CREATE TABLE dbo.DiningTable (
    TableId  INT IDENTITY(1,1) PRIMARY KEY,
    Code     VARCHAR(10) NOT NULL UNIQUE,          -- Mã bàn (VD: A01, B03)
    AreaId   INT NOT NULL,
    Capacity INT NOT NULL CHECK (Capacity > 0),    -- Số chỗ ngồi
    Status   VARCHAR(20) NOT NULL DEFAULT ''Available'' CHECK (Status IN (''Available'', ''Occupied'', ''Reserved'')),
    IsActive BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (AreaId) REFERENCES dbo.Area(AreaId)
);

-- 6. Category: Danh mục nhóm món trong thực đơn
CREATE TABLE dbo.Category (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(50) NOT NULL UNIQUE,
    IsActive   BIT NOT NULL DEFAULT 1
);

-- 7. MenuItem: Danh sách món ăn / đồ uống bán tại quán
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
CREATE TABLE dbo.Ingredient (
    IngredientId      INT IDENTITY(1,1) PRIMARY KEY,
    Code              VARCHAR(10) NOT NULL UNIQUE,     -- Mã nguyên liệu (VD: NL001)
    Name              NVARCHAR(100) NOT NULL,
    GroupName         NVARCHAR(50) NOT NULL DEFAULT N''Cà phê'',
    Unit              NVARCHAR(20) NOT NULL,           -- Đơn vị tính (gram (g), ml, kg, hộp, lon...)
    ImportPrice       DECIMAL(18, 2) NOT NULL DEFAULT 0, -- Giá vốn / đơn vị
    StockQuantity     DECIMAL(18, 3) NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0), -- Tồn kho hiện tại
    MinStock          DECIMAL(18, 3) NOT NULL DEFAULT 0, -- Mức tối thiểu cảnh báo sắp hết
    WarehouseLocation NVARCHAR(100) NOT NULL DEFAULT N''Kho mát quầy Bar'',
    IsActive          BIT NOT NULL DEFAULT 1
);

-- 9. Recipe: Định lượng nguyên liệu cho từng món (bảng nối nhiều-nhiều MenuItem - Ingredient)
CREATE TABLE dbo.Recipe (
    MenuItemId   INT NOT NULL,
    IngredientId INT NOT NULL,
    Quantity     DECIMAL(18, 3) NOT NULL CHECK (Quantity > 0), -- Lượng dùng cho 1 ly/phần
    PRIMARY KEY (MenuItemId, IngredientId),
    FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItem(MenuItemId),
    FOREIGN KEY (IngredientId) REFERENCES dbo.Ingredient(IngredientId)
);

-- 10. Supplier: Danh sách nhà cung cấp nguyên liệu
CREATE TABLE dbo.Supplier (
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    Phone      VARCHAR(15),
    Address    NVARCHAR(200),
    IsActive   BIT NOT NULL DEFAULT 1
);

-- 11. StockTransaction: Phiếu nhập kho, xuất kho hoặc điều chỉnh tồn kho
CREATE TABLE dbo.StockTransaction (
    StockTransactionId INT IDENTITY(1,1) PRIMARY KEY,
    Code               VARCHAR(15) NOT NULL UNIQUE, -- Mã phiếu (PN0001, PX0001)
    Type               VARCHAR(10) NOT NULL CHECK (Type IN (''Import'', ''Export'', ''Adjust'')),
    SupplierId         INT NULL,                    -- Chỉ phiếu nhập mới có nhà cung cấp
    EmployeeId         INT NOT NULL,                -- Nhân viên lập phiếu
    Note               NVARCHAR(300),
    CreatedAt          DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (SupplierId) REFERENCES dbo.Supplier(SupplierId),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId)
);

-- 12. StockTransactionDetail: Chi tiết từng nguyên liệu trong phiếu kho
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
CREATE TABLE dbo.Voucher (
    VoucherId      INT IDENTITY(1,1) PRIMARY KEY,
    Code           VARCHAR(20) NOT NULL UNIQUE,     -- Mã voucher (VD: MOC10)
    Name           NVARCHAR(100) NOT NULL,
    DiscountType   VARCHAR(10) NOT NULL CHECK (DiscountType IN (''Percent'', ''Amount'')), -- Giảm theo % hoặc tiền mặt
    DiscountValue  DECIMAL(18, 0) NOT NULL CHECK (DiscountValue > 0),
    MaxDiscount    DECIMAL(18, 0),                  -- Mức giảm tối đa (nếu giảm theo %)
    MinOrderAmount DECIMAL(18, 0) NOT NULL DEFAULT 0, -- Đơn tối thiểu để áp dụng
    Scope          NVARCHAR(50) NOT NULL DEFAULT N''Tất cả'', -- Phạm vi áp dụng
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
CREATE TABLE dbo.SaleOrder (
    OrderId        INT IDENTITY(1,1) PRIMARY KEY,
    Code           VARCHAR(15) NOT NULL UNIQUE,     -- Mã đơn hàng (VD: DH0001)
    TableId        INT NULL,                        -- NULL nếu khách mua mang đi
    EmployeeId     INT NOT NULL,
    VoucherId      INT NULL,
    Status         VARCHAR(15) NOT NULL DEFAULT ''Open'' CHECK (Status IN (''Open'', ''Paid'', ''Cancelled'')),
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

-- 16. Payment: Thông tin thanh toán của đơn hàng
CREATE TABLE dbo.Payment (
    PaymentId      INT IDENTITY(1,1) PRIMARY KEY,
    OrderId        INT NOT NULL,
    Method         VARCHAR(15) NOT NULL CHECK (Method IN (''Cash'', ''Transfer'', ''Card'')),
    Amount         DECIMAL(18, 0) NOT NULL CHECK (Amount > 0),
    AmountReceived DECIMAL(18, 0),                  -- Tiền khách đưa (dùng tính tiền thối)
    PaidAt         DATETIME NOT NULL DEFAULT GETDATE(),
    EmployeeId     INT NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES dbo.SaleOrder(OrderId),
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId)
);

-- 17. Invoice: Hóa đơn xuất ra sau khi đơn hàng đã thanh toán (quan hệ 1-1 với SaleOrder)
CREATE TABLE dbo.Invoice (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    Code      VARCHAR(15) NOT NULL UNIQUE,          -- Mã hóa đơn (VD: HD0001)
    OrderId   INT NOT NULL UNIQUE,
    IssuedAt  DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (OrderId) REFERENCES dbo.SaleOrder(OrderId)
);

-- 18. Shift: Các ca làm việc mẫu (Sáng, Chiều, Tối)
CREATE TABLE dbo.Shift (
    ShiftId   INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(30) NOT NULL UNIQUE,
    StartTime TIME NOT NULL,
    EndTime   TIME NOT NULL
);

-- 19. ShiftAssignment: Bảng xếp lịch ca làm việc cho nhân viên theo ngày
CREATE TABLE dbo.ShiftAssignment (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId   INT NOT NULL,
    ShiftId      INT NOT NULL,
    WorkDate     DATE NOT NULL,
    Status       VARCHAR(15) NOT NULL DEFAULT ''Scheduled'' CHECK (Status IN (''Scheduled'', ''Completed'', ''Absent'')),
    UNIQUE (EmployeeId, ShiftId, WorkDate),         -- Tránh xếp trùng 1 nhân viên vào cùng ca trong ngày
    FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(EmployeeId),
    FOREIGN KEY (ShiftId) REFERENCES dbo.Shift(ShiftId)
);
    ');

    END;

    -- 3. Bổ sung các cột POS cho bộ 19 bảng gốc.
    IF COL_LENGTH('dbo.Area','MapArea') IS NULL
    BEGIN
    EXEC(N'
ALTER TABLE Area ADD MapArea int NOT NULL DEFAULT 0 CHECK(MapArea BETWEEN 0 AND 2);
ALTER TABLE DiningTable ADD TableName nvarchar(150), TableType nvarchar(60) NOT NULL DEFAULT N''Bàn vuông'',
    MaxSeats int, State int NOT NULL DEFAULT 0 CHECK(State BETWEEN 0 AND 3);
ALTER TABLE SaleOrder ADD Guests int NOT NULL DEFAULT 1, Revision int NOT NULL DEFAULT 1;
ALTER TABLE SaleOrder ALTER COLUMN EmployeeId int NULL;
ALTER TABLE SaleOrderDetail ALTER COLUMN Note nvarchar(500) NULL;
ALTER TABLE SaleOrderDetail ADD ProductName nvarchar(150);
ALTER TABLE Payment ALTER COLUMN EmployeeId int NULL;
ALTER TABLE Payment ADD Cashier nvarchar(150);
    ');
    EXEC(N'
UPDATE Area SET MapArea=CASE Name WHEN N''Sân vườn'' THEN 1 WHEN N''Tầng 2'' THEN 2 ELSE 0 END;
UPDATE DiningTable SET TableName=N''Bàn ''+Code, MaxSeats=Capacity,
    State=CASE WHEN Status=''Reserved'' THEN 3
               WHEN EXISTS(SELECT 1 FROM SaleOrder o WHERE o.TableId=DiningTable.TableId AND o.Status=''Open'') THEN 1
               WHEN Status=''Occupied'' THEN 2 ELSE 0 END;
ALTER TABLE DiningTable ALTER COLUMN TableName nvarchar(150) NOT NULL;
ALTER TABLE DiningTable ALTER COLUMN MaxSeats int NOT NULL;
ALTER TABLE DiningTable ADD CHECK(MaxSeats>=Capacity);
-- SQL Server tự đặt tên ràng buộc cho cột Status cũ.
DECLARE @ddl nvarchar(max)='''';
SELECT @ddl += ''ALTER TABLE DiningTable DROP CONSTRAINT ''+QUOTENAME(name)+'';''
FROM sys.objects WHERE parent_object_id=OBJECT_ID(''DiningTable'') AND type IN (''D'',''C'')
AND OBJECT_DEFINITION(object_id) LIKE ''%Available%'';
EXEC(@ddl);
ALTER TABLE DiningTable DROP COLUMN Status;
UPDATE d SET ProductName=m.Name FROM SaleOrderDetail d JOIN MenuItem m ON m.MenuItemId=d.MenuItemId;
ALTER TABLE SaleOrderDetail ALTER COLUMN ProductName nvarchar(150) NOT NULL;
    ');

    END;
    IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.SaleOrder') AND name='OneOpenSale')
        EXEC(N'CREATE UNIQUE INDEX OneOpenSale ON dbo.SaleOrder(TableId) WHERE Status=''Open''');
    IF COLUMNPROPERTY(OBJECT_ID('dbo.StockTransaction'),'EmployeeId','AllowsNull')=0
        ALTER TABLE dbo.StockTransaction ALTER COLUMN EmployeeId int NULL;

    IF (@catalog>0 OR @sales>0) AND SCHEMA_ID('Legacy') IS NULL
        EXEC('CREATE SCHEMA Legacy AUTHORIZATION dbo');

    -- 4. Nhập danh mục cũ một lần. Bảng gốc giữ nguyên cả các trường ứng dụng mới không dùng.
    IF @catalog=6
    BEGIN
    EXEC(N'
INSERT dbo.Category(Name,IsActive)
SELECT c.CategoryName,MAX(CASE WHEN c.Status=N''Đang kinh doanh'' THEN 1 ELSE 0 END)
FROM dbo.Categories c WHERE NOT EXISTS(SELECT 1 FROM dbo.Category WHERE Name=c.CategoryName)
GROUP BY c.CategoryName;

-- Mã trùng không đồng nghĩa với cùng nguyên liệu. Không cộng dồn tồn kho.
SELECT i.IngredientId AS OldCode,CASE WHEN x.Code IS NULL THEN i.IngredientId ELSE ''L''+i.IngredientId END AS NewCode
INTO #IngredientMap FROM dbo.Ingredients i LEFT JOIN dbo.Ingredient x ON x.Code=i.IngredientId;
INSERT dbo.Ingredient(Code,Name,GroupName,Unit,ImportPrice,StockQuantity,MinStock,WarehouseLocation)
SELECT m.NewCode,i.IngredientName,N''Khác'',i.Unit,i.ImportPrice,COALESCE(i.StockQuantity,0),
       COALESCE(i.MinStock,0),COALESCE(i.WarehouseLocation,'''')
FROM dbo.Ingredients i JOIN #IngredientMap m ON m.OldCode=i.IngredientId;

SELECT p.ProductId AS OldCode,CASE WHEN x.Code IS NULL THEN p.ProductId
       WHEN x.Name=p.ProductName AND x.Price=p.Price AND NOT EXISTS
            (SELECT 1 FROM dbo.RecipeBOMs b WHERE b.ProductId=p.ProductId) THEN x.Code
       ELSE ''L''+p.ProductId END AS NewCode
INTO #ProductMap FROM dbo.Products p LEFT JOIN dbo.MenuItem x ON x.Code=p.ProductId;
INSERT dbo.MenuItem(Code,Name,CategoryId,Price,Description,ImageUrl,IsActive)
SELECT m.NewCode,p.ProductName,c.CategoryId,p.Price,p.Description,p.ImagePath,
       CASE WHEN p.Status=N''Đang bán'' THEN 1 ELSE 0 END
FROM dbo.Products p JOIN #ProductMap m ON m.OldCode=p.ProductId
JOIN dbo.Categories k ON k.CategoryId=p.CategoryId JOIN dbo.Category c ON c.Name=k.CategoryName
WHERE NOT EXISTS(SELECT 1 FROM dbo.MenuItem WHERE Code=m.NewCode AND Code=m.OldCode);
INSERT dbo.Recipe(MenuItemId,IngredientId,Quantity)
SELECT p.MenuItemId,i.IngredientId,SUM(b.Quantity)
FROM dbo.RecipeBOMs b JOIN #ProductMap pm ON pm.OldCode=b.ProductId
JOIN #IngredientMap im ON im.OldCode=b.IngredientId
JOIN dbo.Ingredient i ON i.Code=im.NewCode JOIN dbo.MenuItem p ON p.Code=pm.NewCode
GROUP BY p.MenuItemId,i.IngredientId;

INSERT dbo.Voucher(Code,Name,DiscountType,DiscountValue,MaxDiscount,MinOrderAmount,Scope,UsageLimit,
                   UsedCount,LimitPerOrder,StartDate,EndDate,IsActive,Note)
SELECT CASE WHEN x.Code IS NULL THEN v.VoucherCode ELSE ''L''+v.VoucherCode END,v.ProgramName,
       CASE v.DiscountType WHEN ''PhanTram'' THEN ''Percent'' ELSE ''Amount'' END,
       v.DiscountValue,NULLIF(v.MaxDiscount,0),COALESCE(v.MinOrder,0),COALESCE(v.Scope,N''Tất cả''),
       NULLIF(v.TotalUsage,0),COALESCE(v.UsedCount,0),COALESCE(v.LimitPerOrder,1),
       v.StartDate,v.EndDate,COALESCE(v.IsActive,1),v.Note
FROM dbo.Vouchers v LEFT JOIN dbo.Voucher x ON x.Code=v.VoucherCode;

SELECT h.TransactionId,CONCAT(''OLD-'',ROW_NUMBER() OVER(ORDER BY h.TransactionId)) AS Code
INTO #History FROM dbo.Inventories h;
INSERT dbo.StockTransaction(Code,Type,CreatedAt,Note)
SELECT m.Code,CASE WHEN h.TransactionType IN (N''Điều chỉnh'',''Adjust'') THEN ''Adjust''
                   WHEN h.CurrentStock<h.PreviousStock THEN ''Export'' ELSE ''Import'' END,
       h.TransactionDate,h.Note
FROM dbo.Inventories h JOIN #History m ON m.TransactionId=h.TransactionId;
INSERT dbo.StockTransactionDetail(StockTransactionId,IngredientId,Quantity,UnitCost)
SELECT t.StockTransactionId,i.IngredientId,h.CurrentStock-h.PreviousStock,h.UnitPrice
FROM dbo.Inventories h JOIN #History m ON m.TransactionId=h.TransactionId
JOIN dbo.StockTransaction t ON t.Code=m.Code
JOIN #IngredientMap im ON im.OldCode=h.IngredientId JOIN dbo.Ingredient i ON i.Code=im.NewCode;

ALTER SCHEMA Legacy TRANSFER dbo.Inventories;
ALTER SCHEMA Legacy TRANSFER dbo.RecipeBOMs;
ALTER SCHEMA Legacy TRANSFER dbo.Products;
ALTER SCHEMA Legacy TRANSFER dbo.Ingredients;
ALTER SCHEMA Legacy TRANSFER dbo.Categories;
ALTER SCHEMA Legacy TRANSFER dbo.Vouchers;

-- Các view cũ chỉ đọc bản lưu. Giữ nguyên định nghĩa cột của Hiệp.
IF OBJECT_ID(''dbo.DanhMuc'',''V'') IS NOT NULL EXEC(N''ALTER VIEW dbo.DanhMuc AS
SELECT CategoryId AS MaDanhMuc, CategoryName AS TenDanhMuc, DisplayOrder AS ThuTuHienThi, Status AS TrangThai
FROM Legacy.Categories;'');
IF OBJECT_ID(''dbo.Mon'',''V'') IS NOT NULL EXEC(N''ALTER VIEW dbo.Mon AS
SELECT ProductId AS MaMon, ProductName AS TenMon, CategoryId AS MaDanhMuc, Price AS GiaBan,
       CostPrice AS GiaVonBOM, Description AS MoTa, ImagePath AS HinhAnhPath, Status AS TrangThai,
       HasRecipe AS CoDinhLuong, CreatedAt AS NgayTao
FROM Legacy.Products;'');
IF OBJECT_ID(''dbo.NguyenLieu'',''V'') IS NOT NULL EXEC(N''ALTER VIEW dbo.NguyenLieu AS
SELECT IngredientId AS MaNL, IngredientName AS TenNL, Unit AS DVT, ImportPrice AS DonGiaNhap,
       StockQuantity AS TonKhoHienTai, MinStock AS DinhMucToiThieu, WarehouseLocation AS ViTriKho,
       StockStatus AS TrangThaiTonKho
FROM Legacy.Ingredients;'');
IF OBJECT_ID(''dbo.DinhLuongBOM'',''V'') IS NOT NULL EXEC(N''ALTER VIEW dbo.DinhLuongBOM AS
SELECT Id, ProductId AS MaMon, IngredientId AS MaNL, Quantity AS DinhLuong, Unit AS DVT,
       UnitPrice AS DonGiaQuyDoi, CostPrice AS ThanhTienGiaVon, Note AS GhiChu
FROM Legacy.RecipeBOMs;'');
IF OBJECT_ID(''dbo.Voucher_KhuyenMai'',''V'') IS NOT NULL EXEC(N''ALTER VIEW dbo.Voucher_KhuyenMai AS
SELECT VoucherCode AS MaVoucher, ProgramName AS TenVoucher, DiscountType AS LoaiGiamGia,
       DiscountValue AS GiaTriGiam, MaxDiscount AS GiamToiDa, MinOrder AS DonToiThieu,
       Scope AS PhamViApDung, TotalUsage AS TongLuotPhatHanh, UsedCount AS LuotDaDung,
       LimitPerOrder AS LuotDungMoiDon, StartDate AS NgayBatDau, EndDate AS NgayKetThuc,
       Status AS TrangThai
FROM Legacy.Vouchers;'');
    ');

    END;
    -- 5. Giữ cả các giao dịch POS đã phát sinh, không tự tạo bàn hoặc đơn mẫu.
    IF @sales=4
    BEGIN
    EXEC(N'
INSERT dbo.Area(Name,MapArea)
SELECT AreaName,MapArea FROM dbo.Areas WHERE AreaName NOT IN (SELECT Name FROM dbo.Area);
SELECT t.TableId AS OldCode,CASE WHEN x.Code IS NULL THEN t.TableId ELSE ''L''+t.TableId END AS NewCode
INTO #TableMap FROM dbo.DiningTables t LEFT JOIN dbo.DiningTable x ON x.Code=t.TableId;
INSERT dbo.DiningTable(Code,TableName,AreaId,TableType,Capacity,MaxSeats,State,IsActive)
SELECT m.NewCode,t.TableName,a.AreaId,t.TableType,t.Seats,t.MaxSeats,t.State,1-t.Archived
FROM dbo.DiningTables t JOIN #TableMap m ON m.OldCode=t.TableId JOIN dbo.Area a ON a.Name=t.AreaName;

IF EXISTS(SELECT 1 FROM dbo.Orders o WHERE NOT EXISTS
    (SELECT 1 FROM dbo.OrderDetails d WHERE d.OrderId=o.OrderId))
    THROW 50004,''Order without details. Check source data.'',1;
IF EXISTS(SELECT 1 FROM dbo.OrderDetails d WHERE NOT EXISTS
    (SELECT 1 FROM dbo.MenuItem m WHERE m.Code=d.ProductId))
    THROW 50005,''Unknown product code in old order. Check MenuItem.'',1;

-- POS cũ chỉ áp dụng MOC10, tối đa 30.000 đồng.
INSERT dbo.SaleOrder(Code,TableId,Guests,VoucherId,Status,Revision,CreatedAt,PaidAt,Subtotal,DiscountAmount,TotalAmount)
SELECT o.OrderId,t.TableId,o.Guests,v.VoucherId,
       CASE o.Status WHEN 0 THEN ''Open'' WHEN 1 THEN ''Cancelled'' ELSE ''Paid'' END,
       o.Revision,o.OpenedAt,o.PaidAt,s.Amount,b.Discount,s.Amount-b.Discount
FROM dbo.Orders o LEFT JOIN #TableMap tm ON tm.OldCode=o.TableId
LEFT JOIN dbo.DiningTable t ON t.Code=tm.NewCode LEFT JOIN dbo.Voucher v ON v.Code=o.Voucher
CROSS APPLY(SELECT SUM(d.Quantity*d.UnitPrice) AS Amount FROM dbo.OrderDetails d WHERE d.OrderId=o.OrderId) s
CROSS APPLY(SELECT CASE WHEN o.Voucher<>''MOC10'' THEN 0 WHEN s.Amount>=300000 THEN 30000
                        ELSE ROUND(s.Amount*0.1,0) END AS Discount) b;
INSERT dbo.SaleOrderDetail(OrderId,MenuItemId,ProductName,Quantity,UnitPrice,Note)
SELECT s.OrderId,m.MenuItemId,d.ProductName,d.Quantity,d.UnitPrice,d.Note
FROM dbo.OrderDetails d JOIN dbo.SaleOrder s ON s.Code=d.OrderId
JOIN dbo.MenuItem m ON m.Code=d.ProductId ORDER BY d.OrderId,d.LineNumber;
INSERT dbo.Payment(OrderId,Method,Amount,AmountReceived,PaidAt,Cashier)
SELECT s.OrderId,CASE o.Method WHEN N''Tiền mặt'' THEN ''Cash'' WHEN N''Thẻ POS'' THEN ''Card''
                     WHEN N''Chuyển khoản'' THEN ''Transfer'' END,s.TotalAmount,o.Received,o.PaidAt,o.Cashier
FROM dbo.Orders o JOIN dbo.SaleOrder s ON s.Code=o.OrderId WHERE o.Status=2;
INSERT dbo.Invoice(Code,OrderId,IssuedAt)
SELECT STUFF(o.OrderId,1,2,''HD''),s.OrderId,o.PaidAt FROM dbo.Orders o
JOIN dbo.SaleOrder s ON s.Code=o.OrderId WHERE o.Status=2;
ALTER SCHEMA Legacy TRANSFER dbo.OrderDetails;
ALTER SCHEMA Legacy TRANSFER dbo.Orders;
ALTER SCHEMA Legacy TRANSFER dbo.DiningTables;
ALTER SCHEMA Legacy TRANSFER dbo.Areas;
    ');

    END;
    -- 6. Không lùi số đơn khi chạy lại hoặc sau khi nhập đơn cũ.
    DECLARE @next bigint;
    EXEC sys.sp_executesql N'SELECT @n=COALESCE(MAX(TRY_CONVERT(bigint,SUBSTRING(Code,3,30))),0)+1
        FROM dbo.SaleOrder WHERE Code LIKE ''DH%''',N'@n bigint OUTPUT',@n=@next OUTPUT;
    DECLARE @number varchar(20)=CONVERT(varchar(20),@next);
    IF OBJECT_ID('dbo.SalesOrderNumber') IS NULL
        EXEC('CREATE SEQUENCE dbo.SalesOrderNumber AS int START WITH '+@number);
    ELSE IF EXISTS(SELECT 1 FROM sys.sequences WHERE object_id=OBJECT_ID('dbo.SalesOrderNumber')
                   AND CONVERT(bigint,current_value)<@next-1)
        EXEC('ALTER SEQUENCE dbo.SalesOrderNumber RESTART WITH '+@number);
    COMMIT;
    PRINT N'Đồng bộ MocCafeDB thành công.';
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK;
    THROW;
END CATCH;
