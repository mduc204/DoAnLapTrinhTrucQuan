using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoAnLapTrinhTrucQuan
{
    public partial class A01Login : Form
    {
        /// <summary>Tên / email đăng nhập thành công, dùng bởi Program.cs</summary>
        public string LoggedInUsername { get; private set; } = string.Empty;

        public A01Login()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
            btnTogglePassword.Click += btnTogglePassword_Click;
            btnCloseError.Click += (_, _) => pnlError.Visible = false;
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            AcceptButton = btnLogin;

            pnlUsername.Resize += (_, _) => LayoutInputRow(pnlUsername, lblUsernameIcon, txtUsername, null);
            pnlPassword.Resize += (_, _) => LayoutInputRow(pnlPassword, lblPasswordIcon, txtPassword, btnTogglePassword);
            LayoutInputRow(pnlUsername, lblUsernameIcon, txtUsername, null);
            LayoutInputRow(pnlPassword, lblPasswordIcon, txtPassword, btnTogglePassword);

            workspace_Resize(this, EventArgs.Empty);
        }

        /// <summary>
        /// Xếp icon - textbox - (nút phụ) theo hàng ngang trong panel nhập liệu,
        /// đảm bảo icon và nút không bao giờ đè lên textbox ở mọi mức DPI.
        /// </summary>
        private static void LayoutInputRow(Panel pnl, Label icon, TextBox txt, Button? trailing)
        {
            int h = pnl.ClientSize.Height;
            int pad = Math.Max(4, h / 8);

            icon.AutoSize = false;
            icon.TextAlign = ContentAlignment.MiddleCenter;
            icon.Size = new Size(h, h);
            icon.Location = new Point(0, 0);

            int right = pnl.ClientSize.Width - pad;
            if (trailing != null)
            {
                trailing.Size = new Size(h - 2 * pad, h - 2 * pad);
                trailing.Location = new Point(pnl.ClientSize.Width - trailing.Width - pad, pad);
                right = trailing.Left - pad;
            }

            txt.Left = icon.Right + pad;
            txt.Width = Math.Max(20, right - txt.Left);
            txt.Top = Math.Max(0, (h - txt.Height) / 2);
        }

        private void workspace_Resize(object? sender, EventArgs e)
        {
            card.Location = new Point(
                Math.Max(0, (workspace.Width - card.Width) / 2),
                Math.Max(0, (workspace.Height - card.Height) / 2));
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            const string demoUsername = "an.tran";
            const string demoPassword = "Cafe@123";

            if (string.Equals(txtUsername.Text.Trim(), demoUsername, StringComparison.OrdinalIgnoreCase) &&
                txtPassword.Text == demoPassword)
            {
                LoggedInUsername = "Trần Văn An";
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            lblErrorMsg.Text = "Tên đăng nhập hoặc mật khẩu không chính xác.";
            pnlError.Visible = true;
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void btnTogglePassword_Click(object? sender, EventArgs e)
        {
            txtPassword.PasswordChar = txtPassword.PasswordChar == '\0' ? '•' : '\0';
        }

        private void lnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using var dialog = new A02ForgotPassword();
            dialog.ShowDialog(this);
        }
    }
}
