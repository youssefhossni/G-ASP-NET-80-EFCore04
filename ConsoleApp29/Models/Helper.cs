using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp29.Helpers;



public static class ConsoleHelper
{
    public static string ReadRequiredString(string label, int maxLength = 100)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Error("This field is required. Please try again.");
                continue;
            }
            if (input.Length > maxLength)
            {
                Error($"Maximum length is {maxLength} characters.");
                continue;
            }
            return input;
        }
    }
    public static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Error("Please enter a valid number.");
        }
    }
    public static DateTime ReadDate(string label)
    {
        while (true)
        {
            Console.Write($"{label} (yyyy-MM-dd): ");
            if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                if (date > DateTime.Today)
                {
                    Error("Date cannot be in the future.");
                    continue;
                }
                return date;
            }
            Error("Invalid date. Use the format yyyy-MM-dd, e.g. 2000-01-25.");
        }
    }

    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();

        while (true)
        {
            Console.WriteLine($"{title}:");
            foreach (var v in values)
                Console.WriteLine($"    {Convert.ToInt32(v)}) {v}");

            Console.Write("  Choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) &&
                values.Any(v => Convert.ToInt32(v) == choice))
            {
                return values.First(v => Convert.ToInt32(v) == choice);
            }
            Error("Invalid choice. Please pick one of the listed numbers.");
        }
    }

    public static void Success(string message) => Write(message, ConsoleColor.Green);
    public static void Error(string message) => Write(message, ConsoleColor.Red);
    public static void Info(string message) => Write(message, ConsoleColor.Cyan);

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    private static void Write(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}