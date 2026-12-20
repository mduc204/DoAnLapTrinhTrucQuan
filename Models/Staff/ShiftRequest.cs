namespace DoAnLapTrinhTrucQuan.Models.Staff;

internal record TargetShift(int Id, string Name, TimeSpan Start, TimeSpan End)
{
    public override string ToString() => $@"{Name} ({Start:hh\:mm} - {End:hh\:mm})";
}

internal record ShiftRequest(int Id, string Employee, string Original, string Target,
    string Reason, DateTime Created, string Status, string Reviewer, bool HasTarget)
{
    public string State => Status switch
    {
        "Pending" => "Chờ duyệt",
        "Approved" => "Đã duyệt",
        _ => "Từ chối"
    };
}
