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

    internal const int FilterWidth = 280;
    internal const int FilterGap = 8;

    internal static void FilterRow(params Control[] fields)
    {
        int x = 0;
        foreach (var field in fields)
        {
            field.SetBounds(x, field.LogicalToDeviceUnits(6), field.LogicalToDeviceUnits(FilterWidth), field.LogicalToDeviceUnits(36));
            x = field.Right + field.LogicalToDeviceUnits(FilterGap);
        }
    }

    internal static void FilterGrid(TableLayoutPanel grid, int count)
    {
        grid.MaximumSize = new Size(grid.LogicalToDeviceUnits((FilterWidth + FilterGap) * count), 0);
        for (int i = 0; i < count; i++)
            grid.ColumnStyles[i] = new ColumnStyle(SizeType.Percent, 100f / count);
        var gap = grid.LogicalToDeviceUnits(new Size(4, 6));
        foreach (Control field in grid.Controls)
            field.Margin = new Padding(gap.Width, gap.Height, gap.Width, gap.Height);
    }

    internal static void DialogActions(Label title, RoundedButton cancel, RoundedButton save, int saveWidth = 160)
    {
        title.Font = UIHelper.FontTitleMedium;
        ActionButton(cancel);
        ActionButton(save, true);
        cancel.Text = "Hủy bỏ";
        int right = save.Right;
        int height = save.LogicalToDeviceUnits(38);
        int width = save.LogicalToDeviceUnits(saveWidth);
        save.SetBounds(right - width, save.Top, width, height);
        cancel.SetBounds(save.Left - save.LogicalToDeviceUnits(120), save.Top, save.LogicalToDeviceUnits(110), height);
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

    internal static void Filter(Control input, string name)
    {
        var panel = input.Parent!;
        input.AccessibleName = name;
        input.Font = UIHelper.FontRegular;
        input.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        input.Dock = DockStyle.None;
        Label? label = null;
        if (input is ComboBox)
        {
            label = new Label
            {
                Text = name.ToUpperInvariant() + ":",
                AutoSize = true,
                Font = UIHelper.FontSmallBold,
                ForeColor = UIHelper.TextMuted,
                BackColor = Color.Transparent
            };
            panel.Controls.Add(label);
            label.Click += (_, _) => input.Focus();
        }

        void Align()
        {
            int inset = input.LogicalToDeviceUnits(8);
            int left = inset;
            if (label != null)
            {
                label.Location = new Point(inset, (panel.Height - label.Height) / 2);
                left = label.Right + input.LogicalToDeviceUnits(4);
            }
            input.SetBounds(left, (panel.Height - input.Height) / 2,
                Math.Max(1, panel.Width - left - inset), input.Height);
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
