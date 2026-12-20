namespace DoAnLapTrinhTrucQuan.Helpers;

internal static class ScheduleStyle
{
    public static (Color Background, Color Text) Shift(int slot) => slot switch
    {
        0 => (Color.FromArgb(221, 244, 228), Color.DarkGreen),
        1 => (Color.FromArgb(222, 235, 255), Color.MidnightBlue),
        _ => (Color.FromArgb(235, 222, 255), Color.Indigo)
    };

    public static void WeekToolbar(Label week, Label today)
    {
        week.AutoSize = false;
        week.Width = 320;
        week.BackColor = Color.FromArgb(255, 241, 237);
        today.BackColor = Color.FromArgb(255, 220, 195);
        week.ForeColor = today.ForeColor = Color.FromArgb(44, 22, 14);
    }

    public static void DateHeader(Label label, DateTime date)
    {
        label.Text = date.ToString("dd/MM", System.Globalization.CultureInfo.InvariantCulture);
        label.Parent!.BackColor = date == DateTime.Today ? UIHelper.RowSelected : Color.White;
    }
}
