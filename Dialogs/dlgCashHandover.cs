using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.Dialogs;

internal sealed class dlgCashHandover : Form
{
    private readonly NumericUpDown opening;
    private readonly NumericUpDown expenses;
    private readonly NumericUpDown counted;
    internal decimal Opening => opening.Value;
    internal decimal Expenses => expenses.Value;
    internal decimal Counted => counted.Value;

    internal dlgCashHandover(string shift, decimal sales, decimal initialOpening, decimal initialExpenses)
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Quỹ tiền mặt và bàn giao ca";
        Font = UIHelper.FontRegular;
        ClientSize = new Size(588, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = MinimizeBox = MaximizeBox = false;

        var heading = Caption(this, "", 22, 15, 544, 36, UIHelper.FontTitleLarge);
        SalesStyle.Page(this, heading, "Quỹ tiền mặt và bàn giao ca");
        Caption(this, shift, 24, 52, 540, 24, UIHelper.FontRegular).ForeColor = UIHelper.TextMuted;

        var entry = Card(88, 220);
        Caption(entry, "Tiền bán hàng bằng tiền mặt", 18, 10, 248, 36, UIHelper.FontBold);
        var revenue = Caption(entry, Money(sales), 266, 10, 260, 36, UIHelper.FontTitleMedium, true);
        revenue.ForeColor = UIHelper.PrimaryCoffee;
        entry.Controls.Add(new Panel { Bounds = new Rectangle(18, 52, 508, 1), BackColor = UIHelper.BorderColor });
        opening = Amount(entry, "Tiền mặt đầu ca", 66, initialOpening);
        expenses = Amount(entry, "Chi quỹ tại két", 116, initialExpenses);
        counted = Amount(entry, "Tiền thực đếm khi bàn giao", 166, 0);

        var summary = Card(320, 96);
        summary.FillColor = UIHelper.HeaderBg;
        Caption(summary, "Dự kiến trong két", 18, 9, 205, 38, UIHelper.FontBold);
        var expected = Caption(summary, "", 224, 9, 302, 38, UIHelper.FontTitleLarge, true);
        expected.ForeColor = UIHelper.PrimaryCoffee;
        var status = Caption(summary, "Chênh lệch kiểm kê", 18, 49, 205, 32, UIHelper.FontRegular);
        var difference = Caption(summary, "", 224, 49, 302, 32, UIHelper.FontTitleMedium, true);
        var note = Caption(this, "", 24, 420, 540, 34, UIHelper.FontSmall);
        var cancel = Action("Hủy", 22, 110);
        var save = Action("Lưu tạm", 218, 128);
        var confirm = Action("Bàn giao ca", 356, 210, true);
        CancelButton = cancel;
        cancel.DialogResult = DialogResult.Cancel;

        bool reviewing = false;
        void UpdateTotals()
        {
            decimal balance = Opening + sales - Expenses;
            decimal delta = Counted - balance;
            expected.Text = Money(balance);
            status.Text = delta switch { < 0 => "Thiếu quỹ", > 0 => "Thừa quỹ", _ => "Khớp quỹ" };
            difference.ForeColor = delta switch
            {
                < 0 => UIHelper.BadgeRedText, > 0 => UIHelper.BadgeOrangeText, _ => UIHelper.BadgeGreenText
            };
            difference.Text = Money(Math.Abs(delta));
        }
        void Review(bool active)
        {
            reviewing = active;
            foreach (var input in new[] { opening, expenses, counted })
                input.ReadOnly = active;
            entry.Enabled = !active;
            heading.Text = active ? "Kiểm tra trước khi bàn giao" : "Quỹ tiền mặt và bàn giao ca";
            note.Text = active ? "Sau khi xác nhận, bạn sẽ không thể sửa số liệu của ca này."
                               : "Lưu tạm chỉ lưu tiền đầu ca và chi quỹ. Bạn có thể tiếp tục kiểm kê sau.";
            note.ForeColor = active ? UIHelper.BadgeRedText : UIHelper.TextMuted;
            save.Text = active ? "Quay lại" : "Lưu tạm";
            confirm.Text = active ? "Xác nhận bàn giao" : "Bàn giao ca";
            if (active) save.Focus();
            else opening.Focus();
        }
        foreach (var input in new[] { opening, expenses, counted })
            input.ValueChanged += (_, _) => UpdateTotals();
        save.Click += (_, _) =>
        {
            if (reviewing) Review(false);
            else DialogResult = DialogResult.Retry;
        };
        confirm.Click += (_, _) =>
        {
            if (reviewing) DialogResult = DialogResult.OK;
            else Review(true);
        };
        UpdateTotals();
        Review(false);
        ResumeLayout();
    }

    private static string Money(decimal value) => $"{value:N0} đ";

    private RoundedPanel Card(int y, int height)
    {
        var card = new RoundedPanel { Bounds = new Rectangle(22, y, 544, height) };
        Controls.Add(card);
        return card;
    }

    private static Label Caption(Control parent, string text, int x, int y, int width, int height, Font font, bool right = false)
    {
        var label = new Label
        {
            Text = text, Font = font, BackColor = Color.Transparent, ForeColor = UIHelper.TextMain,
            Bounds = new Rectangle(x, y, width, height),
            TextAlign = right ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft
        };
        parent.Controls.Add(label);
        return label;
    }

    private static NumericUpDown Amount(Control parent, string label, int y, decimal value)
    {
        Caption(parent, label, 18, y, 224, 40, UIHelper.FontRegular);
        var box = new RoundedPanel { Bounds = new Rectangle(246, y, 280, 40), BorderRadius = 8 };
        parent.Controls.Add(box);
        var input = new NumericUpDown
        {
            AccessibleName = label, Maximum = 999999999999999999m, Value = value,
            Font = UIHelper.FontBold, BorderStyle = BorderStyle.None, ThousandsSeparator = true,
            ForeColor = UIHelper.TextMain, TextAlign = HorizontalAlignment.Right, Bounds = new Rectangle(10, 10, 236, 24)
        };
        box.Controls.Add(input);
        Caption(box, "đ", 252, 0, 22, 40, UIHelper.FontBold).ForeColor = UIHelper.TextMuted;
        input.Enter += (_, _) =>
        {
            box.BorderColor = UIHelper.PrimaryCoffee;
            input.Select(0, input.Text.Length);
        };
        input.Leave += (_, _) => box.BorderColor = UIHelper.BorderColor;
        return input;
    }

    private RoundedButton Action(string text, int left, int width, bool primary = false)
    {
        var button = new RoundedButton { Text = text, Bounds = new Rectangle(left, 460, width, 42) };
        SalesStyle.ActionButton(button, primary);
        Controls.Add(button);
        return button;
    }
}
