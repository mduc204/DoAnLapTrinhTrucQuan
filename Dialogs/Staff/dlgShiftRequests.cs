using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Staff;
using Microsoft.Data.SqlClient;

namespace DoAnLapTrinhTrucQuan.Forms;

internal sealed class dlgShiftRequests : Form
{
    private readonly ShiftRequestBLL service = new();
    private readonly bool manage;
    private readonly DataGridView grid = new();
    private readonly RoundedButton approve = new() { Text = "Duyệt" };
    private readonly RoundedButton reject = new() { Text = "Từ chối" };
    private readonly TextBox detail = new() { Dock = DockStyle.Bottom, Multiline = true,
        ReadOnly = true, BackColor = Color.White, Height = 90, ScrollBars = ScrollBars.Vertical };
    private ShiftRequest? Selected => grid.CurrentRow?.Tag as ShiftRequest;

    public dlgShiftRequests(bool manage)
    {
        this.manage = manage;
        Text = manage ? "Yêu cầu đổi ca" : "Yêu cầu đổi ca của tôi";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(990, 530);
        MinimumSize = new Size(800, 400);
        Font = UIHelper.FontRegular;
        Padding = new Padding(16);
        BackColor = UIHelper.BgMain;

        UIHelper.StyleDataGridView(grid);
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (string title in new[] { "Nhân viên", "Ca gốc", "Ca đề nghị", "Ngày gửi", "Trạng thái" })
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title,
                SortMode = DataGridViewColumnSortMode.NotSortable });
        grid.Columns[0].Visible = manage;
        grid.Columns[0].FillWeight = 145;
        grid.SelectionChanged += (_, _) => ShowDetail();
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
        var reload = new RoundedButton { Text = "Tải lại" };
        foreach (var button in new[] { approve, reject, reload })
        {
            SalesStyle.ActionButton(button, button == approve);
            button.Size = new Size(120, 38);
            footer.Controls.Add(button);
        }
        approve.Visible = reject.Visible = manage;
        approve.Click += (_, _) => Review(true);
        reject.Click += (_, _) => Review(false);
        reload.Click += (_, _) => Reload();
        Controls.AddRange([grid, detail, footer]);
        Shown += (_, _) => Reload();
    }

    private void Reload()
    {
        grid.Rows.Clear();
        try
        {
            foreach (var item in service.List(manage))
            {
                int index = grid.Rows.Add(item.Employee, item.Original, item.Target,
                    item.Created.ToString("dd/MM/yyyy HH:mm"), item.State);
                var row = grid.Rows[index];
                row.Tag = item;
                row.Cells[4].Style.ForeColor = item.Status switch
                {
                    "Approved" => UIHelper.BadgeGreenText,
                    "Rejected" => UIHelper.DangerRed,
                    _ => Color.DarkGoldenrod
                };
            }
            ShowDetail();
        }
        catch (SqlException ex) { MessageBox.Show(this, ex.Message, "Không tải được yêu cầu"); }
    }

    private void ShowDetail()
    {
        var item = Selected;
        reject.Enabled = manage && item?.Status == "Pending";
        approve.Enabled = reject.Enabled && item!.HasTarget;
        detail.Text = item == null ? "Chưa có yêu cầu đổi ca." :
            $"Lý do: {item.Reason}" + (item.Reviewer.Length > 0 ? $"\r\nNgười xử lý: {item.Reviewer}" : "") +
            (item.HasTarget ? "" : "\r\nYêu cầu cũ thiếu ca đích. Hãy từ chối để nhân viên gửi lại.");
    }

    private void Review(bool accept)
    {
        if (Selected is not { } item) return;
        string action = accept ? "Duyệt" : "Từ chối";
        if (MessageBox.Show(this, $"{action} yêu cầu của {item.Employee}?\n{item.Original} → {item.Target}",
            Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try { service.Review(item, accept); }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            MessageBox.Show(this, ex.Message, "Không thể xử lý yêu cầu");
        }
        Reload();
    }
}
