-- Chạy trong cơ sở dữ liệu Mộc Cafe cũ nếu chưa có bảng đổi ca hoặc chưa có TargetDate.
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
IF COL_LENGTH('dbo.ShiftChangeRequest','TargetDate') IS NOT NULL RETURN;
BEGIN TRAN;
DECLARE @lock int;
EXEC @lock=sys.sp_getapplock @Resource='ShiftChangeRequestSchema', @LockMode='Exclusive',
    @LockOwner='Transaction', @LockTimeout=5000;
IF @lock < 0 THROW 51000,N'Không thể khởi tạo bảng yêu cầu. Vui lòng thử lại.',1;
IF OBJECT_ID('dbo.ShiftChangeRequest','U') IS NULL
BEGIN
    CREATE TABLE dbo.ShiftChangeRequest (
        RequestId INT IDENTITY PRIMARY KEY,
        AssignmentId INT NULL REFERENCES dbo.ShiftAssignment(AssignmentId),
        Reason NVARCHAR(500) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        Status VARCHAR(15) NOT NULL DEFAULT 'Pending'
            CHECK (Status IN ('Pending','Approved','Rejected'))
    );
END;
IF COL_LENGTH('dbo.ShiftChangeRequest','TargetDate') IS NULL
BEGIN
    DROP INDEX IF EXISTS UX_ShiftChangePending ON dbo.ShiftChangeRequest;
    ALTER TABLE dbo.ShiftChangeRequest ALTER COLUMN AssignmentId INT NULL;
    ALTER TABLE dbo.ShiftChangeRequest ADD
        EmployeeId INT NULL REFERENCES dbo.Employee(EmployeeId),
        OriginalDate DATE NULL, OriginalShiftId INT NULL REFERENCES dbo.Shift(ShiftId),
        TargetDate DATE NULL, TargetShiftId INT NULL REFERENCES dbo.Shift(ShiftId),
        ReviewerId INT NULL REFERENCES dbo.Employee(EmployeeId), ReviewedAt DATETIME2 NULL;
    EXEC(N'UPDATE r SET EmployeeId=a.EmployeeId, OriginalDate=a.WorkDate, OriginalShiftId=a.ShiftId
           FROM dbo.ShiftChangeRequest r JOIN dbo.ShiftAssignment a ON r.AssignmentId=a.AssignmentId');
    UPDATE dbo.ShiftChangeRequest SET AssignmentId=NULL WHERE Status<>'Pending';
    CREATE UNIQUE INDEX UX_ShiftChangePending ON dbo.ShiftChangeRequest(AssignmentId)
        WHERE Status='Pending';
END;
COMMIT;
GO
