using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;

namespace DoAnLapTrinhTrucQuan.BLL;

internal class ShiftScheduleBLL
{
    private readonly ShiftScheduleDAL dal = new();
    public bool CanManage => Session.IsLoggedIn && Session.IsAdmin && Session.Role == "Quản lý";

    private void RequireManager()
    {
        if (!CanManage) throw new UnauthorizedAccessException("Chỉ quản lý được xếp lịch.");
    }

    public List<ScheduleSlot> GetWeek(DateTime monday)
    {
        RequireManager();
        return dal.GetWeek(monday.Date);
    }

    public List<StaffChoice> GetDay(DateTime date)
    {
        RequireManager();
        return dal.GetDay(date.Date);
    }

    public void Save(DateTime date, List<StaffChoice> changes)
    {
        RequireManager();
        if (changes.Any(c => !c.Editable))
            throw new InvalidOperationException("Không thể sửa ca đã chấm công hoặc thêm ca cho tài khoản bị khóa.");
        dal.Save(Session.EmployeeId, date.Date, changes);
    }
}
