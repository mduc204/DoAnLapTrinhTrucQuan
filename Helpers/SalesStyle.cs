namespace DoAnLapTrinhTrucQuan.Helpers;

internal static class SalesStyle
{
    internal static void Page(Control page, Label heading, string title)
    {
        page.BackColor = UIHelper.BgMain;
        page.ForeColor = UIHelper.TextMain;
        page.Padding = new Padding(16, 12, 16, 12);
        heading.Text = title;
        heading.Font = UIHelper.FontTitleLarge;
        heading.ForeColor = UIHelper.TextMain;
    }

    internal static void ActionButton(RoundedButton button, bool primary = false)
    {
        button.BorderRadius = 8;
        button.BorderColor = UIHelper.BorderColor;
        button.Font = UIHelper.FontBold;
        button.IsOutlined = !primary;
        button.NormalBackColor = primary ? UIHelper.PrimaryCoffee : Color.White;
        button.HoverBackColor = primary ? UIHelper.PrimaryHover : UIHelper.RowSelected;
        button.DownBackColor = primary ? UIHelper.PrimaryDown : UIHelper.HeaderBg;
        button.BorderWidth = primary ? 0 : 1;
        button.ForeColor = primary ? Color.White : UIHelper.PrimaryCoffee;
    }

    internal static void Card(Control content, int padding = 8)
    {
        var layout = (TableLayoutPanel)content.Parent!;
        var position = layout.GetPositionFromControl(content);
        var panel = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = content is ComboBox ? new Padding(4, 6, 4, 6) : new Padding(4),
            Padding = new Padding(padding),
            TabIndex = content.TabIndex
        };
        if (content is ComboBox combo)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.Font = UIHelper.FontRegular;
        }
        content.BackColor = Color.White;
        panel.Controls.Add(content);
        layout.Controls.Add(panel, position.Column, position.Row);
    }

    internal static void Header(TableLayoutPanel page, TableLayoutPanel header)
    {
        page.RowStyles[0].Height = 52;
        page.RowStyles[1].Height = 48;
        page.RowStyles[2].Height = 40;
        foreach (Button button in header.Controls.OfType<Button>())
            button.Margin = new Padding(4, 8, 4, 8);
    }

    internal static void Filter(Panel panel, Label label, Control input)
    {
        panel.Padding = Padding.Empty;
        label.AutoSize = true;
        label.Font = UIHelper.FontSmallBold;
        label.ForeColor = UIHelper.TextMuted;
        input.Font = UIHelper.FontRegular;
        input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        void Align()
        {
            label.Location = new Point(10, (panel.Height - label.Height) / 2);
            int left = label.Right + 6;
            input.SetBounds(left, (panel.Height - input.Height) / 2, Math.Max(1, panel.Width - left - 8), input.Height);
        }
        panel.Resize += (_, _) => Align();
        Align();
    }

    internal static void Grid(DataGridView grid, int quantityColumn, params int[] moneyColumns)
    {
        UIHelper.StyleDataGridView(grid);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.Columns[0].DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        foreach (DataGridViewColumn column in grid.Columns)
        {
            var alignment = DataGridViewContentAlignment.MiddleLeft;
            if (column.Index == quantityColumn)
                alignment = DataGridViewContentAlignment.MiddleCenter;
            else if (moneyColumns.Contains(column.Index))
                alignment = DataGridViewContentAlignment.MiddleRight;

            column.HeaderCell.Style.Alignment = alignment;
            column.DefaultCellStyle.Alignment = alignment;
        }
    }

    internal static void Summary(Label label)
    {
        label.BackColor = UIHelper.HeaderBg;
        label.ForeColor = UIHelper.TextMain;
        label.Font = UIHelper.FontBold;
        label.Padding = new Padding(8, 0, 8, 0);
    }
}
