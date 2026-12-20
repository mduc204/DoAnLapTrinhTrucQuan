using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;

namespace DoAnLapTrinhTrucQuan.BLL;

internal class MyScheduleBLL
{
    private readonly MyScheduleDAL dal = new();
    public DateTime? NearestDate() => dal.NearestDate(Session.EmployeeId);

    public (List<PersonalShift> Week, List<PersonalShift> Today) Load(DateTime monday)
    {
        var shifts = dal.Load(Session.EmployeeId, monday);
        return (shifts.Where(s => s.Date >= monday && s.Date < monday.AddDays(7)).ToList(),
            shifts.Where(s => s.Date == DateTime.Today && s.Status != "Absent").ToList());
    }

    public static (int Count, double Hours, int DaysOff) Summary(IEnumerable<PersonalShift> week)
    {
        var shifts = week.Where(s => s.Status != "Absent").ToList();
        return (shifts.Count, shifts.Sum(s => Math.Max(0, (s.End - s.Start).TotalHours - 0.5)),
            7 - shifts.Select(s => s.Date).Distinct().Count());
    }
}
