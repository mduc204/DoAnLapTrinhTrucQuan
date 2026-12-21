using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class PasswordResetDAL
{
    // Serialize requests for the same account, without holding a lock during SMTP.
    internal static int Reserve(EmployeeAccount account, string hash, int seconds, int minutes)
    {
        const string sql = """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            DECLARE @id int = 0;
            IF EXISTS (SELECT 1 FROM Employee WITH (UPDLOCK,HOLDLOCK)
                       WHERE EmployeeId=@employee AND IsActive=1 AND Email=@email AND PasswordHash=@original)
            BEGIN
                IF EXISTS (SELECT 1 FROM PasswordResetOtp WHERE EmployeeId=@employee
                           AND CreatedAt > DATEADD(second,-@seconds,GETDATE()))
                    SET @id = -1;
                ELSE
                BEGIN
                    UPDATE PasswordResetOtp SET IsUsed=1 WHERE EmployeeId=@employee AND IsUsed=0;
                    INSERT INTO PasswordResetOtp(EmployeeId,OtpCode,ExpiresAt)
                    VALUES(@employee,@hash,DATEADD(minute,@minutes,GETDATE()));
                    SET @id = SCOPE_IDENTITY();
                END
            END
            COMMIT;
            SELECT @id;
            """;
        return Convert.ToInt32(DbHelper.ExecuteScalar(sql, [
            new("@employee", account.EmployeeId), new("@email", account.Email),
            new("@original", account.PasswordHash), new("@hash", hash),
            new("@seconds", seconds), new("@minutes", minutes)]));
    }

    internal static void Cancel(int id) => DbHelper.ExecuteNonQuery(
        "UPDATE PasswordResetOtp SET IsUsed=1 WHERE OtpId=@id", [new("@id", id)]);

    internal static string? ReadHash(int id, int limit) => DbHelper.ExecuteScalar("""
        SELECT OtpCode FROM PasswordResetOtp
        WHERE OtpId=@id AND IsUsed=0 AND ExpiresAt>GETDATE() AND AttemptCount<@limit
        """, [new("@id", id), new("@limit", limit)]) as string;

    // Recheck validity after hashing. Only one concurrent verification can succeed.
    internal static int? RecordAttempt(int id, bool valid, int limit) => DbHelper.ExecuteScalar("""
        UPDATE PasswordResetOtp
        SET AttemptCount=AttemptCount+IIF(@valid=1,0,1),
            OtpCode=IIF(@valid=1,'',OtpCode),
            IsUsed=IIF(@valid=1 OR AttemptCount+1>=@limit,1,0)
        OUTPUT inserted.AttemptCount
        WHERE OtpId=@id AND IsUsed=0 AND ExpiresAt>GETDATE() AND AttemptCount<@limit
        """, [new("@id", id), new("@valid", valid), new("@limit", limit)]) as int?;

    // Changing the original salted password hash also invalidates any concurrent reset.
    internal static bool Complete(EmployeeAccount account, int id, string newHash) =>
        DbHelper.ExecuteNonQuery("""
            UPDATE Employee SET PasswordHash=@newHash
            WHERE EmployeeId=@employee AND IsActive=1 AND Email=@email AND PasswordHash=@original
              AND @id=(SELECT MAX(OtpId) FROM PasswordResetOtp WHERE EmployeeId=@employee)
              AND EXISTS (SELECT 1 FROM PasswordResetOtp WHERE OtpId=@id AND EmployeeId=@employee
                          AND IsUsed=1 AND OtpCode='' AND ExpiresAt>GETDATE())
            """, [new("@employee", account.EmployeeId), new("@email", account.Email),
                  new("@original", account.PasswordHash), new("@id", id), new("@newHash", newHash)]) == 1;
}
