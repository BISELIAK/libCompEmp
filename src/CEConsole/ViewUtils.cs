using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void ClearScreen()
    {
        Console.Clear();
    }

    public static void PrintHeader(string title)
    {
        Console.WriteLine("=======================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("=======================================");
        Console.WriteLine();
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("------------------------------------");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee, Company company)
    {
        Console.WriteLine($"  [Emp.ID: {employee.Id}] {employee.Name}  → Компания: [{company.Name}]");
    }

    public static void PrintError(string message)
    {
        Console.WriteLine($"Ошибка: {message}");
    }
}