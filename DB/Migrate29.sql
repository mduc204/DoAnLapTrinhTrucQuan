:ON ERROR EXIT
-- sqlcmd -b -d MocCafeDB -i DB/Migrate29.sql (từ thư mục gốc, sau khi backup).
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRANSACTION;
-- Chỉ hỗ trợ bộ dữ liệu cũ chưa phát sinh giao dịch.
IF EXISTS(SELECT 1 FROM Orders WITH(TABLOCKX)) OR EXISTS(SELECT 1 FROM Inventories WITH(TABLOCKX))
    THROW 50002, 'Legacy transactions exist. Stop and migrate their history first.', 1;
IF (SELECT COUNT(*) FROM Products)<>6 OR (SELECT COUNT(*) FROM Ingredients)<>12
 OR (SELECT COUNT(*) FROM RecipeBOMs)<>4 OR (SELECT COUNT(*) FROM Categories)<>6
 OR (SELECT COUNT(*) FROM Vouchers)<>2 OR (SELECT COUNT(*) FROM DiningTables)<>3
 OR (SELECT COUNT(*) FROM Areas)<>3
    THROW 50003, 'Unexpected legacy data. Review mappings first.', 1;
GO
:r DB/Sales.sql
-- Giữ mã POS, đổi mã bàn trùng của bộ mẫu. Khóa số của đơn cũ giữ nguyên.
UPDATE DiningTable SET Code='L'+Code,TableName=N'Bàn L'+Code
WHERE Code IN (SELECT TableId FROM DiningTables);
INSERT Area(Name,MapArea)
SELECT AreaName,MapArea FROM Areas WHERE AreaName NOT IN (SELECT Name FROM Area);
INSERT DiningTable(Code,TableName,AreaId,TableType,Capacity,MaxSeats,State,IsActive)
SELECT t.TableId,t.TableName,a.AreaId,t.TableType,t.Seats,t.MaxSeats,t.State,1-t.Archived
FROM DiningTables t JOIN Area a ON a.Name=t.AreaName;
IF @@ROWCOUNT<>3 THROW 50004,'Missing table mapping',1;

-- Không cộng tồn kho khi mã giống nhau nhưng hàng hoặc đơn vị khác nhau.
DECLARE @map TABLE(oldCode varchar(20) PRIMARY KEY,newCode varchar(10) UNIQUE,grp nvarchar(50));
INSERT @map VALUES
('NL001','NL036',N'Cà phê'),('NL002','NL037',N'Cà phê'),('NL008','NL038',N'Đá'),
('NL014','NL039',N'Sữa'),('NL016','NL040',N'Topping'),('NL015','NL015',N'Sữa'),
('NL020','NL020',N'Bao bì'),('NL025','NL025',N'Topping'),('NL026','NL026',N'Trà'),
('NL027','NL027',N'Trái cây'),('NL028','NL028',N'Topping'),('NL035','NL035',N'Topping');
INSERT Ingredient(Code,Name,GroupName,Unit,ImportPrice,StockQuantity,MinStock,WarehouseLocation)
SELECT m.newCode,i.IngredientName,m.grp,CASE WHEN i.Unit=N'mi?ng' THEN N'miếng' ELSE i.Unit END,
 i.ImportPrice,i.StockQuantity,i.MinStock,i.WarehouseLocation
FROM Ingredients i JOIN @map m ON m.oldCode=i.IngredientId;
IF @@ROWCOUNT<>12 THROW 50005,'Missing ingredient mapping',1;
-- Ghép món trùng tên và giá. Giữ CF02 cũ riêng vì công thức khác.
INSERT Category(Name) SELECT CategoryName FROM Categories WHERE CategoryName NOT IN (SELECT Name FROM Category);
INSERT MenuItem(Code,Name,CategoryId,Price,Description,ImageUrl,IsActive)
SELECT CASE WHEN p.ProductId='CF02' THEN 'CF02B' ELSE p.ProductId END,
 p.ProductName+CASE WHEN p.ProductId='CF02' THEN N' (Blend)' ELSE '' END,
 c.CategoryId,p.Price,p.Description,p.ImagePath,CASE WHEN p.Status=N'Đang bán' THEN 1 ELSE 0 END
FROM Products p JOIN Categories k ON k.CategoryId=p.CategoryId JOIN Category c ON c.Name=k.CategoryName
WHERE p.ProductId='CF02' OR NOT EXISTS(SELECT 1 FROM MenuItem x WHERE x.Name=p.ProductName AND x.Price=p.Price);
INSERT Recipe(MenuItemId,IngredientId,Quantity)
SELECT p.MenuItemId,i.IngredientId,b.Quantity FROM RecipeBOMs b
JOIN @map m ON m.oldCode=b.IngredientId JOIN Ingredient i ON i.Code=m.newCode AND i.Unit=b.Unit
JOIN MenuItem p ON p.Code='CF02B' WHERE b.ProductId='CF02';
IF @@ROWCOUNT<>4 THROW 50006,'Missing recipe mapping',1;
INSERT Voucher(Code,Name,DiscountType,DiscountValue,MaxDiscount,MinOrderAmount,Scope,UsageLimit,UsedCount,LimitPerOrder,StartDate,EndDate,IsActive,Note)
SELECT VoucherCode,ProgramName,CASE DiscountType WHEN 'PhanTram' THEN 'Percent' ELSE 'Amount' END,
 DiscountValue,NULLIF(MaxDiscount,0),MinOrder,Scope,TotalUsage,UsedCount,LimitPerOrder,StartDate,EndDate,IsActive,Note FROM Vouchers;
DROP VIEW IF EXISTS DanhMuc,Mon,NguyenLieu,DinhLuongBOM,Voucher_KhuyenMai;
DROP TABLE OrderDetails,Orders,DiningTables,Areas,RecipeBOMs,Inventories,Products,Categories,Ingredients,Vouchers;
COMMIT;
GO
