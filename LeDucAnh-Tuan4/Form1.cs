using System.ComponentModel;

namespace MyWinFormsApp;

public partial class Form1 : Form
{
    private readonly BindingList<Employee> employees = new()
    {
        new Employee("NV001", "Nguyễn Thị Thu Hiền", 8_500_000m)
    };

    public Form1()
    {
        InitializeComponent();
        employeeSource.DataSource = employees;
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        ShowEmployeeForm(null);
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        if (employeeGrid.CurrentRow?.DataBoundItem is Employee employee)
        {
            ShowEmployeeForm(employee);
        }
    }

    private void ShowEmployeeForm(Employee? employee)
    {
        using var dialog = new EmployeeForm(employee, code => employees.Any(item =>
            !ReferenceEquals(item, employee) &&
            string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase)));

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is not Employee result)
        {
            return;
        }

        if (employee is null)
        {
            employees.Add(result);
            employeeSource.Position = employees.Count - 1;
        }
        else
        {
            employees[employees.IndexOf(employee)] = result;
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (employeeGrid.CurrentRow?.DataBoundItem is not Employee employee)
        {
            return;
        }

        var answer = MessageBox.Show(this,
            "Ban co muon xoa nhan vien dang chon khong?",
            "Xoa nhan vien", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (answer == DialogResult.Yes)
        {
            employees.Remove(employee);
        }
    }

    private void EmployeeGrid_CurrentCellChanged(object? sender, EventArgs e)
    {
        bool hasEmployee = employeeGrid.CurrentRow?.DataBoundItem is Employee;
        editButton.Enabled = hasEmployee;
        deleteButton.Enabled = hasEmployee;
    }

    private void CloseButton_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
