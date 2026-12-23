namespace DoAnLapTrinhTrucQuan.Models.Staff;

internal record ScheduleSlot(int ShiftId, string Name, TimeSpan Start, TimeSpan End,
    DateTime? Date, string? EmployeeName, string? RoleName);

internal record StaffChoice(int EmployeeId, string Employee, string Role, int ShiftId,
    int? AssignmentId, string? Status, bool Active)
{
    public bool Editable => Status == "Scheduled" || (Active && AssignmentId == null);
}
