namespace DoAnLapTrinhTrucQuan.Helpers;

internal static class ScheduleStyle
{
    public static (Color Background, Color Text) Shift(int slot) => slot switch
    {
        0 => (Color.FromArgb(221, 244, 228), Color.DarkGreen),
        1 => (Color.FromArgb(222, 235, 255), Color.MidnightBlue),
        _ => (Color.FromArgb(235, 222, 255), Color.Indigo)
    };

    public static void WeekToolbar(Panel toolbar, Label title, RoundedButton secondary, RoundedButton primary,
        FlowLayoutPanel navigation, Label week, Label today, Label status)
    {
        int Px(int value) => toolbar.LogicalToDeviceUnits(value);
        toolbar.Height = Px(60);
        title.Location = new Point(Px(16), (toolbar.Height - title.Height) / 2);
        primary.Anchor = secondary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        primary.SetBounds(toolbar.ClientSize.Width - Px(144), Px(12), Px(128), Px(36));
        secondary.SetBounds(primary.Left - Px(216), Px(12), Px(208), Px(36));

        var row = navigation.Parent!;
        row.Height = Px(52);
        navigation.WrapContents = false;
        navigation.BackColor = UIHelper.BgMain;
        navigation.Padding = new Padding(Px(16), Px(4), 0, 0);
        navigation.Width = Px(688);
        foreach (Control item in navigation.Controls)
        {
            item.AutoSize = false;
            item.Size = new Size(Px(item == week ? 296 : item == today ? 96 : 116), Px(36));
            item.Margin = new Padding(0, 0, Px(8), 0);
            item.Font = UIHelper.FontBold;
        }
        week.BackColor = UIHelper.HeaderBg;
        today.BackColor = UIHelper.RowSelected;
        week.ForeColor = today.ForeColor = UIHelper.PrimaryCoffee;
        status.Font = UIHelper.FontStatusBadge;
        status.AutoSize = false;
        status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        status.SetBounds(row.ClientSize.Width - status.Width - Px(16), Px(4), status.Width, Px(36));
    }

    public static void DateHeader(Label label, DateTime date)
    {
        label.Text = date.ToString("dd/MM", System.Globalization.CultureInfo.InvariantCulture);
        label.Parent!.BackColor = date == DateTime.Today ? UIHelper.RowSelected : Color.White;
    }
}
