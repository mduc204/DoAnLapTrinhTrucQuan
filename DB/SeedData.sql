-- 2. Chỉ chạy trên database thử nghiệm mới tạo bằng DataBase_DoAn.sql.
USE MocCafeDB;
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
DECLARE @ThemDoanhThuMau bit = 0; -- Đổi thành 1 trước lần chạy đầu để thêm đơn mô phỏng.

-- Dữ liệu mẫu liên kết theo ID từ 1 nên không trộn với dữ liệu đã có.
IF EXISTS (SELECT 1 FROM sys.identity_columns
           WHERE OBJECT_SCHEMA_NAME(object_id) = 'dbo' AND last_value IS NOT NULL)
BEGIN
    PRINT N'Đã có dữ liệu hoặc ID đã được sử dụng. Bỏ qua dữ liệu mẫu.';
    RETURN;
END;

BEGIN TRANSACTION;

-- RoleId: 1 = Phục vụ, 2 = Thu ngân, 3 = Quản kho, 4 = Pha chế, 5 = Quản lý
INSERT INTO dbo.Role (Name) VALUES
(N'Phục vụ'),   -- RoleId = 1
(N'Thu ngân'),  -- RoleId = 2
(N'Quản kho'),  -- RoleId = 3
(N'Pha chế'),   -- RoleId = 4
(N'Quản lý');   -- RoleId = 5

-- Nhân viên (khớp UcM05 và tài khoản đăng nhập A01Login / A03Personalinfo, mật khẩu mẫu: Cafe@123 đã hash PBKDF2-SHA256)
INSERT INTO dbo.Employee (Code, FullName, Username, PasswordHash, Phone, Email, BirthDate, Address, HireDate, RoleId, IsActive) VALUES
('NV001', N'Nguyễn Văn Hưng', 'hung.nguyen', 'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0908123456', 'hung.nguyen@moccafe.vn',  '1996-05-12', N'Quận 1, TP.HCM',     '2022-03-01', 5, 1), -- Quản lý
('NV002', N'Lê Mỹ Hạnh',      'hanh.le',     'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0912345678', 'hanh.le@moccafe.vn',      '2000-09-20', N'Quận 3, TP.HCM',     '2022-06-15', 2, 1), -- Thu ngân
('NV003', N'Trần Đình Nam',   'nam.tran',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0988567890', 'nam.tran@moccafe.vn',     '2001-11-04', N'Bình Thạnh, TP.HCM', '2023-01-10', 1, 1), -- Phục vụ
('NV004', N'Ngô Thùy Linh',   'linh.ngo',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0934998112', 'linh.ngo@moccafe.vn',     '2002-02-18', N'Thủ Đức, TP.HCM',    '2023-05-20', 3, 1), -- Quản kho
('NV005', N'Võ Minh Trí',     'tri.vo',      'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0977441230', 'tri.vo@moccafe.vn',       '1999-07-10', N'Gò Vấp, TP.HCM',     '2023-08-01', 4, 0), -- Pha chế (Tạm khóa)
('NV006', N'Hoàng Bách',      'bach.hoang',  'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0903881772', 'bach.hoang@moccafe.vn',   '2001-04-22', N'Phú Nhuận, TP.HCM',  '2023-10-15', 1, 1), -- Phục vụ
('NV007', N'Đỗ Quỳnh Nga',    'nga.do',      'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0918776554', 'nga.do@moccafe.vn',       '2002-12-01', N'Quận 7, TP.HCM',     '2024-01-08', 2, 1), -- Thu ngân
('NV014', N'Phan Tuấn Anh',   'anh.phan',    'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0966223901', 'anh.phan@moccafe.vn',     '1998-03-14', N'Tân Bình, TP.HCM',   '2021-07-01', 1, 0), -- Phục vụ (Đã nghỉ)
('NV000', N'Trần Văn An',     'an.tran',     'PBKDF2$100000$j/chIk1gqiMVBxMHuy9O4A==$hw4zX1Eocr9O3z840RTM44ZthsxisUxAaFEIGqoD3A4=', '0909998877', 'tranvanan.pos@lltqcafe.vn','1995-08-15',N'Quận 10, TP.HCM',    '2023-08-15', 5, 1); -- Quản lý (Acc demo login)

-- AreaId: 1 = Tầng 1, 2 = Tầng 2, 3 = Sân vườn
INSERT INTO dbo.Area (Name) VALUES
(N'Tầng 1'),
(N'Tầng 2'),
(N'Sân vườn');

INSERT INTO dbo.DiningTable (Code, AreaId, Capacity, Status) VALUES
('A01', 1, 4, 'Available'), -- Tầng 1
('A02', 1, 4, 'Available'),
('A03', 1, 2, 'Occupied'),
('B01', 2, 4, 'Available'), -- Tầng 2
('B02', 2, 6, 'Reserved'),
('B03', 2, 4, 'Available'),
('S01', 3, 4, 'Available'), -- Sân vườn
('S02', 3, 6, 'Available');

-- CategoryId: 1 = Cà phê truyền thống, 2 = Cà phê pha máy, 3 = Trà trái cây nhiệt đới, 4 = Trà sữa & Macchiato, 5 = Đá xay & Sinh tố, 6 = Bánh tươi & Ăn nhẹ
INSERT INTO dbo.Category (Name) VALUES
(N'Cà phê truyền thống'),
(N'Cà phê pha máy'),
(N'Trà trái cây nhiệt đới'),
(N'Trà sữa & Macchiato'),
(N'Đá xay & Sinh tố'),
(N'Bánh tươi & Ăn nhẹ');

-- Món (khớp MockDataService)
INSERT INTO dbo.MenuItem (Code, Name, CategoryId, Price, Description, IsActive) VALUES
('CF01', N'Cà phê đen đá phin truyền thống', 1, 29000, N'Cà phê Robusta Đắk Lắk đậm đà pha phin thủ công truyền thống.', 1),
('CF02', N'Cà phê sữa phin truyền thống',    1, 35000, N'Cà phê Robusta pha phin hòa quyện sữa đặc thơm béo.', 1),
('CF03', N'Bạc xỉu Mộc cốt dừa thơm',       1, 39000, N'Cà phê phin kết hợp sữa đặc, sữa tươi và cốt dừa tươi.', 1),
('CF04', N'Cà phê muối xứ Huế',             1, 42000, N'Cà phê phin thơm nồng kết hợp lớp kem muối béo nhẹ.', 1),
('PM01', N'Espresso đơn (Single Shot)',       2, 29000, N'1 shot Espresso chiết xuất từ hạt Arabica Cầu Đất.', 1),
('PM02', N'Espresso đúp (Double Shot)',       2, 35000, N'2 shot Espresso hạt Arabica Cầu Đất nguyên chất.', 1),
('PM03', N'Cappuccino Mộc Cafe',             2, 55000, N'Espresso đúp cân bằng cùng sữa tươi đánh bông mịn.', 1),
('TE01', N'Trà đào cam sả hạt chia',         3, 42000, N'Trà đào thanh ngọt kết hợp cam tươi, sả và hạt chia.', 1),
('TE02', N'Trà chanh leo nhiệt đới',          3, 39000, N'Chanh dây kết hợp trà Ceylon tươi mát.', 1),
('BK01', N'Bánh sừng bò Croissant bơ tỏi',  6, 32000, N'Bánh nướng nóng giòn vỏ ngàn lớp thơm bơ tỏi.', 1),
('BK02', N'Bánh phô mai việt quất New York', 6, 42000, N'Cheesecake phong cách New York phủ mứt việt quất.', 0); -- Tạm ngưng

-- Nguyên liệu (khớp màn hình Quản lý kho M02)
-- IngredientId: 1=NL001, 2=NL014, 3=NL022, 4=NL005, 5=NL008, 6=NL018, 7=NL002, 8=NL016
INSERT INTO dbo.Ingredient (Code, Name, GroupName, Unit, ImportPrice, StockQuantity, MinStock, WarehouseLocation) VALUES
('NL001', N'Cà phê hạt Cầu Đất Arabica',       N'Cà phê',  N'gram (g)',   320, 1200, 2000, N'Kho mát quầy Bar'), -- Sắp hết
('NL014', N'Sữa đặc Ngôi Sao Phương Nam',      N'Sữa',     N'lon',      24000,    4,   10, N'Tủ trữ sữa quầy Bar'), -- Sắp hết
('NL022', N'Trà đen Phúc Long Hảo Hạng',      N'Trà',     N'gram (g)',   450,  300,  500, N'Kệ trà & syrup'), -- Sắp hết
('NL005', N'Sữa tươi thanh trùng Barista',     N'Sữa',     N'hộp',      35000,    0,    6, N'Tủ trữ sữa quầy Bar'), -- Hết hàng
('NL008', N'Đường mía Biên Hòa',               N'Đường',   N'kg',       26000,   15,    5, N'Kho khô'), -- An toàn
('NL018', N'Trái đào ngâm Kronos',             N'Topping', N'hộp',      42000,    8,    3, N'Kệ nguyên liệu Bar'), -- An toàn
('NL002', N'Hạt Cà Phê Robusta Buôn Ma Thuột', N'Cà phê',  N'gram (g)',   240, 8500, 2000, N'Kho mát quầy Bar'), -- An toàn
('NL016', N'Đá viên tinh khiết lọc RO',        N'Đá',      N'kg',        3300,  120,   30, N'Thùng đá Barista'); -- An toàn

-- Định lượng món: (MenuItemId, IngredientId, Quantity)
INSERT INTO dbo.Recipe (MenuItemId, IngredientId, Quantity) VALUES
(1, 7, 20.000), -- CF01: 20g Robusta
(1, 8,  0.150), -- CF01: 0.15kg Đá
(2, 1, 20.000), -- CF02: 20g Arabica
(2, 2,  0.100), -- CF02: 0.1 lon Sữa đặc
(2, 8,  0.150), -- CF02: 0.15kg Đá
(8, 3,  5.000), -- TE01: 5g Trà đen
(8, 6,  0.200), -- TE01: 0.2 hộp Đào ngâm
(8, 8,  0.200); -- TE01: 0.2kg Đá

INSERT INTO dbo.Supplier (Name, Phone, Address) VALUES
(N'Cầu Đất Farm',   '02633888999', N'Xuân Trường, Đà Lạt, Lâm Đồng'),
(N'NPP Vinamilk',   '02854155555', N'Quận 7, TP.HCM'),
(N'Phúc Long Tea',  '02862630377', N'Quận 1, TP.HCM');

-- Phiếu nhập / xuất kho mẫu (EmployeeId 1 = NV001 Nguyễn Văn Hưng)
INSERT INTO dbo.StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES
('PN0001', 'Import', 1,    1, N'Nhập hàng định kỳ NCC Cầu Đất Farm'),
('PX0001', 'Export', NULL, 1, N'Xuất hủy (ẩm mốc) do túi thủng');

INSERT INTO dbo.StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES
(1, 1, 1500.000, 320),  -- Nhập 1500g NL001
(2, 1,  500.000, NULL); -- Xuất hủy 500g NL001

-- Voucher (khớp MockDataService M04)
INSERT INTO dbo.Voucher (Code, Name, DiscountType, DiscountValue, MaxDiscount, MinOrderAmount, StartDate, EndDate, UsageLimit, UsedCount, IsActive) VALUES
('MOC10',      N'Ưu đãi giá vàng Mộc Cafe - Giảm 10%', 'Percent', 10,    30000, 100000, '2026-01-01', '2026-12-31 23:59:59', 200,  68,  1),
('CHAOBANMOI', N'Tặng khách hàng mới',                   'Amount',  20000, NULL,   50000, '2026-01-01', '2026-12-31 23:59:59', 500,  42,  1),
('HAPPYHOUR',  N'Giảm 15% khung 14h-17h',                'Percent', 15,    NULL,   80000, '2026-01-01', '2026-12-31 23:59:59', NULL, 312, 1),
('TRIANKHACH', N'Tri ân khách hàng thân thiết VIP',      'Percent', 25,    50000, 150000, '2026-01-01', '2026-12-31 23:59:59', 100,  0,   1),
('KHUVUC20K',  N'Khai trương khu vườn tầng 2',           'Amount',  20000, NULL,   90000, '2026-01-01', '2026-12-31 23:59:59', 150,  24,  0),
('CUOITUAN20', N'Bùng nổ tiệc cà phê cuối tuần',         'Percent', 20,    50000, 120000, '2026-01-01', '2026-12-31 23:59:59', 300,  110, 1);

-- Ca làm việc: 1 = Sáng, 2 = Chiều, 3 = Tối
INSERT INTO dbo.Shift (Name, StartTime, EndTime) VALUES
(N'Sáng',  '07:00', '12:00'),
(N'Chiều', '12:00', '17:00'),
(N'Tối',   '17:00', '22:00');

INSERT INTO dbo.ShiftAssignment (EmployeeId, ShiftId, WorkDate, Status) VALUES
(2, 1, '2026-11-30', 'Scheduled'), -- NV002 Lê Mỹ Hạnh - Ca Sáng
(3, 2, '2026-11-30', 'Scheduled'); -- NV003 Trần Đình Nam - Ca Chiều

-- Đơn hàng mẫu (TableId 3 = A03, EmployeeId 2 = NV002 Lê Mỹ Hạnh, VoucherId 1 = MOC10)
INSERT INTO dbo.SaleOrder (Code, TableId, EmployeeId, VoucherId, Status, Subtotal, DiscountAmount, TotalAmount, PaidAt) VALUES
('DH0001', 3, 2, 1, 'Paid', 112000, 11200, 100800, GETDATE());

-- Chi tiết đơn: 2x CF02 (MenuItemId=2) + 1x TE01 (MenuItemId=8)
INSERT INTO dbo.SaleOrderDetail (OrderId, MenuItemId, Quantity, UnitPrice, Note) VALUES
(1, 2, 2, 35000, N'Ít đá'),
(1, 8, 1, 42000, N'Ít đường');

INSERT INTO dbo.Payment (OrderId, Method, Amount, AmountReceived, EmployeeId) VALUES
(1, 'Cash', 100800, 110000, 2);

INSERT INTO dbo.Invoice (Code, OrderId) VALUES
('HD0001', 1);

-- Đơn mô phỏng có thể có giờ thanh toán đến 21:59 hôm nay.
IF @ThemDoanhThuMau = 1
BEGIN
    DECLARE @today date=CONVERT(date,GETDATE()), @tag nvarchar(50)=N'MOC-REVIEW-REVENUE-V1';
    DECLARE @voucher int;
    DECLARE @recipes TABLE(MenuItemId int, IngredientId int, Quantity decimal(18,3));
    INSERT @recipes
    SELECT m.MenuItemId,i.IngredientId,v.qty
    FROM (VALUES ('PM01','NL001',9.000),('PM02','NL001',18.000),
                 ('PM03','NL001',18.000),('PM03','NL005',0.150)) v(item,ingredient,qty)
    JOIN MenuItem m ON m.Code=v.item JOIN Ingredient i ON i.Code=v.ingredient;

    IF (SELECT COUNT(*) FROM @recipes)<>4 OR EXISTS
       (SELECT 1 FROM Recipe WHERE MenuItemId IN (SELECT MenuItemId FROM @recipes))
        THROW 50001,'Unexpected recipe data. No changes made.',1;
    INSERT Recipe(MenuItemId,IngredientId,Quantity) SELECT MenuItemId,IngredientId,Quantity FROM @recipes;
    DECLARE @a int=(SELECT EmployeeId FROM Employee WHERE Code='NV002'),
            @b int=(SELECT EmployeeId FROM Employee WHERE Code='NV007'),
            @days int=DAY(@today)*2;
    IF @days<14 SET @days=14;
    DECLARE @first date=DATEADD(day,1-@days,@today);
    INSERT Voucher(Code,Name,DiscountType,DiscountValue,MinOrderAmount,StartDate,EndDate,IsActive,Note)
    VALUES('RVDEMO10',N'Review 10%','Percent',10,0,@first,DATEADD(second,86399,CAST(@today AS datetime)),0,@tag);
    SET @voucher=SCOPE_IDENTITY();

    CREATE TABLE #sales(Code varchar(15) PRIMARY KEY, PaidAt datetime, EmployeeId int, Method varchar(15), Promo bit, Seed int);
    DECLARE @d int=0, @n int, @hour int;
    WHILE @d<@days
    BEGIN
        SET @n=0;
        WHILE @n<18+@d%7
        BEGIN
            SET @hour=CASE WHEN @n<15 THEN 7+@n WHEN @n%3=0 THEN 8 WHEN @n%3=1 THEN 13 ELSE 19 END;
            INSERT #sales VALUES(CONCAT('RV1',@d,'X',@n),
                DATEADD(minute,@hour*60+(@n*13+@d*7)%58,DATEADD(day,-@d,CAST(@today AS datetime))),
                IIF((@n+@d)%2=0,@a,@b),
                CASE (@n+@d)%5 WHEN 1 THEN 'Transfer' WHEN 3 THEN 'Card' WHEN 4 THEN 'Transfer' ELSE 'Cash' END,
                IIF((@n+@d)%4=0,1,0),@n+@d*7);
            SET @n+=1;
        END;
        SET @d+=1;
    END;
    SELECT s.Code,m.MenuItemId,m.Price,1+(s.Seed+x.offsetNo)%3 AS Qty INTO #lines
    FROM #sales s CROSS JOIN (VALUES(0),(1)) x(offsetNo)
    JOIN MenuItem m ON m.Code=CHOOSE(1+(s.Seed+3*x.offsetNo)%7,'CF02','PM01','TE01','CF01','PM02','PM03','CF02')
    WHERE x.offsetNo=0 OR s.Seed%3<>0;
    IF (SELECT COUNT(DISTINCT MenuItemId) FROM #lines)<>6 THROW 50002,'Missing menu items',1;
    INSERT SaleOrder(Code,EmployeeId,VoucherId,Status,Subtotal,DiscountAmount,TotalAmount,Note,CreatedAt,PaidAt)
    SELECT s.Code,s.EmployeeId,IIF(s.Promo=1,@voucher,NULL),'Paid',t.gross,t.gross*s.Promo/10,
           t.gross-t.gross*s.Promo/10,@tag,DATEADD(minute,-4,s.PaidAt),s.PaidAt
    FROM #sales s JOIN (SELECT Code,SUM(Price*Qty) gross FROM #lines GROUP BY Code) t ON s.Code=t.Code;
    INSERT SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice)
    SELECT o.OrderId,l.MenuItemId,l.Qty,l.Price FROM #lines l JOIN SaleOrder o ON o.Code=l.Code;
    INSERT Payment(OrderId,Method,Amount,AmountReceived,PaidAt,EmployeeId)
    SELECT o.OrderId,s.Method,o.TotalAmount,o.TotalAmount,s.PaidAt,s.EmployeeId
    FROM #sales s JOIN SaleOrder o ON o.Code=s.Code;
    INSERT Invoice(Code,OrderId,IssuedAt)
    SELECT CONCAT('HD',o.Code),o.OrderId,o.PaidAt FROM SaleOrder o WHERE o.Note=@tag;
    UPDATE Voucher SET UsedCount=(SELECT COUNT(*) FROM SaleOrder WHERE VoucherId=@voucher) WHERE VoucherId=@voucher;

    DECLARE @yesterday date=DATEADD(day,-1,@today);
    IF NOT EXISTS(SELECT 1 FROM CashHandover WHERE BusinessDate=@yesterday AND ShiftId=1)
        INSERT CashHandover(BusinessDate,ShiftId,ConfirmedBy,Opening,Sales,Expenses,Counted,ConfirmedAt)
        SELECT @yesterday,1,@a,500000,SUM(p.Amount),50000,SUM(p.Amount)+450000,
               DATEADD(second,43217,CAST(@yesterday AS datetime2))
        FROM Payment p JOIN SaleOrder o ON p.OrderId=o.OrderId
        WHERE o.Status='Paid' AND p.Method='Cash' AND CAST(p.PaidAt AS date)=@yesterday
          AND DATEPART(hour,p.PaidAt) BETWEEN 7 AND 11;

    IF EXISTS (SELECT 1 FROM SaleOrder o LEFT JOIN Payment p ON p.OrderId=o.OrderId
               LEFT JOIN Invoice i ON i.OrderId=o.OrderId
               WHERE o.Note=@tag AND (i.InvoiceId IS NULL OR p.PaymentId IS NULL OR o.TotalAmount<>p.Amount
               OR o.Subtotal<>(SELECT SUM(Quantity*UnitPrice) FROM SaleOrderDetail WHERE OrderId=o.OrderId)))
        THROW 50003,'Invalid demo order',1;
    DROP TABLE #lines, #sales;
END;

COMMIT;
GO
