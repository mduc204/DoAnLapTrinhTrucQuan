using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class AccountDAL
    {
        private static EmployeeAccount MapEmployee(DataRow r)
        {
            return new EmployeeAccount
            {
                EmployeeId = Convert.ToInt32(r["EmployeeId"]),
                Code = r["Code"]?.ToString() ?? string.Empty,
                FullName = r["FullName"]?.ToString() ?? string.Empty,
                Username = r["Username"]?.ToString() ?? string.Empty,
                PasswordHash = r["PasswordHash"]?.ToString() ?? string.Empty,
                Phone = r["Phone"] == DBNull.Value ? string.Empty : r["Phone"]?.ToString() ?? string.Empty,
                Email = r["Email"] == DBNull.Value ? string.Empty : r["Email"]?.ToString() ?? string.Empty,
                BirthDate = r["BirthDate"] == DBNull.Value ? null : Convert.ToDateTime(r["BirthDate"]),
                Address = r["Address"] == DBNull.Value ? string.Empty : r["Address"]?.ToString() ?? string.Empty,
                HireDate = r["HireDate"] == DBNull.Value ? null : Convert.ToDateTime(r["HireDate"]),
                RoleId = Convert.ToInt32(r["RoleId"]),
                RoleName = r["RoleName"]?.ToString() ?? string.Empty,
                IsActive = Convert.ToBoolean(r["IsActive"])
            };
        }

        public EmployeeAccount? GetByUsername(string username)
        {
            const string sql = @"
                SELECT e.EmployeeId, e.Code, e.FullName, e.Username, e.PasswordHash,
                       e.Phone, e.Email, e.BirthDate, e.Address, e.HireDate,
                       e.RoleId, r.Name AS RoleName, e.IsActive
                FROM Employee e
                INNER JOIN Role r ON e.RoleId = r.RoleId
                WHERE e.Username = @Username";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Username", username.Trim())
            });

            return dt.Rows.Count > 0 ? MapEmployee(dt.Rows[0]) : null;
        }

        public List<EmployeeAccount> GetAllEmployee()
        {
            const string sql = @"
                SELECT e.EmployeeId, e.Code, e.FullName, e.Username, '' AS PasswordHash,
                       e.Phone, e.Email, e.BirthDate, e.Address, e.HireDate,
                       e.RoleId, r.Name AS RoleName, e.IsActive
                FROM Employee e
                INNER JOIN Role r ON e.RoleId = r.RoleId
                ORDER BY e.EmployeeId";

            return DbHelper.ExecuteQuery(sql).AsEnumerable().Select(MapEmployee).ToList();
        }

        public bool CreateEmployee(EmployeeAccount employee, string passwordHash)
        {
            const string sql = @"
                INSERT INTO Employee
                    (Code, FullName, Username, PasswordHash, Phone, Email, BirthDate, Address, HireDate, RoleId, IsActive)
                VALUES
                    (@Code, @FullName, @Username, @PasswordHash, @Phone, @Email, @BirthDate, @Address, @HireDate, @RoleId, 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DbHelper.ExecuteScalar(sql, new[]
            {
                new SqlParameter("@Code", employee.Code),
                new SqlParameter("@FullName", employee.FullName),
                new SqlParameter("@Username", employee.Username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Phone", string.IsNullOrWhiteSpace(employee.Phone) ? DBNull.Value : employee.Phone),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(employee.Email) ? DBNull.Value : employee.Email),
                new SqlParameter("@BirthDate", employee.BirthDate.HasValue ? employee.BirthDate.Value : DBNull.Value),
                new SqlParameter("@Address", string.IsNullOrWhiteSpace(employee.Address) ? DBNull.Value : employee.Address),
                new SqlParameter("@HireDate", employee.HireDate.HasValue ? employee.HireDate.Value : DBNull.Value),
                new SqlParameter("@RoleId", employee.RoleId)
            });

            if (id is null || id == DBNull.Value) return false;
            employee.EmployeeId = Convert.ToInt32(id);
            return true;
        }

        public bool UpdateEmployee(int employeeId, string fullName, string phone, string email, DateTime? hireDate, int roleId)
        {
            const string sql = @"
                UPDATE Employee
                SET FullName = @FullName,
                    Phone = @Phone,
                    Email = @Email,
                    HireDate = @HireDate,
                    RoleId = @RoleId
                WHERE EmployeeId = @EmployeeId";

            return DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Phone", string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : email),
                new SqlParameter("@HireDate", hireDate.HasValue ? hireDate.Value : DBNull.Value),
                new SqlParameter("@RoleId", roleId),
                new SqlParameter("@EmployeeId", employeeId)
            }) > 0;
        }

        public bool DeleteEmployee(int employeeId)
        {
            return DbHelper.ExecuteNonQuery("DELETE FROM Employee WHERE EmployeeId = @EmployeeId",
                new[] { new SqlParameter("@EmployeeId", employeeId) }) > 0;
        }

        public bool SetEmployeeActive(int employeeId, bool isActive)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Employee SET IsActive = @IsActive WHERE EmployeeId = @EmployeeId",
                new[]
                {
                    new SqlParameter("@IsActive", isActive),
                    new SqlParameter("@EmployeeId", employeeId)
                }) > 0;
        }

        public EmployeeAccount? GetById(int employeeId)
        {
            const string sql = @"
                SELECT e.EmployeeId, e.Code, e.FullName, e.Username, e.PasswordHash,
                       e.Phone, e.Email, e.BirthDate, e.Address, e.HireDate,
                       e.RoleId, r.Name AS RoleName, e.IsActive
                FROM Employee e
                INNER JOIN Role r ON e.RoleId = r.RoleId
                WHERE e.EmployeeId = @EmployeeId";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", employeeId)
            });

            return dt.Rows.Count > 0 ? MapEmployee(dt.Rows[0]) : null;
        }

        public EmployeeAccount? GetByUsernameAndContact(string username, string contact)
        {
            const string sql = @"
                SELECT e.EmployeeId, e.Code, e.FullName, e.Username, e.PasswordHash,
                       e.Phone, e.Email, e.BirthDate, e.Address, e.HireDate,
                       e.RoleId, r.Name AS RoleName, e.IsActive
                FROM Employee e
                INNER JOIN Role r ON e.RoleId = r.RoleId
                WHERE e.Username = @Username
                  AND (e.Email = @Contact OR e.Phone = @Contact)";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Username", username.Trim()),
                new SqlParameter("@Contact", contact.Trim())
            });

            return dt.Rows.Count > 0 ? MapEmployee(dt.Rows[0]) : null;
        }

        public bool ExistsPhoneOrEmailForOther(int employeeId, string phone, string email, out string conflictField)
        {
            conflictField = string.Empty;

            if (!string.IsNullOrWhiteSpace(phone))
            {
                object? cPhone = DbHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM Employee WHERE Phone = @Phone AND EmployeeId <> @Id",
                    new[]
                    {
                        new SqlParameter("@Phone", phone.Trim()),
                        new SqlParameter("@Id", employeeId)
                    });
                if (Convert.ToInt32(cPhone) > 0)
                {
                    conflictField = "Số điện thoại";
                    return true;
                }
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                object? cEmail = DbHelper.ExecuteScalar(
                    "SELECT COUNT(1) FROM Employee WHERE Email = @Email AND EmployeeId <> @Id",
                    new[]
                    {
                        new SqlParameter("@Email", email.Trim()),
                        new SqlParameter("@Id", employeeId)
                    });
                if (Convert.ToInt32(cEmail) > 0)
                {
                    conflictField = "Email";
                    return true;
                }
            }

            return false;
        }

        public bool UpdateProfile(int employeeId, string fullName, string phone, string email)
        {
            const string sql = @"
                UPDATE Employee
                SET FullName = @FullName,
                    Phone = @Phone,
                    Email = @Email
                WHERE EmployeeId = @EmployeeId";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@FullName", fullName.Trim()),
                new SqlParameter("@Phone", string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone.Trim()),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim()),
                new SqlParameter("@EmployeeId", employeeId)
            });

            return rows > 0;
        }

        public bool UpdatePasswordHash(int employeeId, string passwordHash)
        {
            const string sql = @"
                UPDATE Employee
                SET PasswordHash = @PasswordHash
                WHERE EmployeeId = @EmployeeId";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@EmployeeId", employeeId)
            });

            return rows > 0;
        }

        public string GetShiftSummary(int employeeId)
        {
            const string sql = @"
                SELECT TOP 1 s.Name, s.StartTime, s.EndTime, sa.WorkDate
                FROM dbo.ShiftAssignments sa
                INNER JOIN dbo.Shifts s ON sa.ShiftId = s.ShiftId
                WHERE sa.EmployeeId = @EmployeeId
                ORDER BY sa.WorkDate DESC, sa.AssignmentId DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", employeeId)
            });

            if (dt.Rows.Count == 0)
                return "Theo lịch phân ca của cửa hàng";

            DataRow r = dt.Rows[0];
            string shiftName = r["Name"]?.ToString() ?? "Ca làm việc";
            TimeSpan start = (TimeSpan)r["StartTime"];
            TimeSpan end = (TimeSpan)r["EndTime"];
            return $"Ca {shiftName.ToLower()} ({start:hh\\:mm} - {end:hh\\:mm})";
        }

        public void InvalidateUnusedOtps(int employeeId)
        {
            const string sql = @"
                UPDATE PasswordResetOtp
                SET IsUsed = 1
                WHERE EmployeeId = @EmployeeId AND IsUsed = 0";

            DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", employeeId)
            });
        }

        public void CreateOtp(int employeeId, string otpHash, DateTime expiresAt)
        {
            const string sql = @"
                INSERT INTO PasswordResetOtp (EmployeeId, OtpCode, ExpiresAt, AttemptCount, IsUsed)
                VALUES (@EmployeeId, @OtpCode, @ExpiresAt, 0, 0)";

            DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", employeeId),
                new SqlParameter("@OtpCode", otpHash),
                new SqlParameter("@ExpiresAt", expiresAt)
            });
        }

        public PasswordResetOtp? GetLatestActiveOtp(int employeeId)
        {
            const string sql = @"
                SELECT TOP 1 OtpId, EmployeeId, OtpCode, ExpiresAt, AttemptCount, IsUsed, CreatedAt
                FROM PasswordResetOtp
                WHERE EmployeeId = @EmployeeId AND IsUsed = 0
                ORDER BY CreatedAt DESC, OtpId DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@EmployeeId", employeeId)
            });

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new PasswordResetOtp
            {
                OtpId = Convert.ToInt32(r["OtpId"]),
                EmployeeId = Convert.ToInt32(r["EmployeeId"]),
                OtpCode = r["OtpCode"]?.ToString() ?? string.Empty,
                ExpiresAt = Convert.ToDateTime(r["ExpiresAt"]),
                AttemptCount = Convert.ToInt32(r["AttemptCount"]),
                IsUsed = Convert.ToBoolean(r["IsUsed"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }

        public void IncrementOtpAttempt(int otpId)
        {
            const string sql = @"
                UPDATE PasswordResetOtp
                SET AttemptCount = AttemptCount + 1
                WHERE OtpId = @OtpId";

            DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@OtpId", otpId)
            });
        }

        public void MarkOtpUsed(int otpId)
        {
            const string sql = @"
                UPDATE PasswordResetOtp
                SET IsUsed = 1
                WHERE OtpId = @OtpId";

            DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@OtpId", otpId)
            });
        }
    }
}
