-- Bổ sung POS cho bộ 19 bảng. Chạy trong database đích với sqlcmd -b.
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
IF OBJECT_ID('dbo.Orders') IS NOT NULL AND @@TRANCOUNT=0
    THROW 50000, 'Use DB/Migrate29.sql for the mixed schema.', 1;
IF OBJECT_ID('dbo.SaleOrder') IS NULL OR COL_LENGTH('Area','MapArea') IS NOT NULL
    THROW 50001, 'Expected original 19-table schema.', 1;
BEGIN TRANSACTION;
ALTER TABLE Area ADD MapArea int NOT NULL DEFAULT 0 CHECK(MapArea BETWEEN 0 AND 2);
ALTER TABLE DiningTable ADD TableName nvarchar(150), TableType nvarchar(60) NOT NULL DEFAULT N'Bàn vuông',
    MaxSeats int, State int NOT NULL DEFAULT 0 CHECK(State BETWEEN 0 AND 3);
ALTER TABLE SaleOrder ADD Guests int NOT NULL DEFAULT 1, Revision int NOT NULL DEFAULT 1;
ALTER TABLE SaleOrder ALTER COLUMN EmployeeId int NULL;
ALTER TABLE SaleOrderDetail ALTER COLUMN Note nvarchar(500) NULL;
ALTER TABLE SaleOrderDetail ADD ProductName nvarchar(150);
ALTER TABLE Payment ALTER COLUMN EmployeeId int NULL;
ALTER TABLE Payment ADD Cashier nvarchar(150);
IF OBJECT_ID('dbo.SalesOrderNumber') IS NULL
    EXEC('CREATE SEQUENCE dbo.SalesOrderNumber AS int START WITH 1');
CREATE UNIQUE INDEX OneOpenSale ON SaleOrder(TableId) WHERE Status='Open';
GO
UPDATE Area SET MapArea=CASE Name WHEN N'Sân vườn' THEN 1 WHEN N'Tầng 2' THEN 2 ELSE 0 END;
UPDATE Area SET Name=N'Tầng 1 – Trong nhà' WHERE Name=N'Tầng 1';
UPDATE Area SET Name=N'Tầng 2 – Máy lạnh' WHERE Name=N'Tầng 2';
UPDATE DiningTable SET TableName=N'Bàn '+Code, MaxSeats=Capacity,
    State=CASE WHEN Status='Reserved' THEN 3
               WHEN EXISTS(SELECT 1 FROM SaleOrder o WHERE o.TableId=DiningTable.TableId AND o.Status='Open') THEN 1
               WHEN Status='Occupied' THEN 2 ELSE 0 END;
ALTER TABLE DiningTable ALTER COLUMN TableName nvarchar(150) NOT NULL;
ALTER TABLE DiningTable ALTER COLUMN MaxSeats int NOT NULL;
ALTER TABLE DiningTable ADD CHECK(MaxSeats>=Capacity);
-- SQL Server tự đặt tên ràng buộc cho cột Status cũ.
DECLARE @ddl nvarchar(max)='';
SELECT @ddl += 'ALTER TABLE DiningTable DROP CONSTRAINT '+QUOTENAME(name)+';'
FROM sys.objects WHERE parent_object_id=OBJECT_ID('DiningTable') AND type IN ('D','C')
AND OBJECT_DEFINITION(object_id) LIKE '%Available%';
EXEC(@ddl);
ALTER TABLE DiningTable DROP COLUMN Status;
UPDATE d SET ProductName=m.Name FROM SaleOrderDetail d JOIN MenuItem m ON m.MenuItemId=d.MenuItemId;
ALTER TABLE SaleOrderDetail ALTER COLUMN ProductName nvarchar(150) NOT NULL;
COMMIT;
GO
