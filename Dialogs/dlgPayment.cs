using DoAnLapTrinhTrucQuan.BLL;
using DoAnLapTrinhTrucQuan.Helpers;
using System.Globalization;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.Dialogs;

public partial class dlgPayment : Form
{
    private decimal _due;
    private Button _method;

    public dlgPayment()
    {
        InitializeComponent();
        _method = btnCash;
        dgvBill.Columns.Add("colProduct", "Tên món");
        dgvBill.Columns.Add("colQuantity", "SL");
        dgvBill.Columns.Add("colPrice", "Đơn giá");
        dgvBill.Columns.Add("colAmount", "Thành tiền");
        dgvBill.Columns[0].FillWeight = 170;
        dgvBill.Columns[1].FillWeight = 42;
        SalesStyle.Page(this, lblHeading, "Thanh toán");
        SalesStyle.Card(tlpBill);
        SalesStyle.Card(tlpTender);
        txtTender.BorderStyle = BorderStyle.None;
        SalesStyle.Card(txtTender, 4);
        SalesStyle.Grid(dgvBill, 1, 2, 3);
        tlpBill.BackColor = Color.White;
        SalesStyle.Summary(lblDue);
        lblDue.Font = UIHelper.FontTitleMedium;
        SalesStyle.ActionButton(btnConfirm, true);
        SalesStyle.ActionButton(btnCancel);
        foreach (RoundedButton key in tlpKeypad.Controls)
        {
            SalesStyle.ActionButton(key);
            key.Font = UIHelper.FontTitleMedium;
        }
        foreach (RoundedButton amount in tlpAmounts.Controls)
            SalesStyle.ActionButton(amount);
        foreach (RoundedButton method in tlpMethods.Controls)
            method.Click += (_, _) => SelectMethod(method);
        foreach (RoundedButton key in tlpKeypad.Controls)
            key.Click += (_, _) => EnterAmount(key);
        btnExact.Click += (_, _) => SetAmount(_due);
        btnTwoHundred.Click += (_, _) => SetAmount(200000);
        btnThreeHundred.Click += (_, _) => SetAmount(300000);
        btnFiveHundred.Click += (_, _) => SetAmount(500000);
        txtTender.TextChanged += (_, _) => UpdateChange();
        chkReceived.CheckedChanged += (_, _) => UpdateChange();
        btnConfirm.Click += (_, _) => { if (btnConfirm.Enabled) DialogResult = DialogResult.OK; };
    }

    internal dlgPayment(string tableName, Order order) : this()
    {
        _due = order.Total;
        lblTable.Text = tableName;
        lblOrder.Text = $"{order.Code}    ·    Giờ vào {order.OpenedAt}";
        foreach (var line in order.Lines)
            dgvBill.Rows.Add(line.Name, line.Quantity, Invoice.Money(line.UnitPrice), Invoice.Money(line.Amount));
        lblDue.Text = $"Tiền hàng   {Invoice.Money(order.Subtotal)}    ·    Giảm   {Invoice.Money(order.Discount)}\nKhách phải trả     {Invoice.Money(_due)}";
        SelectMethod(btnCash);
    }

    internal bool PrintReceipt => chkPrintReceipt.Checked;
    internal string PaymentMethod => _method.Text;
    internal decimal Received => _method == btnCash ? ReadAmount() : _due;
    internal decimal ChangeAmount => PaymentBLL.CalculateChange(_due, Math.Max(0, Received));
    private void SetAmount(decimal amount) => txtTender.Text = amount.ToString("0", CultureInfo.InvariantCulture);

    private decimal ReadAmount() =>
        decimal.TryParse(txtTender.Text, NumberStyles.None, CultureInfo.InvariantCulture, out decimal value) ? value : -1;

    private void SelectMethod(Button method)
    {
        _method = method;
        bool cash = method == btnCash;
        foreach (RoundedButton button in tlpMethods.Controls)
            SalesStyle.ActionButton(button, button == method);
        txtTender.Enabled = tlpAmounts.Enabled = tlpKeypad.Enabled = cash;
        chkReceived.Visible = !cash;
        chkReceived.Checked = false;
        lblTender.Text = cash ? "Tiền khách đưa (đ)" : "Số tiền cần xác nhận (đ)";
        SetAmount(cash ? 0 : _due);
        UpdateChange();
    }

    private void EnterAmount(Button key)
    {
        var digits = txtTender.Text;
        if (key == btnBackspace)
            txtTender.Text = digits.Length > 1 ? digits[..^1] : "0";
        else if (digits.TrimStart('0').Length + key.Text.Length <= txtTender.MaxLength)
            txtTender.Text = digits.TrimStart('0') + key.Text;
    }

    private void UpdateChange()
    {
        decimal received = ReadAmount();
        bool cash = _method == btnCash;
        btnConfirm.Enabled = _due > 0 && (cash ? received >= _due : chkReceived.Checked);
        lblChange.BackColor = btnConfirm.Enabled ? UIHelper.BadgeGreenBg : UIHelper.HeaderBg;
        lblChange.Text = !cash ? $"Thanh toán qua {_method.Text}: {Invoice.Money(_due)}"
            : received < 0 ? "Nhập số tiền bằng chữ số."
            : received < _due ? $"Còn thiếu     {Invoice.Money(_due - received)}"
            : $"Tiền thừa trả khách     {Invoice.Money(ChangeAmount)}";
    }
}
