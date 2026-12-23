namespace SmartDelivery;

public static class DeliveryUtilities
{
    public static void PrintSeparator() => Console.WriteLine(new string('=', 42));

    public static void PrintLine() => Console.WriteLine(new string('-', 42));

    public static void PrintSystemTitle() => PrintTitle("Smart Delivery Management System");

    public static void PrintTitle(string title)
    {
        Console.WriteLine();
        PrintSeparator();
        Console.WriteLine(title);
        PrintSeparator();
        Console.WriteLine();
    }
}
