-- Run in MocCafeDB only. Today's demo sales include simulated hours up to 21:59.
-- Change @remove to 1 to remove this batch. User-created handovers are preserved.
USE MocCafeDB;
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @remove bit=0, @today date=CONVERT(date,GETDATE()), @tag nvarchar(50)=N'MOC-REVIEW-REVENUE-V1';
DECLARE @voucher int=(SELECT VoucherId FROM Voucher WITH (UPDLOCK,HOLDLOCK)
                     WHERE Code='RVDEMO10' AND Note=@tag);
DECLARE @recipes TABLE(MenuItemId int, IngredientId int, Quantity decimal(18,3));
INSERT @recipes
SELECT m.MenuItemId,i.IngredientId,v.qty
FROM (VALUES ('PM01','NL001',9.000),('PM02','NL001',18.000),
             ('PM03','NL001',18.000),('PM03','NL005',0.150)) v(item,ingredient,qty)
JOIN MenuItem m ON m.Code=v.item JOIN Ingredient i ON i.Code=v.ingredient;

IF @remove=1
BEGIN
    IF @voucher IS NULL THROW 50000,'Demo batch not found',1;
    SELECT OrderId INTO #remove FROM SaleOrder WHERE Note=@tag AND Code LIKE 'RV1%';
    DELETE h FROM CashHandover h JOIN Voucher v ON v.VoucherId=@voucher
    WHERE h.BusinessDate=DATEADD(day,-1,CONVERT(date,v.EndDate)) AND h.ShiftId=1
      AND h.ConfirmedAt=DATEADD(second,43217,CAST(h.BusinessDate AS datetime2))
      AND h.Opening=500000 AND h.Expenses=50000 AND h.Counted=h.Sales+450000;
    DELETE FROM Invoice WHERE OrderId IN (SELECT OrderId FROM #remove);
    DELETE FROM Payment WHERE OrderId IN (SELECT OrderId FROM #remove);
    DELETE FROM SaleOrderDetail WHERE OrderId IN (SELECT OrderId FROM #remove);
    DELETE FROM SaleOrder WHERE OrderId IN (SELECT OrderId FROM #remove);
    DELETE r FROM Recipe r JOIN @recipes x ON x.MenuItemId=r.MenuItemId
        AND x.IngredientId=r.IngredientId AND x.Quantity=r.Quantity
    WHERE NOT EXISTS (SELECT 1 FROM SaleOrderDetail d WHERE d.MenuItemId=r.MenuItemId);
    DELETE r FROM Recipe r JOIN Ingredient i ON r.IngredientId=i.IngredientId
    WHERE i.GroupName=@tag AND i.Code=CONCAT('RV',r.MenuItemId) AND r.Quantity=1;
    DELETE FROM Ingredient WHERE GroupName=@tag AND Name LIKE 'Demo portion %' AND IsActive=0;
    DELETE FROM Voucher WHERE VoucherId=@voucher;
    COMMIT;
    RETURN;
END;
IF @voucher IS NULL
BEGIN
    IF (SELECT COUNT(*) FROM @recipes)<>4 OR EXISTS
       (SELECT 1 FROM Recipe WHERE MenuItemId IN (SELECT MenuItemId FROM @recipes))
        THROW 50001,'Unexpected recipe data. No changes made.',1;
    INSERT Recipe(MenuItemId,IngredientId,Quantity) SELECT * FROM @recipes;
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
END;
-- Demo portion cost for existing sales with no recipe. Never overwrite a recipe.
DECLARE @missing TABLE(MenuItemId int, Code varchar(10), Price decimal(18,0));
INSERT @missing
SELECT m.MenuItemId,m.Code,m.Price FROM MenuItem m
WHERE NOT EXISTS (SELECT 1 FROM Recipe r WHERE r.MenuItemId=m.MenuItemId)
AND EXISTS (SELECT 1 FROM SaleOrderDetail d JOIN SaleOrder o ON o.OrderId=d.OrderId
            WHERE d.MenuItemId=m.MenuItemId AND o.Status='Paid'
              AND o.PaidAt>=DATEADD(day,-62,@today) AND o.PaidAt<DATEADD(day,1,@today));
INSERT Ingredient(Code,Name,GroupName,Unit,ImportPrice,IsActive)
SELECT CONCAT('RV',MenuItemId),CONCAT('Demo portion ',Code),@tag,'portion',Price*0.30,0 FROM @missing;
INSERT Recipe(MenuItemId,IngredientId,Quantity)
SELECT m.MenuItemId,i.IngredientId,1 FROM @missing m JOIN Ingredient i ON i.Code=CONCAT('RV',m.MenuItemId) AND i.GroupName=@tag;
SELECT Code AS DemoPortionFor FROM @missing;
SELECT SUM(d.Quantity*r.Quantity*i.ImportPrice) AS TodayCost
FROM SaleOrder o JOIN SaleOrderDetail d ON d.OrderId=o.OrderId
JOIN Recipe r ON r.MenuItemId=d.MenuItemId JOIN Ingredient i ON i.IngredientId=r.IngredientId
WHERE o.Status='Paid' AND o.PaidAt>=@today;
IF EXISTS (SELECT 1 FROM SaleOrder o LEFT JOIN Payment p ON p.OrderId=o.OrderId
           LEFT JOIN Invoice i ON i.OrderId=o.OrderId
           WHERE o.Note=@tag AND (i.InvoiceId IS NULL OR p.PaymentId IS NULL OR o.TotalAmount<>p.Amount
           OR o.Subtotal<>(SELECT SUM(Quantity*UnitPrice) FROM SaleOrderDetail WHERE OrderId=o.OrderId)))
    THROW 50003,'Invalid demo order',1;
COMMIT;
SELECT COUNT(*) DemoOrders,MIN(PaidAt) FirstSale,MAX(PaidAt) LastSale FROM SaleOrder WHERE Note=@tag;
SELECT COUNT(*) Orders,SUM(TotalAmount) Net,SUM(DiscountAmount) Discounts,COUNT(DISTINCT EmployeeId) Cashiers
FROM SaleOrder WHERE PaidAt>=@today AND Status='Paid';
SELECT Method,COUNT(*) Orders,SUM(Amount) Revenue FROM Payment WHERE PaidAt>=@today GROUP BY Method;


