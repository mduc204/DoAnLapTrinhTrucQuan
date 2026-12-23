using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DoAnLapTrinhTrucQuan.DAL;

internal class ShiftRequestDAL
{
    public List<TargetShift> Shifts() => DbHelper.ExecuteQuery(
        "SELECT ShiftId, Name, StartTime, EndTime FROM dbo.Shift ORDER BY StartTime")
        .AsEnumerable().Select(r => new TargetShift((int)r[0], (string)r[1], (TimeSpan)r[2], (TimeSpan)r[3])).ToList();

    public bool Submit(int employee, PersonalShift source, DateTime date, int target, string reason)
    {
        const string sql = """
            INSERT INTO dbo.ShiftChangeRequest(AssignmentId,EmployeeId,OriginalDate,OriginalShiftId,
                                               TargetDate,TargetShiftId,Reason)
            SELECT a.AssignmentId,a.EmployeeId,a.WorkDate,a.ShiftId,@date,@target,@reason
            FROM dbo.ShiftAssignment a WITH (UPDLOCK,HOLDLOCK)
            JOIN dbo.Employee e ON e.EmployeeId=a.EmployeeId AND e.IsActive=1
            JOIN dbo.Shift s ON a.ShiftId=s.ShiftId
            JOIN dbo.Shift t ON t.ShiftId=@target
            WHERE a.AssignmentId=@id AND a.EmployeeId=@employee AND a.Status='Scheduled'
              AND a.WorkDate=@original AND s.StartTime=@start
              AND DATEADD(day,DATEDIFF(day,0,a.WorkDate),CAST(s.StartTime AS datetime2))>SYSDATETIME()
              AND DATEADD(day,DATEDIFF(day,0,@date),CAST(t.StartTime AS datetime2))>SYSDATETIME()
              AND NOT EXISTS (SELECT 1 FROM dbo.ShiftAssignment WHERE EmployeeId=@employee
                              AND WorkDate=@date AND ShiftId=@target)
              AND NOT EXISTS (SELECT 1 FROM dbo.ShiftChangeRequest WITH (UPDLOCK,HOLDLOCK)
                              WHERE AssignmentId=@id AND Status='Pending');
            """;
        return DbHelper.ExecuteNonQuery(sql, [new("@employee",employee), new("@id",source.Id),
            new("@original",source.Date), new("@start",source.Start), new("@date",date.Date),
            new("@target",target), new("@reason",reason)]) == 1;
    }

    public List<ShiftRequest> List(int user, bool manage)
    {
        const string sql = """
            SELECT r.RequestId,e.Code+' · '+e.FullName AS Employee,
                CONVERT(char(10),r.OriginalDate,103)+' · '+s.Name AS Original,
                CONVERT(char(10),r.TargetDate,103)+' · '+t.Name AS Target,
                r.Reason,r.CreatedAt,r.Status,m.FullName AS Reviewer
            FROM dbo.ShiftChangeRequest r
            JOIN dbo.Employee e ON e.EmployeeId=r.EmployeeId
            JOIN dbo.Shift s ON s.ShiftId=r.OriginalShiftId
            LEFT JOIN dbo.Shift t ON t.ShiftId=r.TargetShiftId
            LEFT JOIN dbo.Employee m ON m.EmployeeId=r.ReviewerId
            JOIN dbo.Employee u ON u.EmployeeId=@user AND u.IsActive=1
            JOIN dbo.Role role ON role.RoleId=u.RoleId
            WHERE (@manage=0 AND r.EmployeeId=@user) OR (@manage=1 AND role.Name=N'Quản lý')
            ORDER BY CASE WHEN r.Status='Pending' THEN 0 ELSE 1 END,r.CreatedAt DESC
            """;
        return DbHelper.ExecuteQuery(sql, [new("@user",user),new("@manage",manage)]).AsEnumerable()
            .Select(r => new ShiftRequest((int)r["RequestId"], (string)r["Employee"], (string)r["Original"],
                r.Field<string>("Target") ?? "Chưa chọn ca", (string)r["Reason"], (DateTime)r["CreatedAt"],
                (string)r["Status"], r.Field<string>("Reviewer") ?? "", !r.IsNull("Target"))).ToList();
    }

    public void Review(int manager, int request, bool approve)
    {
        const string sql = """
            SET XACT_ABORT ON;
            BEGIN TRAN;
            IF NOT EXISTS (SELECT 1 FROM dbo.Employee e WITH (HOLDLOCK)
                JOIN dbo.Role r ON r.RoleId=e.RoleId
                WHERE e.EmployeeId=@manager AND e.IsActive=1 AND r.Name=N'Quản lý')
                THROW 51001,N'Chỉ quản lý được xử lý yêu cầu.',1;

            DECLARE @assignment int;
            SELECT @assignment=AssignmentId FROM dbo.ShiftChangeRequest WITH (UPDLOCK,HOLDLOCK)
                WHERE RequestId=@request AND Status='Pending';
            IF @assignment IS NULL THROW 51002,N'Yêu cầu đã được xử lý.',1;
            IF @approve=1
            BEGIN
                UPDATE a SET WorkDate=r.TargetDate, ShiftId=r.TargetShiftId
                FROM dbo.ShiftAssignment a
                JOIN dbo.ShiftChangeRequest r ON r.AssignmentId=a.AssignmentId AND r.RequestId=@request
                JOIN dbo.Employee e ON e.EmployeeId=r.EmployeeId AND e.IsActive=1
                JOIN dbo.Shift s ON s.ShiftId=a.ShiftId
                JOIN dbo.Shift t ON t.ShiftId=r.TargetShiftId
                WHERE a.AssignmentId=@assignment AND a.EmployeeId=r.EmployeeId AND a.Status='Scheduled'
                  AND a.WorkDate=r.OriginalDate AND a.ShiftId=r.OriginalShiftId
                  AND DATEADD(day,DATEDIFF(day,0,a.WorkDate),CAST(s.StartTime AS datetime2))>SYSDATETIME()
                  AND DATEADD(day,DATEDIFF(day,0,r.TargetDate),CAST(t.StartTime AS datetime2))>SYSDATETIME()
                  AND NOT EXISTS (SELECT 1 FROM dbo.ShiftAssignment x WITH (UPDLOCK,HOLDLOCK)
                      WHERE x.EmployeeId=a.EmployeeId AND x.WorkDate=r.TargetDate AND x.ShiftId=r.TargetShiftId);
                IF @@ROWCOUNT<>1 THROW 51003,N'Không thể duyệt. Kiểm tra ca trùng, ca đã bắt đầu, lịch gốc hoặc tài khoản bị khóa.',1;
            END;
            UPDATE dbo.ShiftChangeRequest SET AssignmentId=NULL, ReviewerId=@manager, ReviewedAt=SYSDATETIME(),
                Status=CASE WHEN @approve=1 THEN 'Approved' ELSE 'Rejected' END WHERE RequestId=@request;
            COMMIT;
            """;
        DbHelper.ExecuteNonQuery(sql, [new("@manager",manager),new("@request",request),new("@approve",approve)]);
    }
}
