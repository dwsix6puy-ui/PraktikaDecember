namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.Write("Введите целое число: ");
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return null;
        return input.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);
        var input = Console.ReadLine()?.Trim().ToLower();
        return input == "y" || input == "yes" || input == "да" || input == "д";
    }
}