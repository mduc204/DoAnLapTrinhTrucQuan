namespace DoAnLapTrinhTrucQuan.Helpers;

internal static class SalesStyle
{
    internal static void Page(Control page, Label heading, string title)
    {
        page.BackColor = UIHelper.BgMain;
        page.ForeColor = UIHelper.TextMain;
        page.Padding = new Padding(16);
        heading.Text = title;
        heading.Font = UIHelper.FontTitleLarge;
        heading.ForeColor = UIHelper.TextMain;
    }

    internal static void ActionButton(RoundedButton button, bool primary = false)
    {
        button.BorderRadius = 8;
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
            Margin = new Padding(4),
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

    internal static void Grid(DataGridView grid, int quantityColumn, params int[] moneyColumns)
    {
        UIHelper.StyleDataGridView(grid);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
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
