using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DoAnLapTrinhTrucQuan.DAL;

internal class MyScheduleDAL
{
    public List<PersonalShift> Load(int employeeId, DateTime monday)
    {
        bool hasRequests = DbHelper.ExecuteScalar("SELECT OBJECT_ID('dbo.ShiftChangeRequest','U')", null) is int;
        string pending = hasRequests
            ? "CASE WHEN EXISTS (SELECT 1 FROM dbo.ShiftChangeRequest r WHERE r.AssignmentId=a.AssignmentId AND r.Status='Pending') THEN 1 ELSE 0 END"
            : "0";
        string sql = $"""
            SELECT a.AssignmentId, a.WorkDate, s.Name, s.StartTime, s.EndTime, a.Status,
                   {pending} AS Pending,
                   (SELECT COUNT(*) FROM Shift x WHERE x.StartTime<s.StartTime) Slot,
                   (SELECT STRING_AGG(CONCAT(e.FullName,N' – ',r.Name), CHAR(10)) WITHIN GROUP (ORDER BY e.Code) FROM dbo.ShiftAssignment t
                    JOIN dbo.Employee e ON e.EmployeeId=t.EmployeeId JOIN dbo.Role r ON r.RoleId=e.RoleId
                    WHERE t.WorkDate=a.WorkDate AND t.ShiftId=a.ShiftId AND t.Status <> 'Absent') AS Team
            FROM dbo.ShiftAssignment a JOIN dbo.Shift s ON a.ShiftId=s.ShiftId
            WHERE a.EmployeeId=@employee AND
                ((a.WorkDate>=@start AND a.WorkDate<DATEADD(day,7,@start)) OR a.WorkDate=@today)
            ORDER BY a.WorkDate, s.StartTime
            """;
        var rows = DbHelper.ExecuteQuery(sql, [
            new SqlParameter("@employee", employeeId), new SqlParameter("@start", monday),
            new SqlParameter("@today", DateTime.Today)]);
        return rows.AsEnumerable().Select(r => new PersonalShift((int)r["AssignmentId"],
            (DateTime)r["WorkDate"], (string)r["Name"], (TimeSpan)r["StartTime"],
            (TimeSpan)r["EndTime"], (string)r["Status"], (int)r["Pending"] == 1,
            r["Team"].ToString() ?? "", (int)r["Slot"])).ToList();
    }

    public DateTime? NearestDate(int employeeId) =>
        DbHelper.ExecuteScalar("""
            SELECT TOP 1 WorkDate FROM dbo.ShiftAssignment WHERE EmployeeId=@id AND Status<>'Absent'
            ORDER BY ABS(DATEDIFF(day,GETDATE(),WorkDate)), WorkDate DESC
            """, [new SqlParameter("@id", employeeId)]) as DateTime?;
}
