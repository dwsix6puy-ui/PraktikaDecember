using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine(new string('-', 40));
        Console.WriteLine(title.PadLeft(20 + title.Length / 2));
        Console.WriteLine(new string('-', 40));
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        string compName = employee.Company != null ? employee.Company.Name : "Удалена";
        Console.WriteLine($"   [Emp.ID: {employee.Id}] {employee.Name} -> Компания:[{compName}]");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine(new string('-', 40));
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ResetColor();
    }
}