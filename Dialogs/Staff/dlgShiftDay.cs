using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;

namespace DoAnLapTrinhTrucQuan.Forms;

internal sealed class dlgShiftDay : Form
{
    private readonly DataGridView grid = new();
    public List<StaffChoice> Changes { get; private set; } = new();

    public dlgShiftDay(DateTime date, List<ScheduleSlot> shifts, List<StaffChoice> staff, int focus)
    {
        Text = $"Xếp ca ngày {date:dd/MM/yyyy}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(820, 540);
        MinimumSize = new Size(690, 410);
        BackColor = UIHelper.BgMain;
        Padding = new Padding(16);
        Font = UIHelper.FontRegular;
        MinimizeBox = false;
        var heading = new Label
        {
            Dock = DockStyle.Top, Height = 60, ForeColor = UIHelper.TextMain,
            Text = "Tích để thêm ca, bỏ tích để gỡ ca. Ô màu xám không thể chỉnh sửa.\nLịch sẽ hiển thị cho nhân viên ngay khi lưu."
        };
        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 58, FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };
        var save = new RoundedButton { Text = "Lưu lịch" };
        var cancel = new RoundedButton { Text = "Hủy", DialogResult = DialogResult.Cancel };
        SalesStyle.ActionButton(save, true);
        SalesStyle.ActionButton(cancel);
        save.Size = cancel.Size = new Size(128, 40);
        footer.Controls.AddRange([save, cancel]);
        CancelButton = cancel;
        save.Click += (_, _) => ConfirmChanges();

        UIHelper.StyleDataGridView(grid);
        grid.Dock = DockStyle.Fill;
        grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = false;
        grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 60;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.RowTemplate.Height = 42;
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Nhân viên", ReadOnly = true, FillWeight = 210,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Vai trò", ReadOnly = true, FillWeight = 110, MinimumWidth = 100,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        foreach (var shift in shifts)
            grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = $@"{shift.Name}{Environment.NewLine}{shift.Start:hh\:mm} - {shift.End:hh\:mm}",
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

        foreach (var employee in staff.GroupBy(c => c.EmployeeId))
        {
            var first = employee.First();
            var row = grid.Rows[grid.Rows.Add()];
            row.Cells[0].Value = first.Employee + (first.Active ? "" : " (khóa)");
            row.Cells[1].Value = first.Role;
            for (int i = 0; i < shifts.Count; i++)
            {
                var choice = employee.Single(c => c.ShiftId == shifts[i].ShiftId);
                var cell = row.Cells[i + 2];
                cell.Tag = choice;
                cell.Value = choice.AssignmentId.HasValue;
                if (choice.Editable) continue;
                cell.ReadOnly = true;
                cell.Style.BackColor = Color.Gainsboro;
                cell.ToolTipText = choice.Status switch
                {
                    "Completed" => "Đã hoàn thành",
                    "Absent" => "Vắng mặt",
                    _ => "Tài khoản đã khóa"
                };
            }
        }
        Controls.AddRange([grid, heading, footer]);
        if (grid.Rows.Count > 0 && focus >= 0)
            grid.CurrentCell = grid.Rows[0].Cells[focus + 2];
    }

    private void ConfirmChanges()
    {
        grid.EndEdit();
        Changes = grid.Rows.Cast<DataGridViewRow>().SelectMany(row => row.Cells.Cast<DataGridViewCell>())
            .Where(cell => cell.Tag is StaffChoice c && c.Editable &&
                Convert.ToBoolean(cell.Value) != c.AssignmentId.HasValue)
            .Select(cell => (StaffChoice)cell.Tag!).ToList();
        int removed = Changes.Count(c => c.AssignmentId.HasValue);
        if (removed > 0 && MessageBox.Show(this,
            $"Gỡ {removed} lượt phân ca và thêm {Changes.Count - removed} lượt phân ca?",
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        DialogResult = Changes.Count == 0 ? DialogResult.Cancel : DialogResult.OK;
    }
}
