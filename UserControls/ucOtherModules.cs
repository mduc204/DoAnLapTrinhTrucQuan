using System;
using System.Drawing;
using System.Windows.Forms;
using DoAnLapTrinhTrucQuan.Helpers;

namespace DoAnLapTrinhTrucQuan.UserControls
{
    /// <summary>
    /// Placeholder cho Module Quản lý Danh mục (đang để trống theo phân công nhóm)
    /// </summary>
    public class ucDanhMuc : UserControl
    {
        public ucDanhMuc()
        {
            BackColor = UIHelper.BgMain;
            Dock = DockStyle.Fill;
            Padding = new Padding(16, 12, 16, 12);
            var card = new RoundedPanel { Dock = DockStyle.Fill };
            card.Controls.Add(new Label
            {
                Text = "Chức năng quản lý danh mục đang được phát triển",
                Font = UIHelper.FontRegular,
                ForeColor = UIHelper.TextMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(card);
            Controls.Add(new Label
            {
                Text = "Danh mục món",
                Font = UIHelper.FontTitleLarge,
                ForeColor = UIHelper.TextMain,
                Dock = DockStyle.Top,
                Height = 56,
                TextAlign = ContentAlignment.MiddleLeft
            });
        }
    }
}
