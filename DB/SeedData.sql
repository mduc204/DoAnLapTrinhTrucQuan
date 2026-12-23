-- 2. Chỉ chạy trên database thử nghiệm mới tạo bằng DataBase_DoAn.sql.
USE MocCafeDB;
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
SET ARITHABORT ON;
IF DB_NAME() <> 'MocCafeDB' OR OBJECT_ID('dbo.ShiftChangeRequest','U') IS NULL
    THROW 51000,N'Hãy chạy DataBase_DoAn.sql trước trên database thử nghiệm.',1;

-- Dữ liệu mẫu liên kết theo ID từ 1 nên không trộn với dữ liệu đã có.
IF EXISTS (SELECT 1 FROM sys.identity_columns
           WHERE OBJECT_SCHEMA_NAME(object_id) = 'dbo' AND last_value IS NOT NULL)
BEGIN
    PRINT N'Đã có dữ liệu hoặc ID đã được sử dụng. Bỏ qua dữ liệu mẫu.';
    RETURN;
END;

BEGIN TRANSACTION;
DECLARE @now datetime=GETDATE(), @today date, @mon date, @mgr int;
SET @today=CONVERT(date,@now);
SET @mon=DATEADD(day,-DATEDIFF(day,'19000101',@today)%7,@today);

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
('MOC10',      N'Ưu đãi giá vàng Mộc Cafe - Giảm 10%', 'Percent', 10,    30000, 100000, DATEADD(day,-30,@today), DATEADD(day,30,@today), 200, 0, 1),
('CHAOBANMOI', N'Tặng khách hàng mới',                   'Amount',  20000, NULL,   50000, DATEADD(day,-30,@today), DATEADD(day,30,@today), 500, 0, 1),
('HAPPYHOUR',  N'Giảm 15% khung 14h-17h',                'Percent', 15,    NULL,   80000, DATEADD(day,-30,@today), DATEADD(day,30,@today), NULL, 0, 1),
('TRIANKHACH', N'Tri ân khách hàng thân thiết VIP',      'Percent', 25,    50000, 150000, DATEADD(day,-30,@today), DATEADD(day,30,@today), 100,  0,   1),
('KHUVUC20K',  N'Khai trương khu vườn tầng 2',           'Amount',  20000, NULL,   90000, DATEADD(day,-30,@today), DATEADD(day,30,@today), 150, 0, 0),
('CUOITUAN20', N'Bùng nổ tiệc cà phê cuối tuần',         'Percent', 20,    50000, 120000, DATEADD(day,-30,@today), DATEADD(day,30,@today), 300, 0, 1);

-- Ca làm việc: 1 = Sáng, 2 = Chiều, 3 = Tối
INSERT INTO dbo.Shift (Name, StartTime, EndTime) VALUES
(N'Sáng',  '07:00', '12:00'),
(N'Chiều', '12:00', '17:00'),
(N'Tối',   '17:00', '22:00');

-- Đơn hàng mẫu (TableId 3 = A03, EmployeeId 2 = NV002 Lê Mỹ Hạnh, VoucherId 1 = MOC10)
INSERT INTO dbo.SaleOrder (Code, TableId, EmployeeId, VoucherId, Status, Subtotal, DiscountAmount, TotalAmount, CreatedAt, PaidAt) VALUES
('DH0001', 3, 2, 1, 'Paid', 112000, 11200, 100800, DATEADD(minute,-5,@now), @now);

-- Chi tiết đơn: 2x CF02 (MenuItemId=2) + 1x TE01 (MenuItemId=8)
INSERT INTO dbo.SaleOrderDetail (OrderId, MenuItemId, Quantity, UnitPrice, Note) VALUES
(1, 2, 2, 35000, N'Ít đá'),
(1, 8, 1, 42000, N'Ít đường');

UPDATE dbo.SaleOrderDetail SET KitchenStage=3 WHERE OrderId=1;

INSERT INTO dbo.Payment (OrderId, Method, Amount, AmountReceived, EmployeeId, PaidAt) VALUES
(1, 'Cash', 100800, 110000, 2, @now);

INSERT INTO dbo.Invoice (Code, OrderId, IssuedAt) VALUES
('HD0001', 1, @now);

INSERT DiningTable(Code,AreaId,Capacity,Status) VALUES('A04',1,6,'Available'),('B04',2,2,'Available'),('S03',3,4,'Available'),('S04',3,8,'Reserved');
INSERT Ingredient(Code,Name,GroupName,Unit,ImportPrice,StockQuantity,MinStock) VALUES
('NL003',N'Nước cốt dừa',N'Sữa',N'ml',60,1500,400),
('NL004',N'Kem béo',N'Sữa',N'ml',95,850,250),
('NL006',N'Muối biển',N'Gia vị',N'gram (g)',18,450,100),
('NL007',N'Trà ô long',N'Trà',N'gram (g)',385,920,300),
('NL009',N'Chanh dây',N'Trái cây',N'kg',46000,3,1),
('NL010',N'Xoài cát',N'Trái cây',N'kg',58000,2,3),
('NL011',N'Sữa chua',N'Sữa',N'hộp',6500,18,6),
('NL012',N'Trân châu đen',N'Topping',N'kg',47000,3,1),
('NL013',N'Croissant bơ tỏi',N'Bánh',N'cái',15000,9,4),
('NL015',N'Cheesecake việt quất',N'Bánh',N'miếng',21500,0,3),
('NL017',N'Bột matcha',N'Trà',N'gram (g)',1200,150,200);
INSERT MenuItem(Code,Name,CategoryId,Price,Description) VALUES
('TS01',N'Trà sữa ô long trân châu',4,45000,N'Ô long rang, sữa đặc và trân châu đen.'),
('TS02',N'Matcha sữa tươi',4,49000,N'Matcha đánh mịn với sữa tươi.'),
('DX01',N'Sinh tố xoài sữa chua',5,48000,N'Xoài cát xay với sữa chua và đá.'),
('DX02',N'Chanh dây đá xay',5,43000,N'Chanh dây tươi, đường mía và đá xay.'),
('TE03',N'Ô long đào',3,41000,N'Trà ô long ủ lạnh và đào ngâm.');
INSERT Recipe(MenuItemId,IngredientId,Quantity)
SELECT m.MenuItemId,i.IngredientId,x.q FROM (VALUES
('PM01','NL001',9),('PM02','NL001',18),('PM03','NL001',18),('PM03','NL005',0.15),
('CF03','NL002',10),('CF03','NL014',0.08),('CF03','NL003',30),('CF03','NL005',0.08),
('CF04','NL002',20),('CF04','NL004',35),('CF04','NL006',1),('CF04','NL014',0.06),
('TE02','NL007',6),('TE02','NL009',0.065),('TE02','NL008',0.02),
('BK01','NL013',1),('BK02','NL015',1),
('TS01','NL007',7),('TS01','NL014',0.09),('TS01','NL012',0.04),
('TS02','NL017',4),('TS02','NL005',0.18),
('DX01','NL010',0.15),('DX01','NL011',1),('DX01','NL016',0.1),
('DX02','NL009',0.09),('DX02','NL008',0.025),('DX02','NL016',0.18),
('TE03','NL007',6),('TE03','NL018',0.12),('TE03','NL016',0.15)
)x(m,i,q) JOIN MenuItem m ON m.Code=x.m JOIN Ingredient i ON i.Code=x.i;
INSERT Voucher(Code,Name,DiscountType,DiscountValue,MinOrderAmount,StartDate,EndDate,UsageLimit)
VALUES('MOCQUAY10',N'Ưu đãi tại quầy','Percent',10,50000,DATEADD(day,-16,@today),DATEADD(day,10,@today),100),
('VUIVE15K',N'Chào tuần mới','Amount',15000,75000,DATEADD(day,2,@today),DATEADD(day,9,@today),60),
('HETHU',N'Tri ân mùa thu','Percent',12,60000,DATEADD(day,-50,@today),DATEADD(day,-20,@today),80);
DECLARE @vid int=(SELECT VoucherId FROM Voucher WHERE Code='MOCQUAY10');
-- Lịch tuần hiện tại và tuần kế tiếp, không phụ thuộc SET DATEFIRST.
SET @mgr=(SELECT EmployeeId FROM Employee WHERE Code='NV000');
DECLARE @days TABLE(n int);
INSERT @days VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13);
INSERT ShiftAssignment(EmployeeId,ShiftId,WorkDate,Status)
SELECT e.EmployeeId,s.ShiftId,dt.d,IIF(dt.d<@today,'Completed','Scheduled')
FROM @days n CROSS JOIN Employee e CROSS APPLY(SELECT DATEADD(day,n.n,@mon) d)dt
JOIN Shift s ON s.ShiftId=CASE e.Code WHEN 'NV002' THEN 1 WHEN 'NV007' THEN 2 WHEN 'NV000' THEN 3 WHEN 'NV001' THEN 1 WHEN 'NV003' THEN 2 WHEN 'NV006' THEN 3 ELSE 1 END
WHERE e.IsActive=1 AND NOT (e.Code='NV004' AND n.n%7 IN(5,6))
AND NOT EXISTS(SELECT 1 FROM ShiftAssignment a WHERE a.EmployeeId=e.EmployeeId AND a.WorkDate=dt.d);
INSERT ShiftChangeRequest(AssignmentId,EmployeeId,OriginalDate,OriginalShiftId,TargetDate,TargetShiftId,Reason,Status,ReviewerId,ReviewedAt)
SELECT a.AssignmentId,e.EmployeeId,a.WorkDate,a.ShiftId,a.WorkDate,x.s,x.r,x.st,IIF(x.st='Pending',NULL,@mgr),IIF(x.st='Pending',NULL,@now)
FROM (VALUES('NV003',1,1,N'Có lịch học vào buổi chiều','Pending'),('NV006',2,2,N'Bận việc gia đình buổi tối','Pending'),('NV002',3,3,N'Xin chuyển sang ca tối','Rejected')) x(c,n,s,r,st)
JOIN Employee e ON e.Code=x.c JOIN ShiftAssignment a ON a.EmployeeId=e.EmployeeId AND a.WorkDate=DATEADD(day,x.n,@today);
-- Mỗi ngày trong 14 ngày trước có 8–12 đơn, đủ ba hình thức thanh toán.
CREATE TABLE #orders(n int PRIMARY KEY,code varchar(15),ts datetime,staff int,tab int,st varchar(15),method varchar(15));
INSERT #orders
SELECT v.n,CONCAT('DH',FORMAT(v.n,'0000')),DATEADD(minute,tm.m,CAST(DATEADD(day,-1-d.n,@today) AS datetime)),e.EmployeeId,t.TableId,'Paid',
CHOOSE(1+(d.n+j.n)%5,'Cash','Transfer','Cash','Card','Transfer')
FROM @days d CROSS JOIN @days j CROSS APPLY(SELECT 101+d.n*14+j.n n)v
CROSS APPLY(SELECT 430+70*j.n+(d.n*7+j.n*5)%38 m)tm
JOIN Employee e ON e.Code=CASE WHEN tm.m<720 THEN 'NV002' WHEN tm.m<1020 THEN 'NV007' ELSE 'NV000' END
LEFT JOIN DiningTable t ON t.Code=CHOOSE(1+(d.n+j.n)%6,'A01','A02',NULL,'B03','S01',NULL)
WHERE j.n<8+(d.n*3)%5;
-- Giao dịch trong ngày tính lùi từ thời điểm chạy, không tạo giờ thanh toán tương lai.
INSERT #orders
SELECT 301+n,CONCAT('DH',301+n),DATEADD(minute,-15-20*n,@now),@mgr,
       CASE WHEN n%2=0 THEN (SELECT TableId FROM DiningTable WHERE Code='A02') END,
       'Paid',CHOOSE(1+n%3,'Transfer','Card','Cash')
FROM @days WHERE n<9 AND DATEDIFF(minute,@today,@now)>20+20*n;

-- Ba bàn đang phục vụ, một đơn mang đi và một đơn đã hủy.
INSERT #orders
SELECT x.n,CONCAT('DH',x.n),DATEADD(minute,-x.ago,@now),@mgr,t.TableId,x.st,NULL
FROM (VALUES(401,'A03',18,'Open'),(402,'B01',12,'Open'),(403,'S02',8,'Open'),(404,NULL,4,'Open'),(405,NULL,25,'Cancelled')) x(n,c,ago,st)
LEFT JOIN DiningTable t ON t.Code=x.c;
SELECT o.n,m.MenuItemId,m.Price,1+IIF((o.n+u.k)%4=0,1,0) qty,
CASE WHEN m.Code='BK01' THEN N'Làm nóng' WHEN m.Code LIKE 'PM%' THEN NULL WHEN o.n%3=0 THEN N'Ít đá' WHEN o.n%5=0 THEN N'Không đường' END note
INTO #detail FROM #orders o CROSS JOIN (VALUES(0),(1),(2)) u(k)
JOIN MenuItem m ON m.Code=CHOOSE(1+(o.n+u.k*3)%10,'CF01','CF02','TE01','PM01','PM02','TS01','TE03','TE02','DX02','CF04')
WHERE u.k=0 OR (u.k=1 AND o.n%3<>0) OR (u.k=2 AND o.n%7=0);
INSERT SaleOrder(Code,TableId,EmployeeId,VoucherId,Status,Subtotal,DiscountAmount,TotalAmount,Note,CreatedAt,PaidAt)
SELECT o.code,o.tab,o.staff,IIF(x.discount>0,@vid,NULL),o.st,g.amount,x.discount,g.amount-x.discount,
CASE WHEN o.st='Cancelled' THEN N'Khách đổi kế hoạch' WHEN o.tab IS NULL THEN N'Mang đi' END,
IIF(o.st='Paid',DATEADD(minute,-7,o.ts),o.ts),IIF(o.st='Paid',o.ts,NULL)
FROM #orders o JOIN (SELECT n,SUM(Price*qty) amount FROM #detail GROUP BY n)g ON o.n=g.n
CROSS APPLY(SELECT IIF(o.st='Paid' AND o.n%4=0 AND g.amount>=50000,g.amount/10,0) discount)x;
INSERT SaleOrderDetail(OrderId,MenuItemId,Quantity,UnitPrice,Note,KitchenStage)
SELECT a.OrderId,l.MenuItemId,l.qty,l.Price,l.note,
       CASE WHEN o.st='Paid' OR o.n=401 THEN 3 WHEN o.n=402 THEN 2 WHEN o.n=403 THEN 1 ELSE 0 END
FROM #detail l JOIN #orders o ON o.n=l.n JOIN SaleOrder a ON a.Code=o.code;
INSERT Payment(OrderId,Method,Amount,AmountReceived,PaidAt,EmployeeId)
SELECT a.OrderId,o.method,a.TotalAmount,IIF(o.method='Cash',CEILING(a.TotalAmount/10000.0)*10000,a.TotalAmount),a.PaidAt,a.EmployeeId
FROM #orders o JOIN SaleOrder a ON a.Code=o.code WHERE a.Status='Paid';
INSERT Invoice(Code,OrderId,IssuedAt)
SELECT REPLACE(a.Code,'DH','HD'),a.OrderId,a.PaidAt FROM #orders o JOIN SaleOrder a ON a.Code=o.code WHERE a.Status='Paid';
UPDATE v SET UsedCount=(SELECT COUNT(*) FROM SaleOrder o WHERE o.VoucherId=v.VoucherId AND o.Status='Paid')
FROM Voucher v;
UPDATE t SET Status='Occupied' FROM DiningTable t JOIN SaleOrder o ON o.TableId=t.TableId WHERE o.Status='Open';
INSERT CashHandover(BusinessDate,ShiftId,ConfirmedBy,Opening,Sales,Expenses,Counted,ConfirmedAt)
SELECT d.dt,s.ShiftId,@mgr,500000,SUM(IIF(p.Method='Cash',p.Amount,0)),30000,470000+SUM(IIF(p.Method='Cash',p.Amount,0)),
DATEADD(minute,DATEPART(hour,s.EndTime)*60+3,CAST(d.dt AS datetime))
FROM Payment p CROSS APPLY(SELECT CAST(p.PaidAt AS date) dt)d JOIN Shift s ON CAST(p.PaidAt AS time)>=s.StartTime AND CAST(p.PaidAt AS time)<s.EndTime
WHERE d.dt<@today GROUP BY d.dt,s.ShiftId,s.EndTime;
-- Nhập bổ sung lượng đã bán trong kỳ mô phỏng rồi trừ theo công thức, bảo toàn tồn hiện tại.
SELECT r.IngredientId,SUM(r.Quantity*l.Quantity) q INTO #usage FROM SaleOrderDetail l JOIN SaleOrder o ON l.OrderId=o.OrderId JOIN Recipe r ON r.MenuItemId=l.MenuItemId WHERE o.Status='Paid' GROUP BY r.IngredientId;
INSERT StockTransaction(Code,Type,EmployeeId,Note,CreatedAt) VALUES
('PN0101','Import',@mgr,N'Nhập bổ sung nguyên liệu đầu kỳ',DATEADD(day,-15,@today)),
('PX0101','Export',@mgr,N'Xuất nguyên liệu theo định lượng bán hàng',@now);
INSERT StockTransactionDetail(StockTransactionId,IngredientId,Quantity,UnitCost)
SELECT t.StockTransactionId,i.IngredientId,u.q,IIF(t.Type='Import',i.ImportPrice,NULL)
FROM #usage u JOIN Ingredient i ON i.IngredientId=u.IngredientId CROSS JOIN StockTransaction t WHERE t.Code IN ('PN0101','PX0101');
-- Chỉ ghi nhận dữ liệu sau khi kiểm tra toàn bộ các liên kết.
IF EXISTS(SELECT 1 FROM SaleOrder o LEFT JOIN Payment p ON p.OrderId=o.OrderId LEFT JOIN Invoice i ON i.OrderId=o.OrderId
WHERE o.Subtotal<>(SELECT SUM(Quantity*UnitPrice) FROM SaleOrderDetail WHERE OrderId=o.OrderId)
OR o.TotalAmount<>o.Subtotal-o.DiscountAmount OR (o.Status='Paid' AND (p.Amount IS NULL OR p.Amount<>o.TotalAmount OR i.InvoiceId IS NULL OR p.PaidAt>@now)) OR (o.Status<>'Paid' AND (p.PaymentId IS NOT NULL OR i.InvoiceId IS NOT NULL)))
THROW 51001,N'Sai số liệu đơn hàng',1;
IF EXISTS(SELECT 1 FROM DiningTable t WHERE IIF(t.Status='Occupied',1,0)<>(SELECT COUNT(*) FROM SaleOrder o WHERE o.TableId=t.TableId AND o.Status='Open'))
OR EXISTS(SELECT 1 FROM MenuItem m WHERE NOT EXISTS(SELECT 1 FROM Recipe r WHERE r.MenuItemId=m.MenuItemId))
OR EXISTS(SELECT 1 FROM CashHandover WHERE Counted<>Opening+Sales-Expenses)
THROW 51002,N'Lỗi bàn, công thức hoặc quỹ',1;
DROP TABLE #orders,#detail,#usage;
COMMIT;
PRINT N'Đã nạp và kiểm tra dữ liệu.';

GO
