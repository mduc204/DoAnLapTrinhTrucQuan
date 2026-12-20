using System;
using System.Text.RegularExpressions;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Account;

namespace DoAnLapTrinhTrucQuan.BLL
{
    public class AccountBLL
    {
        private readonly AccountDAL _accountDal = new();

        public bool Login(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return false;
            }

            try
            {
                EmployeeAccount? emp = _accountDal.GetByUsername(username);
                if (emp == null || !PasswordHelper.VerifyPassword(password, emp.PasswordHash))
                {
                    errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                    return false;
                }

                if (!emp.IsActive)
                {
                    errorMessage = "Tài khoản này đã bị khóa hoặc ngừng hoạt động.";
                    return false;
                }

                Session.Login(
                    emp.EmployeeId,
                    emp.Code,
                    emp.Username,
                    emp.FullName,
                    emp.RoleId,
                    emp.RoleName,
                    emp.Phone,
                    emp.Email,
                    emp.IsAdmin);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể kết nối cơ sở dữ liệu: " + ex.Message;
                return false;
            }
        }

        public List<EmployeeAccount> GetEmployees() => _accountDal.GetAllEmployee();

        public bool UpdateEmployee(EmployeeAccount employee, string name, string phone, string email,
            DateTime hireDate, int roleId, out string error)
        {
            if (employee.EmployeeId == Session.EmployeeId && roleId != employee.RoleId)
            {
                error = "Không thể đổi vai trò của tài khoản đang đăng nhập.";
                return false;
            }
            if (_accountDal.ExistsPhoneOrEmailForOther(employee.EmployeeId, phone, email, out string conflict))
            {
                error = $"{conflict} đã được sử dụng bởi nhân viên khác.";
                return false;
            }
            error = "Không thể cập nhật nhân viên.";
            return _accountDal.UpdateEmployee(employee.EmployeeId, name, phone, email, hireDate, roleId);
        }

        public bool SetEmployeeActive(int id, bool active) =>
            id != Session.EmployeeId && _accountDal.SetEmployeeActive(id, active);

        public bool DeleteEmployee(int id) =>
            id != Session.EmployeeId && _accountDal.DeleteEmployee(id);

        public bool CreateEmployee(EmployeeAccount employee, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(employee.FullName) || string.IsNullOrWhiteSpace(employee.Username)
                || string.IsNullOrWhiteSpace(employee.Phone) || password.Length < 6)
            {
                errorMessage = "Vui lòng nhập đầy đủ thông tin và mật khẩu tối thiểu 6 ký tự.";
                return false;
            }

            if (_accountDal.GetByUsername(employee.Username) != null)
            {
                errorMessage = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            try
            {
                if (_accountDal.ExistsPhoneOrEmailForOther(0, employee.Phone, employee.Email, out string conflict))
                {
                    errorMessage = $"{conflict} đã được sử dụng bởi nhân viên khác.";
                    return false;
                }

                return _accountDal.CreateEmployee(employee, PasswordHelper.HashPassword(password));
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể tạo nhân viên: " + ex.Message;
                return false;
            }
        }

        public bool AdminResetPassword(int employeeId, string newPassword, string confirmPassword, out string errorMessage)
        {
            errorMessage = "Chỉ quản lý được đặt lại mật khẩu nhân viên.";
            if (!Session.IsLoggedIn || !Session.IsAdmin) return false;

            if (!ValidateNewPassword(newPassword, confirmPassword, requireLowercase: false, out errorMessage))
                return false;

            try
            {
                string hash = PasswordHelper.HashPassword(newPassword);
                if (!_accountDal.UpdatePasswordHash(employeeId, hash))
                {
                    errorMessage = "Không thể cập nhật mật khẩu.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi cập nhật mật khẩu: " + ex.Message;
                return false;
            }
        }

        public bool ChangePassword(
            int employeeId,
            string currentPassword,
            string newPassword,
            string confirmPassword,
            out int errorField, // 1: current, 2: new, 3: confirm, 0: general
            out string errorMessage)
        {
            errorField = 0;
            errorMessage = string.Empty;

            if (employeeId <= 0)
            {
                errorMessage = "Chưa xác định tài khoản đang đăng nhập.";
                return false;
            }

            try
            {
                EmployeeAccount? emp = _accountDal.GetById(employeeId);
                if (emp == null)
                {
                    errorMessage = "Không tìm thấy thông tin tài khoản.";
                    return false;
                }

                if (!PasswordHelper.VerifyPassword(currentPassword, emp.PasswordHash))
                {
                    errorField = 1;
                    errorMessage = "Mật khẩu hiện tại không đúng.";
                    return false;
                }

                if (!IsStrongPassword(newPassword, requireLowercase: true))
                {
                    errorField = 2;
                    errorMessage = "Mật khẩu mới cần ≥8 ký tự, gồm chữ hoa, chữ thường và số.";
                    return false;
                }

                if (confirmPassword != newPassword)
                {
                    errorField = 3;
                    errorMessage = "Mật khẩu xác nhận không khớp.";
                    return false;
                }

                string newHash = PasswordHelper.HashPassword(newPassword);
                if (!_accountDal.UpdatePasswordHash(employeeId, newHash))
                {
                    errorMessage = "Không thể cập nhật mật khẩu.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi đổi mật khẩu: " + ex.Message;
                return false;
            }
        }

        public EmployeeAccount? GetCurrentProfile(out string shiftSummary)
        {
            shiftSummary = "Theo lịch phân ca của cửa hàng";
            EmployeeAccount? emp = Session.EmployeeId > 0
                ? _accountDal.GetById(Session.EmployeeId)
                : (!string.IsNullOrWhiteSpace(Session.Username) ? _accountDal.GetByUsername(Session.Username) : null);

            if (emp != null)
            {
                shiftSummary = _accountDal.GetShiftSummary(emp.EmployeeId);
            }

            return emp;
        }

        public int CountMonthlyShifts(int employeeId)
        {
            var today = DateTime.Today;
            var start = new DateTime(today.Year, today.Month, 1);
            return _accountDal.CountShifts(employeeId, start, start.AddMonths(1));
        }

        public bool UpdateProfile(
            int employeeId,
            string fullName,
            string phone,
            string email,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            if (fullName.Trim().Length < 2)
            {
                errorMessage = "Họ và tên phải có ít nhất 2 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                errorMessage = "Số điện thoại không được để trống.";
                return false;
            }

            if (!Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorMessage = "Địa chỉ email không hợp lệ.";
                return false;
            }

            try
            {
                if (_accountDal.ExistsPhoneOrEmailForOther(employeeId, phone, email, out string conflict))
                {
                    errorMessage = $"{conflict} đã được sử dụng bởi nhân viên khác.";
                    return false;
                }

                if (!_accountDal.UpdateProfile(employeeId, fullName, phone, email))
                {
                    errorMessage = "Không thể lưu thay đổi hồ sơ.";
                    return false;
                }

                Session.FullName = fullName.Trim();
                Session.Phone = phone.Trim();
                Session.Email = email.Trim();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi cập nhật hồ sơ: " + ex.Message;
                return false;
            }
        }

        internal static bool ValidateNewPassword(
            string newPassword,
            string confirmPassword,
            bool requireLowercase,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsStrongPassword(newPassword, requireLowercase))
            {
                errorMessage = "Mật khẩu mới cần ít nhất 8 ký tự, gồm chữ hoa và số.";
                return false;
            }

            if (newPassword != confirmPassword)
            {
                errorMessage = "Mật khẩu xác nhận không khớp. Vui lòng nhập lại.";
                return false;
            }

            return true;
        }

        private static bool IsStrongPassword(string password, bool requireLowercase)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;
            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;
            if (requireLowercase && !Regex.IsMatch(password, "[a-z]"))
                return false;
            if (!Regex.IsMatch(password, "[0-9]"))
                return false;
            return true;
        }
    }
}
