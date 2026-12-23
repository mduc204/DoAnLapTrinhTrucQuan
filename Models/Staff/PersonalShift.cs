namespace DoAnLapTrinhTrucQuan.Models.Staff;

internal record PersonalShift(int Id, DateTime Date, string Name, TimeSpan Start, TimeSpan End,
    string Status, bool Pending, string Team, int Slot)
{
    public string Title => "Ca " + Name.ToLowerInvariant();
    public string Hours => $@"{Start:hh\:mm} - {End:hh\:mm}";
    public bool CanRequest => Status == "Scheduled" && !Pending && Date + Start > DateTime.Now;
    public override string ToString() => $"{Date:dd/MM/yyyy} · {Title} ({Hours})";
}
