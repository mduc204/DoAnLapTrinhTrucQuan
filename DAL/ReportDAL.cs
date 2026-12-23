using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.DAL;

internal static class ReportDAL
{
    internal record Filter(DateTime Start, DateTime End, int Shift, int Employee, string Caption);

    internal static DataSet Load(Filter f)
    {
        using var connection = DbHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SET NOCOUNT ON;
            SELECT p.OrderId,p.PaidAt,p.Method,p.Amount,o.DiscountAmount,o.VoucherId
            INTO #payments
            FROM Payment p JOIN SaleOrder o ON o.OrderId=p.OrderId
            LEFT JOIN Shift s ON s.ShiftId=@shift
            WHERE o.Status='Paid' AND p.PaidAt>=@previous AND p.PaidAt<@end
              AND (@employee=0 OR p.EmployeeId=@employee)
              AND (@shift=0 OR (CAST(p.PaidAt AS time)>=s.StartTime AND CAST(p.PaidAt AS time)<s.EndTime));

            SELECT COALESCE(SUM(Amount),0) FROM #payments WHERE PaidAt<@start;
            DELETE FROM #payments WHERE PaidAt<@start;
            SELECT DATEPART(hour,PaidAt) AS HourOfDay,Method,SUM(Amount) AS Revenue,COUNT(*) AS Transactions
            FROM #payments GROUP BY DATEPART(hour,PaidAt),Method;
            SELECT DISTINCT OrderId,DiscountAmount,VoucherId INTO #orders FROM #payments;
            SELECT COUNT(*),COALESCE(SUM(DiscountAmount),0),COUNT(VoucherId) FROM #orders;

            WITH Costs AS (
                SELECT r.MenuItemId,SUM(r.Quantity*i.ImportPrice) AS Cost
                FROM Recipe r JOIN Ingredient i ON i.IngredientId=r.IngredientId GROUP BY r.MenuItemId
            )
            SELECT m.Name AS [Món],SUM(d.Quantity) AS [SL],
                   SUM(d.UnitPrice*d.Quantity)/SUM(d.Quantity) AS [Đơn giá TB],
                   SUM(d.UnitPrice*d.Quantity) AS [Trước giảm],
                   SUM(c.Cost*d.Quantity) AS [Giá vốn ước tính]
            FROM #orders o JOIN SaleOrderDetail d ON d.OrderId=o.OrderId
            JOIN MenuItem m ON m.MenuItemId=d.MenuItemId
            LEFT JOIN Costs c ON c.MenuItemId=d.MenuItemId
            GROUP BY m.MenuItemId,m.Name ORDER BY 2 DESC,4 DESC,m.MenuItemId;

            IF OBJECT_ID('dbo.CashHandover', 'U') IS NULL
            BEGIN
                SELECT TOP (0) ShiftId FROM Shift;
                RETURN;
            END;

            ;WITH Days AS (
                SELECT CAST(@start AS date) AS BusinessDate
                UNION ALL
                SELECT DATEADD(day,1,BusinessDate) FROM Days WHERE DATEADD(day,1,BusinessDate)<@end
            )
            SELECT d.BusinessDate,s.ShiftId,s.Name,h.Opening,h.Expenses,h.Counted,h.Sales,
                   e.FullName,h.ConfirmedAt,COALESCE(t.Amount,0) AS CashSales
            FROM Days d CROSS JOIN Shift s
            LEFT JOIN CashHandover h ON h.BusinessDate=d.BusinessDate AND h.ShiftId=s.ShiftId
            LEFT JOIN Employee e ON e.EmployeeId=h.ConfirmedBy
            OUTER APPLY (
                SELECT SUM(p.Amount) AS Amount FROM #payments p
                WHERE p.Method='Cash' AND CAST(p.PaidAt AS date)=d.BusinessDate
                  AND CAST(p.PaidAt AS time)>=s.StartTime AND CAST(p.PaidAt AS time)<s.EndTime
            ) t
            WHERE @employee=0 AND (@shift=0 OR s.ShiftId=@shift)
            ORDER BY d.BusinessDate DESC,s.StartTime;
            """;
        command.Parameters.AddWithValue("@start", f.Start);
        command.Parameters.AddWithValue("@previous", f.Start - (f.End - f.Start));
        command.Parameters.AddWithValue("@end", f.End);
        command.Parameters.AddWithValue("@employee", f.Employee);
        command.Parameters.AddWithValue("@shift", f.Shift);
        using var adapter = new SqlDataAdapter(command);
        var result = new DataSet();
        adapter.Fill(result);
        return result;
    }

    internal static DataRow? CurrentCash() => DbHelper.ExecuteQuery("""
        SELECT CAST(GETDATE() AS date) BusinessDate,s.ShiftId,s.Name,h.Opening,h.Expenses,h.Counted,h.ConfirmedAt,
          (SELECT COALESCE(SUM(p.Amount),0) FROM Payment p JOIN SaleOrder o ON o.OrderId=p.OrderId
           WHERE o.Status='Paid' AND p.Method='Cash' AND CAST(p.PaidAt AS date)=CAST(GETDATE() AS date)
           AND CAST(p.PaidAt AS time)>=s.StartTime AND CAST(p.PaidAt AS time)<s.EndTime) CashSales
        FROM Shift s LEFT JOIN CashHandover h ON h.ShiftId=s.ShiftId AND h.BusinessDate=CAST(GETDATE() AS date)
        WHERE CAST(GETDATE() AS time)>=s.StartTime AND CAST(GETDATE() AS time)<s.EndTime
        """).AsEnumerable().FirstOrDefault();

    internal static void SaveCash(DataRow shift, decimal opening, decimal expenses, decimal? counted)
    {
        using var connection = DbHelper.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            IF NOT EXISTS (SELECT 1 FROM Employee e JOIN Role r ON r.RoleId=e.RoleId
                WHERE e.EmployeeId=@user AND e.IsActive=1 AND r.Name IN (N'Quản lý',N'Thu ngân'))
                THROW 51002,N'Bạn không có quyền bàn giao ca.',1;
            IF @day>CAST(GETDATE() AS date) OR (@day=CAST(GETDATE() AS date) AND
                EXISTS (SELECT 1 FROM Shift WHERE ShiftId=@shift AND StartTime>CAST(GETDATE() AS time)))
                THROW 51003,N'Ca chưa bắt đầu.',1;
            DECLARE @saved datetime2, @closed decimal(18,0);
            SELECT @saved=ConfirmedAt,@closed=Counted FROM CashHandover WITH (UPDLOCK,HOLDLOCK)
            WHERE BusinessDate=@day AND ShiftId=@shift;
            IF @closed IS NOT NULL OR @saved<>@version OR (@saved IS NULL AND @version IS NOT NULL)
               OR (@saved IS NOT NULL AND @version IS NULL)
                THROW 51000,N'Ca đã thay đổi. Hãy tải lại báo cáo.',1;
            IF @sales<>(
                SELECT COALESCE(SUM(p.Amount),0) FROM Payment p
                JOIN SaleOrder o ON o.OrderId=p.OrderId JOIN Shift s ON s.ShiftId=@shift
                WHERE o.Status='Paid' AND p.Method='Cash'
                  AND p.PaidAt>=@day AND p.PaidAt<DATEADD(day,1,@day)
                  AND CAST(p.PaidAt AS time)>=s.StartTime AND CAST(p.PaidAt AS time)<s.EndTime)
                THROW 51001,N'Doanh thu đã thay đổi. Hãy tải lại báo cáo.',1;
            IF @saved IS NULL
                INSERT CashHandover(BusinessDate,ShiftId,ConfirmedBy,Opening,Sales,Expenses,Counted)
                VALUES(@day,@shift,@user,@opening,@sales,@expenses,@counted);
            ELSE
                UPDATE CashHandover SET Opening=@opening,Sales=@sales,Expenses=@expenses,
                    Counted=@counted,ConfirmedBy=@user,ConfirmedAt=SYSDATETIME()
                WHERE BusinessDate=@day AND ShiftId=@shift;
            COMMIT;
            """;
        command.Parameters.AddWithValue("@day", shift["BusinessDate"]);
        command.Parameters.AddWithValue("@shift", shift["ShiftId"]);
        command.Parameters.Add("@version", SqlDbType.DateTime2).Value = shift["ConfirmedAt"];
        decimal sales = (decimal)shift["CashSales"];
        command.Parameters.AddWithValue("@user", Session.EmployeeId);
        command.Parameters.AddWithValue("@opening", opening);
        command.Parameters.AddWithValue("@sales", sales);
        command.Parameters.AddWithValue("@expenses", expenses);
        command.Parameters.AddWithValue("@counted", (object?)counted ?? DBNull.Value);
        connection.Open();
        command.ExecuteNonQuery();
    }
}
