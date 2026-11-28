namespace Lab3_3.PL.Menus;

/// <summary>Допоміжні методи введення/виведення. Перевірку змісту даних виконує BLL.</summary>
internal static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static string ReadOptional(string prompt)
    {
        string value = ReadString(prompt);
        return value.Length == 0 ? null : value;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadString(prompt), out int value))
                return value;

            WriteColored("Потрібно ввести ціле число.", ConsoleColor.Yellow);
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            string answer = ReadString(prompt).ToLowerInvariant();
            if (answer is "y" or "т") return true;
            if (answer is "n" or "н") return false;

            WriteColored("Введіть y або n.", ConsoleColor.Yellow);
        }
    }

    public static void WriteColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
