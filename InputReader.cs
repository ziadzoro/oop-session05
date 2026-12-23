using System.Globalization;

namespace SmartDelivery;

public static class InputReader
{
    private static readonly string[] Statuses = { "Pending", "In Transit", "Out For Delivery", "Delivered" };

    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();

            if (input is null)
                Environment.Exit(1);

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("This value is required.");
        }
    }

    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            string input = ReadText(prompt);

            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value) && value > 0)
                return value;

            Console.WriteLine("Enter a number greater than 0.");
        }
    }

    public static int ReadChoice(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadText($"{prompt} ({min}-{max})"), out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine("Invalid choice.");
        }
    }

    public static string ReadStatus()
    {
        for (int i = 0; i < Statuses.Length; i++)
            Console.WriteLine($"  {i + 1}. {Statuses[i]}");

        return Statuses[ReadChoice("Choose status", 1, Statuses.Length) - 1];
    }

    public static string ReadTrackingCode(DeliveryCenter center)
    {
        while (true)
        {
            string code = ReadText("Tracking Code").ToUpperInvariant();

            if (center[code] is null)
                return code;

            Console.WriteLine("This tracking code already exists.");
        }
    }

    public static string ReadDifferentCity(string currentCity)
    {
        while (true)
        {
            string city = ReadText("Enter a new city for the copied shipment");

            if (!city.Equals(currentCity, StringComparison.OrdinalIgnoreCase))
                return city;

            Console.WriteLine($"Enter a city other than {currentCity}.");
        }
    }
}
