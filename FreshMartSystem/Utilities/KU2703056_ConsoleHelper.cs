namespace FreshMartSystem.Utilities;

/// <summary>
/// Reusable console input and output.
/// Every input method keeps asking until the user gives a valid value,
/// so the program never crashes on bad input.
/// </summary>
public static class KU2703056_ConsoleHelper
{
    // ---------- Output ----------

    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine("  " + title);
        Console.WriteLine("==================================================");
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("[OK] " + message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("[ERROR] " + message);
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PauseForKey()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
        Console.WriteLine();
    }

    // ---------- Input ----------

    /// <summary>
    /// Asks until the text passes the given check (for example a validator method).
    /// </summary>
    public static string ReadValidated(string prompt, Func<string, bool> isValid, string errorMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (isValid(input))
                return input;

            PrintError(errorMessage);
        }
    }

    /// <summary>Asks for a whole number inside a range (used for menu choices and quantities).</summary>
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
                return value;

            PrintError($"Please enter a whole number between {min} and {max}.");
        }
    }

    /// <summary>Asks for a price or amount greater than zero.</summary>
    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (decimal.TryParse(input, out decimal value) && value > 0)
                return value;

            PrintError("Please enter a number greater than zero.");
        }
    }

    /// <summary>Asks for a date in yyyy-MM-dd format.</summary>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (DateTime.TryParseExact(input, "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
                return date;

            PrintError("Please enter the date as yyyy-MM-dd (for example 2026-12-20).");
        }
    }

    /// <summary>Asks a yes/no question. Returns true for yes.</summary>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (y/n): ");
            string input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

            if (input == "y" || input == "yes") return true;
            if (input == "n" || input == "no") return false;

            PrintError("Please type y or n.");
        }
    }
}
