using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;

namespace DoAnLapTrinhTrucQuan.BLL;

internal class ShiftRequestBLL
{
    private readonly ShiftRequestDAL dal = new();
    public List<TargetShift> Shifts() => dal.Shifts();

    public bool Submit(PersonalShift source, DateTime date, TargetShift target, string reason) =>
        Session.IsLoggedIn && source.CanRequest && date.Date + target.Start > DateTime.Now &&
        reason.Trim().Length is > 0 and <= 500 &&
        dal.Submit(Session.EmployeeId, source, date, target.Id, reason.Trim());

    public List<ShiftRequest> List(bool manage)
    {
        if (!Session.IsLoggedIn || (manage && !Session.CanManage)) return new();
        return dal.List(Session.EmployeeId, manage);
    }

    public void Review(ShiftRequest request, bool approve)
    {
        if (!Session.IsLoggedIn || !Session.CanManage || request.Status != "Pending" ||
            (approve && !request.HasTarget))
            throw new InvalidOperationException("Không thể xử lý yêu cầu này.");
        dal.Review(Session.EmployeeId, request.Id, approve);
    }
}
