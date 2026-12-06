-- Chạy một lần trên MocCafeDB sau khi tạo database.
USE MocCafeDB;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;
CREATE TABLE Areas (AreaName nvarchar(100) PRIMARY KEY, MapArea int NOT NULL CHECK(MapArea BETWEEN 0 AND 2));
INSERT Areas VALUES (N'Tầng 1 – Trong nhà',0),(N'Sân vườn',1),(N'Tầng 2 – Máy lạnh',2);
CREATE TABLE DiningTables (
 TableId nvarchar(30) PRIMARY KEY, TableName nvarchar(150) NOT NULL,
 AreaName nvarchar(100) NOT NULL REFERENCES Areas, TableType nvarchar(60) NOT NULL,
 Seats int NOT NULL CHECK(Seats>0), MaxSeats int NOT NULL,
 State int NOT NULL DEFAULT 0 CHECK(State BETWEEN 0 AND 3), Archived bit NOT NULL DEFAULT 0, CHECK(MaxSeats>=Seats)
);
INSERT DiningTables(TableId,TableName,AreaName,TableType,Seats,MaxSeats) VALUES
 ('B01',N'Bàn B01',N'Tầng 1 – Trong nhà',N'Bàn vuông',4,4),
 ('B02',N'Bàn B02',N'Sân vườn',N'Bàn tròn',4,6),
 ('B03',N'Bàn B03',N'Tầng 2 – Máy lạnh',N'Bàn vuông',4,8);
CREATE SEQUENCE SalesOrderNumber AS int START WITH 1;
CREATE TABLE Orders (
 OrderId varchar(30) PRIMARY KEY, TableId nvarchar(30) NULL REFERENCES DiningTables,
 OpenedAt datetime2 NOT NULL DEFAULT SYSDATETIME(), Guests int NOT NULL,
 Voucher nvarchar(50) NOT NULL, Status int NOT NULL CHECK(Status BETWEEN 0 AND 2),
 Revision int NOT NULL, PaidAt datetime2 NULL, Method nvarchar(80), Received decimal(18,0), Cashier nvarchar(150)
);
CREATE UNIQUE INDEX OneOpenOrder ON Orders(TableId) WHERE Status=0;
CREATE TABLE OrderDetails (
 OrderId varchar(30) REFERENCES Orders, LineNumber int, ProductId nvarchar(50) NOT NULL,
 ProductName nvarchar(150) NOT NULL, Quantity int NOT NULL CHECK(Quantity>0),
 UnitPrice decimal(18,0) NOT NULL CHECK(UnitPrice>=0), Note nvarchar(500) NOT NULL,
 PRIMARY KEY(OrderId,LineNumber)
);
COMMIT;
