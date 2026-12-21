using System.Drawing.Drawing2D;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan;

public partial class ucPersonalInfo
{
    private readonly Panel page = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly Label monthly = new(), tenure = new();
    private readonly Button camera = new() { Text = "\uE722", AccessibleName = "Chọn ảnh đại diện",
        FlatStyle = FlatStyle.Flat, BackColor = Color.White, Cursor = Cursors.Hand };
    private readonly Dictionary<TextBox, Panel> boxes = new();
    private readonly Font heading = new("Segoe UI", 16.5f, FontStyle.Bold);
    private readonly Font title = new("Segoe UI", 13, FontStyle.Bold);
    private readonly Font body = new("Segoe UI", 10);
    private readonly Font bold = new("Segoe UI", 10, FontStyle.Bold);
    private readonly Font input = new("Segoe UI", 11);
    private readonly Font icon = new("Segoe MDL2 Assets", 10);
    private readonly Font initialsFont = new("Segoe UI", 22, FontStyle.Bold);
    private Bitmap? avatar;
    private int workTop, securityTop, footerTop;

    private void ConfigureProfile()
    {
        Controls.Add(page);
        pnlLeft.Dock = pnlRight.Dock = DockStyle.None;
        pnlRight.AutoScroll = false;
        pnlLeft.Padding = pnlRight.Padding = Padding.Empty;
        page.Controls.AddRange([lblPageTitle, lblPageSubtitle, pnlLeft, pnlRight]);
        page.BackColor = UIHelper.BgMain;
        lblPageTitle.Text = "Thông tin cá nhân";
        lblPageTitle.Font = heading;
        lblPageTitle.ForeColor = UIHelper.TextMain;
        lblPageSubtitle.Text = "Cập nhật thông tin liên hệ và mật khẩu.";
        lblShiftNote.Text = "Liên hệ quản lý để thay đổi ca làm việc.";
        lblUsernameNote.Visible = false;
        foreach (var label in new[] { lblPageSubtitle, lblRole, lblMessage, lblShiftNote })
        {
            label.Font = body;
            label.ForeColor = UIHelper.TextMuted;
        }
        foreach (var label in new[] { lblName, lblEmployeeId, lblJoinDate, monthly, tenure, lblStatus })
        {
            label.Font = label == lblName || label == monthly || label == tenure ? title : bold;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.ForeColor = UIHelper.TextMain;
            label.AutoEllipsis = true;
            label.UseMnemonic = false;
        }
        monthly.Text = "—";
        lblStatus.Text = "Chưa rõ trạng thái";
        lblRole.AutoEllipsis = true;
        pnlLeft.Controls.AddRange([monthly, tenure, camera]);
        monthly.BackColor = tenure.BackColor = UIHelper.BgMain;
        monthly.ForeColor = tenure.ForeColor = UIHelper.PrimaryCoffee;
        camera.Font = icon;
        camera.FlatAppearance.BorderSize = 0;
        camera.BringToFront();
        camera.Click += ChooseAvatar;
        picAvatar.BackColor = Color.Transparent;
        picAvatar.Paint += PaintAvatar;
        lblName.TextChanged += (_, _) => picAvatar.Invalidate();
        pnlLeft.Paint += PaintSummary;
        pnlRight.Paint += PaintDetails;
        foreach (var label in new[] { lblFullNameLabel, lblPhoneLabel, lblEmailLabel, lblUsernameLabel, lblRoleLabel, lblShiftLabel })
        {
            label.Font = bold;
            label.ForeColor = UIHelper.TextMain;
        }
        foreach (var field in new[] { txtFullName, txtPhone, txtEmail, txtUsername, txtRole, txtShift })
        {
            var box = new Panel { TabIndex = boxes.Count, Cursor = Cursors.IBeam };
            boxes.Add(field, box);
            pnlRight.Controls.Add(box);
            box.Controls.Add(field);
            field.Font = input;
            field.BorderStyle = BorderStyle.None;
            field.BackColor = field.ReadOnly ? UIHelper.BgMain : Color.White;
            field.ForeColor = field.ReadOnly ? UIHelper.TextMuted : UIHelper.TextMain;
            box.Click += (_, _) => field.Focus();
            box.Paint += (_, e) =>
            {
                var rect = new Rectangle(0, 0, box.Width - 1, box.Height - 1);
                DrawBox(e.Graphics, rect, field.BackColor, field.Focused ? UIHelper.PrimaryCoffee : UIHelper.BorderColor, Px(10));
                if (field.ReadOnly)
                    Write(e.Graphics, "\uE72E", icon, new Rectangle(box.Width - Px(36), 0, Px(32), box.Height), true);
            };
            field.Enter += (_, _) => box.Invalidate();
            field.Leave += (_, _) => box.Invalidate();
            if (!field.ReadOnly) field.TextChanged += (_, _) => UpdateSaveState();
        }
        btnSave.Text = "Lưu thay đổi";
        btnChangePassword.Text = "Đổi mật khẩu";
        SalesStyle.ActionButton(btnSave, true);
        SalesStyle.ActionButton(btnCancel);
        SalesStyle.ActionButton(btnChangePassword);
        btnSave.Font = btnCancel.Font = btnChangePassword.Font = bold;
        SizeChanged += (_, _) => page.PerformLayout();
        page.ClientSizeChanged += (_, _) => LayoutProfile();
        DpiChangedAfterParent += (_, _) => LayoutProfile();
        Disposed += (_, _) =>
        {
            avatar?.Dispose();
            foreach (var font in new[] { heading, title, body, bold, input, icon, initialsFont }) font.Dispose();
        };
        LayoutProfile();
    }

    private const double LayoutScale = 0.92;
    private int Px(int value) => LogicalToDeviceUnits((int)Math.Round(value * LayoutScale));

    private void Round(Control control, int radius)
    {
        using var path = UIHelper.GetRoundedPath(control.ClientRectangle, Px(radius));
        control.Region = new Region(path);
    }

    private void LayoutProfile()
    {
        int w = Math.Max(Px(340), page.ClientSize.Width) - Px(32);
        bool stacked = w < Px(840);
        int left = stacked ? w : Math.Clamp(w * 28 / 100, Px(270), Px(410));
        int right = stacked ? w : w - left - Px(22);
        int pad = Px(26), inner = right - 2 * pad;
        bool single = inner < Px(480);
        int col = single ? inner : (inner - Px(22)) / 2;
        int top = Px(86), offset = stacked ? Px(446) : 0;
        int row = Math.Clamp((page.ClientSize.Height - top - offset - Px(378)) / 4, Px(80), Px(116));
        int section = Px(64) + row * (single ? 3 : 2);
        workTop = section;
        securityTop = 2 * section + Px(single ? 54 : 32);
        footerTop = securityTop + Px(single ? 176 : 122);
        int height = footerTop + Px(single ? 126 : 80);
        var origin = page.AutoScrollPosition;
        int x = origin.X + Px(16), y = origin.Y;
        page.SuspendLayout();
        lblPageTitle.SetBounds(x, y + Px(10), w, Px(38));
        lblPageSubtitle.SetBounds(x, y + Px(49), w, Px(32));
        pnlLeft.SetBounds(x, y + top, left, Px(424));
        pnlRight.SetBounds(x + (stacked ? 0 : left + Px(22)), y + top + offset, right, height);
        Round(pnlLeft, 14);
        Round(pnlRight, 14);
        void Center(Control c, int pos, int width, int h) =>
            c.SetBounds((left - width) / 2, Px(pos), width, Px(h));
        Center(picAvatar, 54, Px(96), 96);
        camera.SetBounds(left / 2 + Px(18), Px(116), Px(30), Px(30));
        Round(camera, 15);
        Center(lblName, 154, left - Px(20), 36);
        Center(lblRole, 192, left - Px(20), 26);
        Center(lblStatus, 222, Px(186), 32);
        Round(lblStatus, 16);
        int tile = (left - Px(54)) / 2;
        lblEmployeeId.SetBounds(Px(22), Px(300), tile, Px(28));
        lblJoinDate.SetBounds(left - Px(22) - tile, Px(300), tile, Px(28));
        monthly.SetBounds(Px(25), Px(340), tile - Px(6), Px(34));
        tenure.SetBounds(left - Px(19) - tile, Px(340), tile - Px(6), Px(34));

        void Field(Label label, TextBox field, int sectionY, int index)
        {
            int start = pad + (!single && index == 1 ? col + Px(22) : 0);
            int pos = sectionY + Px(54) + row * (single ? index : index / 2);
            int width = index == 2 ? inner : col;
            label.SetBounds(start, pos, width, Px(26));
            var box = boxes[field];
            box.SetBounds(start, pos + Px(26), width, Px(44));
            field.SetBounds(Px(14), (box.Height - field.PreferredHeight) / 2,
                width - Px(field.ReadOnly ? 54 : 28), field.PreferredHeight);
            box.Invalidate();
        }
        Field(lblFullNameLabel, txtFullName, 0, 0);
        Field(lblPhoneLabel, txtPhone, 0, 1);
        Field(lblEmailLabel, txtEmail, 0, 2);
        Field(lblUsernameLabel, txtUsername, workTop, 0);
        Field(lblRoleLabel, txtRole, workTop, 1);
        Field(lblShiftLabel, txtShift, workTop, 2);
        lblShiftNote.SetBounds(pad, boxes[txtShift].Bottom + Px(6), inner, Px(single ? 48 : 26));
        btnChangePassword.SetBounds(single ? pad : right - pad - Px(162), securityTop + Px(single ? 116 : 54), Px(162), Px(42));
        int buttons = height - Px(61);
        btnSave.SetBounds(right - pad - Px(136), buttons, Px(136), Px(42));
        btnCancel.SetBounds(btnSave.Left - Px(106), buttons, Px(94), Px(42));
        lblMessage.SetBounds(pad, footerTop + Px(5), single ? inner : btnCancel.Left - pad - Px(8), Px(single ? 56 : 70));
        pnlLeft.Invalidate(true);
        pnlRight.Invalidate();
        page.AutoScrollMinSize = new Size(Px(340), top + offset + height + Px(16));
        page.ResumeLayout(false);
        page.PerformLayout();
    }

    private static void DrawBox(Graphics g, Rectangle bounds, Color fill, Color border, int radius)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = UIHelper.GetRoundedPath(bounds, radius);
        using var brush = new SolidBrush(fill);
        using var pen = new Pen(border);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);
    }

    private static void Write(Graphics g, string text, Font font, Rectangle rect, bool center = false, Color? color = null) =>
        TextRenderer.DrawText(g, text, font, rect, color ?? UIHelper.TextMuted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
            (center ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left));

    private void PaintSummary(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        int w = pnlLeft.Width;
        var banner = new Rectangle(0, 0, w, Px(102));
        using var gradient = new LinearGradientBrush(banner, Color.FromArgb(143, 106, 76), UIHelper.PrimaryDown, 25f);
        g.FillRectangle(gradient, banner);
        using var pen = new Pen(UIHelper.BorderColor);
        g.DrawLine(pen, Px(22), Px(268), w - Px(22), Px(268));
        void Stat(Label label, string caption, string description)
        {
            Write(g, caption, body, new Rectangle(label.Left, Px(276), label.Width, Px(24)), true);
            DrawBox(g, new Rectangle(label.Left, Px(334), label.Width, Px(70)), UIHelper.BgMain, UIHelper.BgMain, Px(10));
            Write(g, description, UIHelper.FontRegular, new Rectangle(label.Left, Px(374), label.Width, Px(24)), true);
        }
        Stat(lblEmployeeId, "Mã NV", "Ca tháng này");
        Stat(lblJoinDate, "Ngày vào", "Thâm niên");
        g.DrawRoundedRectangle(pen, new Rectangle(0, 0, w - 1, pnlLeft.Height - 1), new Size(Px(14), Px(14)));
    }

    private void PaintDetails(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        int w = pnlRight.Width, pad = Px(26);
        using var pen = new Pen(UIHelper.BorderColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.DrawRoundedRectangle(pen, new Rectangle(0, 0, w - 1, pnlRight.Height - 1), new Size(Px(14), Px(14)));
        foreach (int line in new[] { workTop, securityTop, footerTop })
            g.DrawLine(pen, 0, line, w, line);
        void Section(int start, string text) =>
            Write(g, text, UIHelper.FontBold, new Rectangle(pad, start + Px(16), w - 2 * pad, Px(28)));
        Section(0, "THÔNG TIN LIÊN HỆ");
        Section(workTop, "THÔNG TIN CÔNG VIỆC · CHỈ ĐỌC");
        Section(securityTop, "BẢO MẬT");
        int available = btnChangePassword.Left == pad ? w - 2 * pad : btnChangePassword.Left - pad - Px(10);
        Write(g, "Mật khẩu", bold, new Rectangle(pad, securityTop + Px(48), available, Px(26)), false, UIHelper.TextMain);
        TextRenderer.DrawText(g, "Nên đổi định kỳ để bảo vệ tài khoản.", UIHelper.FontRegular,
            new Rectangle(pad, securityTop + Px(76), available, Px(40)), UIHelper.TextMuted,
            TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
    }

    private void PaintAvatar(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = picAvatar.ClientRectangle;
        rect.Inflate(-1, -1);
        g.FillEllipse(Brushes.White, rect);
        rect.Inflate(-Px(4), -Px(4));
        if (avatar != null)
        {
            using var texture = new TextureBrush(avatar);
            texture.TranslateTransform(rect.X, rect.Y);
            texture.ScaleTransform((float)rect.Width / avatar.Width, (float)rect.Height / avatar.Height);
            g.FillEllipse(texture, rect);
            return;
        }
        using var brush = new SolidBrush(UIHelper.PrimaryCoffee);
        g.FillEllipse(brush, rect);
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string initials = parts.Length switch
        {
            0 => "?",
            1 => parts[0][..1],
            _ => parts[0][..1] + parts[^1][..1]
        };
        Write(g, initials.ToUpperInvariant(), initialsFont, rect, true, Color.White);
    }

    private string AvatarPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DoAnLapTrinhTrucQuan", "Avatars", $"{_employeeId}.png");

    private void LoadAvatar()
    {
        avatar?.Dispose();
        avatar = null;
        if (File.Exists(AvatarPath))
        {
            try
            {
                using var source = Image.FromFile(AvatarPath);
                avatar = new Bitmap(source);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
            {
                ShowMessage("Không đọc được ảnh đại diện. Hãy chọn ảnh khác.", true);
            }
        }
        picAvatar.Invalidate();
    }

    private void ChooseAvatar(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Chọn ảnh đại diện", Filter = "Ảnh JPG, PNG|*.jpg;*.jpeg;*.png" };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
        try
        {
            using var source = Image.FromFile(dialog.FileName);
            int size = Math.Min(source.Width, source.Height);
            using var thumbnail = new Bitmap(320, 320);
            using (var g = Graphics.FromImage(thumbnail))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(source, new Rectangle(0, 0, 320, 320), (source.Width - size) / 2,
                    (source.Height - size) / 2, size, size, GraphicsUnit.Pixel);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(AvatarPath)!);
            thumbnail.Save(AvatarPath, System.Drawing.Imaging.ImageFormat.Png);
            LoadAvatar();
            ShowMessage("Đã lưu ảnh trên máy này.", false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
            or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
        {
            ShowMessage("Không thể lưu ảnh. Hãy thử ảnh JPG hoặc PNG khác.", true);
        }
    }
}
