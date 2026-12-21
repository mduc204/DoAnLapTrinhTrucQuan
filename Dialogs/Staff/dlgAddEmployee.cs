using DoAnLapTrinhTrucQuan.Helpers;
using System.Globalization;
using System.Net.Mail;

namespace DoAnLapTrinhTrucQuan.Forms
{
    public partial class dlgAddEmployee : Form
    {
        public NewEmployeeData? EmployeeData { get; private set; }

        public dlgAddEmployee()
            : this("NV015")
        {
        }

        public dlgAddEmployee(string employeeCode)
        {
            InitializeComponent();
            StyleDialog();
            tbManv.Text = employeeCode;
            dateTimePicker1.Value = DateTime.Today;

            btnSave.Click += (_, _) => SaveEmployee();
            btnHuy.Click += (_, _) => CancelEmployee();
            AcceptButton = btnSave;
            CancelButton = btnHuy;
        }

        private void SaveEmployee()
        {
            var name = tbHoten.Text.Trim();
            var phone = tbSDT.Text.Trim();
            var email = textBox1.Text.Trim();
            var role = cbVaitro.SelectedItem?.ToString() ?? string.Empty;
            var username = tbTendangnhap.Text.Trim();
            var password = tbMatkhau.Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)
                || string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Vui lòng nhập đầy đủ các trường bắt buộc.", "Thêm nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show(this, "Mật khẩu phải có ít nhất 6 ký tự.", "Thêm nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbMatkhau.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email) && !MailAddress.TryCreate(email, out _))
            {
                MessageBox.Show(this, "Email công việc chưa đúng định dạng.", "Thêm nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            EmployeeData = new NewEmployeeData(
                tbManv.Text,
                name,
                phone,
                dateTimePicker1.Value.Date,
                email,
                role,
                username,
                password);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelEmployee()
        {
            EmployeeData = null;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void StyleDialog()
        {
            BackColor = UIHelper.BgMain;
            Padding = new Padding(12);
            var card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, BorderRadius = 12, Padding = new Padding(2) };
            Controls.Add(card);
            card.Controls.AddRange(new Control[] { pnlBody, pnlHeader, pnlFooter });
            pnlHeader.BackColor = pnlBody.BackColor = pnlFooter.BackColor = Color.White;
            pnlHeader.Height = 68;
            lbTieude.ForeColor = UIHelper.TextMain;
            lbTieude.Location = new Point(20, 14);
            lbPhu.Location = new Point(21, 42);
            lbPhu.Font = UIHelper.FontRegular;
            lbPhu.ForeColor = UIHelper.TextMuted;
            label2.Text = "Số điện thoại (*)";
            foreach (var label in tlpForm.Controls.OfType<Label>())
            {
                label.Font = UIHelper.FontBold;
                label.ForeColor = UIHelper.TextMain;
            }
            foreach (Control field in new Control[] { tbManv, dateTimePicker1, tbHoten, tbSDT, textBox1, cbVaitro, tbTendangnhap, tbMatkhau })
                field.Font = UIHelper.FontRegular;
            tbManv.BackColor = UIHelper.BgMain;
            btnSave.Location = new Point(pnlFooter.Width - btnSave.Width - 24, 10);
            SalesStyle.DialogActions(lbTieude, btnHuy, btnSave);
            btnSave.Anchor = btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }
    }

    public sealed record NewEmployeeData(
        string Code,
        string Name,
        string Phone,
        DateTime HireDate,
        string Email,
        string Role,
        string Username,
        string Password);
}
