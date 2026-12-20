USE MocCafeDB;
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

-- NULL denotes an open shift. Existing counts remain final.
IF COLUMNPROPERTY(OBJECT_ID('dbo.CashHandover'),'Counted','AllowsNull')=0
    ALTER TABLE dbo.CashHandover ALTER COLUMN Counted decimal(18,0) NULL;
GO
