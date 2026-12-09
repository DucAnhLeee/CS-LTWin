using System.Globalization;

namespace MyWinFormsApp;

public partial class EmployeeForm : Form
{
    private readonly Func<string, bool>? isCodeInUse;

    internal Employee? Result { get; private set; }

    public EmployeeForm()
    {
        InitializeComponent();
    }

    internal EmployeeForm(Employee? employee, Func<string, bool> isCodeInUse) : this()
    {
        this.isCodeInUse = isCodeInUse;

        if (employee is not null)
        {
            codeTextBox.Text = employee.Code;
            nameTextBox.Text = employee.Name;
            salaryTextBox.Text = employee.BaseSalary.ToString("0", CultureInfo.InvariantCulture);
        }
    }

    private void ConfirmButton_Click(object? sender, EventArgs e)
    {
        string code = codeTextBox.Text.Trim();
        string name = nameTextBox.Text.Trim();

        if (code.Length == 0)
        {
            ShowValidationError(codeTextBox, "Vui long nhap ma so nhan vien.");
            return;
        }

        if (isCodeInUse?.Invoke(code) == true)
        {
            ShowValidationError(codeTextBox, "Ma so nhan vien da ton tai.");
            return;
        }

        if (name.Length == 0)
        {
            ShowValidationError(nameTextBox, "Vui long nhap ten nhan vien.");
            return;
        }

        if (!decimal.TryParse(salaryTextBox.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture,
                out decimal salary))
        {
            ShowValidationError(salaryTextBox, "Luong can ban phai la so nguyen khong am.");
            return;
        }

        Result = new Employee(code, name, salary);
        DialogResult = DialogResult.OK;
    }

    private void ShowValidationError(TextBox field, string message)
    {
        MessageBox.Show(this, message, "Du lieu chua hop le", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        field.Focus();
        field.SelectAll();
    }
}
