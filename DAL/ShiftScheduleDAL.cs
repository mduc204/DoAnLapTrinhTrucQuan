using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;

namespace DoAnLapTrinhTrucQuan.DAL;

internal class ShiftScheduleDAL
{
    public List<ScheduleSlot> GetWeek(DateTime monday)
    {
        const string sql = """
            SELECT s.ShiftId,s.Name,s.StartTime,s.EndTime,a.WorkDate,e.FullName,r.Name AS RoleName
            FROM dbo.Shift s
            LEFT JOIN dbo.ShiftAssignment a ON a.ShiftId=s.ShiftId AND a.Status<>'Absent'
                AND a.WorkDate>=@start AND a.WorkDate<DATEADD(day,7,@start)
            LEFT JOIN dbo.Employee e ON e.EmployeeId=a.EmployeeId
            LEFT JOIN dbo.Role r ON r.RoleId=e.RoleId
            ORDER BY s.StartTime,e.Code
            """;
        return DbHelper.ExecuteQuery(sql, [new SqlParameter("@start", monday)]).AsEnumerable()
            .Select(r => new ScheduleSlot((int)r["ShiftId"], (string)r["Name"], (TimeSpan)r["StartTime"],
                (TimeSpan)r["EndTime"], r.Field<DateTime?>("WorkDate"), r.Field<string>("FullName"), r.Field<string>("RoleName"))).ToList();
    }

    public List<StaffChoice> GetDay(DateTime date)
    {
        const string sql = """
            SELECT e.EmployeeId,e.Code,e.FullName,r.Name AS RoleName,e.IsActive,s.ShiftId,a.AssignmentId,a.Status
            FROM dbo.Employee e JOIN dbo.Role r ON r.RoleId=e.RoleId
            CROSS JOIN dbo.Shift s
            LEFT JOIN dbo.ShiftAssignment a ON a.EmployeeId=e.EmployeeId AND a.ShiftId=s.ShiftId
                AND a.WorkDate=@date
            WHERE e.IsActive=1 OR EXISTS (SELECT 1 FROM dbo.ShiftAssignment d
                WHERE d.EmployeeId=e.EmployeeId AND d.WorkDate=@date)
            ORDER BY e.Code,s.StartTime
            """;
        return DbHelper.ExecuteQuery(sql, [new SqlParameter("@date", date)]).AsEnumerable()
            .Select(r => new StaffChoice((int)r["EmployeeId"], $"{r["Code"]} · {r["FullName"]}",
                (string)r["RoleName"], (int)r["ShiftId"], r.Field<int?>("AssignmentId"), r.Field<string>("Status"),
                (bool)r["IsActive"])).ToList();
    }

    public void Save(int managerId, DateTime date, IEnumerable<StaffChoice> changes)
    {
        using var connection = DbHelper.GetConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT COUNT(*) FROM dbo.Employee e WITH (HOLDLOCK)
            JOIN dbo.Role r ON r.RoleId=e.RoleId
            WHERE e.EmployeeId=@manager AND e.IsActive=1 AND r.Name=N'Quản lý'
            """;
        command.Parameters.Add("@manager", SqlDbType.Int).Value = managerId;
        if ((int)command.ExecuteScalar()! != 1)
            throw new UnauthorizedAccessException("Chỉ quản lý đang hoạt động được sửa lịch.");

        command.Parameters.Add("@date", SqlDbType.Date).Value = date;
        command.Parameters.Add("@employee", SqlDbType.Int);
        command.Parameters.Add("@shift", SqlDbType.Int);
        command.Parameters.Add("@id", SqlDbType.Int);
        foreach (var item in changes)
        {
            command.Parameters["@employee"].Value = item.EmployeeId;
            command.Parameters["@shift"].Value = item.ShiftId;
            command.Parameters["@id"].Value = (object?)item.AssignmentId ?? DBNull.Value;
            command.CommandText = item.AssignmentId.HasValue ? """
                DELETE FROM dbo.ShiftAssignment
                WHERE AssignmentId=@id AND EmployeeId=@employee AND ShiftId=@shift
                  AND WorkDate=@date AND Status='Scheduled'
                """ : """
                INSERT INTO dbo.ShiftAssignment(EmployeeId,ShiftId,WorkDate,Status)
                SELECT EmployeeId,@shift,@date,'Scheduled' FROM dbo.Employee WITH (HOLDLOCK)
                WHERE EmployeeId=@employee AND IsActive=1
                """;
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Dữ liệu nhân viên hoặc ca đã thay đổi. Hãy mở lại ngày để cập nhật.");
        }
        transaction.Commit();
    }
}
