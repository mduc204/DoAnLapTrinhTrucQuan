-- Chỉ dùng cho MocCafeDB thử nghiệm cũ. Sao lưu trước khi chạy.
-- Bổ sung định lượng từ SeedData cho các món đã có, không sửa dòng cũ.
USE MocCafeDB;
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRY
    BEGIN TRAN;
    DECLARE @recipe TABLE (Item varchar(20), Code varchar(20), Qty decimal(18,3));
    INSERT @recipe VALUES
('PM01','NL001',9),('PM02','NL001',18),('PM03','NL001',18),('PM03','NL005',0.15),
('CF03','NL002',10),('CF03','NL014',0.08),('CF03','NL003',30),('CF03','NL005',0.08),
('CF04','NL002',20),('CF04','NL004',35),('CF04','NL006',1),('CF04','NL014',0.06),
('TE02','NL007',6),('TE02','NL009',0.065),('TE02','NL008',0.02),
('BK01','NL013',1),('BK02','NL015',1);

    -- Một số bản cũ dùng NL015 cho sữa. Giữ mã đó và dùng NL041 cho bánh.
    IF EXISTS (SELECT 1 FROM dbo.Ingredient WHERE Code='NL015' AND Name<>N'Cheesecake việt quất')
        UPDATE @recipe SET Code='NL041' WHERE Code='NL015';

    DECLARE @stock TABLE (Code varchar(20), Name nvarchar(100), GroupName nvarchar(50),
        Unit nvarchar(30), Price decimal(18,2), Qty decimal(18,3), Minimum decimal(18,3));
    INSERT @stock VALUES
('NL003',N'Nước cốt dừa',N'Sữa',N'ml',60,1500,400),
('NL004',N'Kem béo',N'Sữa',N'ml',95,850,250),
('NL006',N'Muối biển',N'Gia vị',N'gram (g)',18,450,100),
('NL007',N'Trà ô long',N'Trà',N'gram (g)',385,920,300),
('NL009',N'Chanh dây',N'Trái cây',N'kg',46000,3,1),
('NL013',N'Croissant bơ tỏi',N'Bánh',N'cái',15000,9,4),
('NL015',N'Cheesecake việt quất',N'Bánh',N'miếng',21500,0,3);
    IF EXISTS (SELECT 1 FROM @recipe WHERE Code='NL041')
        UPDATE @stock SET Code='NL041' WHERE Code='NL015';

    INSERT @stock VALUES
    ('NL001',N'Cà phê hạt Cầu Đất Arabica',N'Cà phê',N'gram (g)',320,1200,2000),
    ('NL002',N'Hạt Cà Phê Robusta Buôn Ma Thuột',N'Cà phê',N'gram (g)',240,8500,2000),
    ('NL005',N'Sữa tươi thanh trùng Barista',N'Sữa',N'hộp',35000,0,6),
    ('NL008',N'Đường mía Biên Hòa',N'Đường',N'kg',26000,15,5),
    ('NL014',N'Sữa đặc Ngôi Sao Phương Nam',N'Sữa',N'lon',24000,4,10);

    DELETE r FROM @recipe r WHERE NOT EXISTS (SELECT 1 FROM dbo.MenuItem WHERE Code=r.Item);
    DELETE s FROM @stock s WHERE NOT EXISTS (SELECT 1 FROM @recipe WHERE Code=s.Code);
    IF EXISTS (SELECT 1 FROM @stock s JOIN dbo.Ingredient i ON i.Code=s.Code
               WHERE i.Name<>s.Name OR i.Unit<>s.Unit)
        THROW 51000,N'Mã nguyên liệu trùng nhưng khác tên hoặc đơn vị. Kiểm tra trước khi nhập.',1;

    INSERT dbo.Ingredient(Code,Name,GroupName,Unit,ImportPrice,StockQuantity,MinStock)
    SELECT Code,Name,GroupName,Unit,Price,Qty,Minimum FROM @stock s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Ingredient WITH (UPDLOCK,HOLDLOCK) WHERE Code=s.Code);

    INSERT dbo.Recipe(MenuItemId,IngredientId,Quantity)
    SELECT m.MenuItemId,i.IngredientId,r.Qty FROM @recipe r
    JOIN dbo.MenuItem m ON m.Code=r.Item
    JOIN dbo.Ingredient i ON i.Code=r.Code
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Recipe WITH (UPDLOCK,HOLDLOCK)
                      WHERE MenuItemId=m.MenuItemId AND IngredientId=i.IngredientId);
    SELECT @@ROWCOUNT AS AddedRecipes;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
