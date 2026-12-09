namespace MyWinFormsApp;

internal sealed class Employee(string code, string name, decimal baseSalary)
{
    public string Code { get; } = code;
    public string Name { get; } = name;
    public decimal BaseSalary { get; } = baseSalary;
}
