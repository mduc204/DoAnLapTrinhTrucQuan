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
            tbManv.Text = employeeCode;
            dateTimePicker1.Value = DateTime.Today;

            button1.Click += (_, _) => SaveEmployee();
            btnHuy.Click += (_, _) => CancelEmployee();
            AcceptButton = button1;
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
