namespace DoAnLapTrinhTrucQuan.Helpers
{
    /// <summary>
    /// Quản lý thông tin phiên làm việc của người dùng hiện tại (Session)
    /// </summary>
    public static class Session
    {
        public static int EmployeeId { get; set; }
        public static string EmployeeCode { get; set; } = string.Empty;
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static int RoleId { get; set; }
        public static string Role { get; set; } = string.Empty;
        public static string Phone { get; set; } = string.Empty;
        public static string Email { get; set; } = string.Empty;
        public static bool IsAdmin { get; set; }

        public static bool CanManage => IsLoggedIn && IsAdmin && Role == "Quản lý";

        public static bool CanCollect => CanManage || (IsLoggedIn && Role == "Thu ngân");
        public static bool CanSell => CanCollect || (IsLoggedIn && Role == "Phục vụ");
        public static bool CanViewOrders => CanSell || (IsLoggedIn && Role == "Pha chế");
        public static bool CanStock => CanManage || (IsLoggedIn && Role == "Quản kho");
        public static bool CanViewStock => CanStock || (IsLoggedIn && Role == "Pha chế");

        public static bool IsLoggedIn => EmployeeId > 0 && !string.IsNullOrWhiteSpace(Username);

        public static void Login(string username, string fullName, string role, bool isAdmin)
        {
            Username = username;
            FullName = fullName;
            Role = role;
            IsAdmin = isAdmin;
        }

        public static void Login(
            int employeeId,
            string employeeCode,
            string username,
            string fullName,
            int roleId,
            string role,
            string phone,
            string email,
            bool isAdmin)
        {
            EmployeeId = employeeId;
            EmployeeCode = employeeCode;
            Username = username;
            FullName = fullName;
            RoleId = roleId;
            Role = role;
            Phone = phone;
            Email = email;
            IsAdmin = isAdmin;
        }

        public static void Logout()
        {
            EmployeeId = 0;
            EmployeeCode = string.Empty;
            Username = string.Empty;
            FullName = string.Empty;
            RoleId = 0;
            Role = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            IsAdmin = false;
        }
    }
}
