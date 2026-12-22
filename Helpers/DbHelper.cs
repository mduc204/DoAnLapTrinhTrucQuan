using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.Helpers
{
    /// <summary>
    /// Tiện ích kết nối và thực thi truy vấn Cơ sở dữ liệu SQL Server (ADO.NET)
    /// </summary>
    public static class DbHelper
    {
        public static string ConnectionString { get; set; } =
            "Server=localhost\\SQLEXPRESS;Database=MocCafeDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static string Error(Exception ex) => ex switch
        {
            SqlException { Number: 2601 or 2627 } => "Dữ liệu bị trùng. Hãy tải lại và kiểm tra mã.",
            SqlException { Number: 547 } => "Dữ liệu đang liên kết với bản ghi khác hoặc không hợp lệ.",
            SqlException { Number: >= 51000 and <= 51003 } => ex.Message,
            SqlException => "Không thể cập nhật hoặc tải dữ liệu. Hãy kiểm tra kết nối và thử lại.",
            _ => ex.Message
        };

        public static bool TestConnection(out string message)
        {
            try
            {
                using SqlConnection conn = GetConnection();
                conn.Open();
                message = $"Kết nối thành công tới {conn.DataSource} / {conn.Database}";
                return true;
            }
            catch (Exception ex)
            {
                message = "Lỗi kết nối SQL Server: " + ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            using SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = GetConnection();
            using SqlCommand cmd = new SqlCommand(query, conn);
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            conn.Open();
            return cmd.ExecuteScalar();
        }
    }
}
