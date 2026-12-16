using System;

namespace DoAnLapTrinhTrucQuan.Models.Account
{
    public class EmployeeAccount
    {
        public int EmployeeId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string Address { get; set; } = string.Empty;
        public DateTime? HireDate { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public bool IsAdmin =>
            RoleId == 5 ||
            RoleName.Equals("Quản lý", StringComparison.OrdinalIgnoreCase);
    }
}
