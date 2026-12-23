namespace SmartDelivery;

internal class Program
{
    static void Main()
    {
        DeliveryUtilities.PrintSystemTitle();

        Shipment.GetTotalShipmentsCreated();

        DeliveryCenter center = new();

        DeliveryUtilities.PrintTitle("Creating Shipments...");

        string[] types = { "Standard", "Express", "International" };

        foreach (string type in types)
        {
            Console.WriteLine($"Enter {type} Shipment data");
            string code = InputReader.ReadTrackingCode(center);
            decimal weight = InputReader.ReadPositiveDecimal("Weight (KG)");
            string city = InputReader.ReadText("City");
            string street = InputReader.ReadText("Street");
            string status = InputReader.ReadStatus();
            DeliveryAddress address = new(city, street);

            Shipment shipment = type switch
            {
                "Standard" => new StandardShipment(code, weight, address, status),
                "Express" => new ExpressShipment(code, weight, address, status),
                _ => new InternationalShipment(code, weight, address, status)
            };

            center.AddShipment(shipment);
            Console.WriteLine($"{type} Shipment Created");
            Console.WriteLine();
        }

        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintTitle("All Shipments");
        center.PrintAll();

        DeliveryUtilities.PrintTitle("Object Copying");

        Shipment original = center[0];
        Shipment assigned = original;

        Console.WriteLine($"Original Shipment : {original.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(original, assigned)}");

        Shipment copied = original.CopyShipment();
        Console.WriteLine($"Copied Shipment   : {copied.TrackingCode}");
        Console.WriteLine($"Same Object : {ReferenceEquals(original, copied)}");

        string originalCity = original.DeliveryAddress.City;
        string newCity = InputReader.ReadDifferentCity(originalCity);

        DemonstrateCopy("Shallow Copy", original, original.ShallowCopy(), newCity);

        original.DeliveryAddress.City = originalCity;

        DemonstrateCopy("Deep Copy", original, original.DeepCopy(), newCity);

        DeliveryUtilities.PrintTitle("Extension Methods");

        for (int i = 0; i < center.Count; i++)
            Console.WriteLine(center[i].GetSummary());

        Console.WriteLine();

        for (int i = 0; i < center.Count; i++)
            Console.WriteLine($"{center[i].TrackingCode} Is Delivered : {center[i].IsDelivered()}");

        DeliveryUtilities.PrintTitle("Tracking Status");
        UpdateStatus(center);

        DeliveryUtilities.PrintTitle("Static Utilities");
        DeliveryUtilities.PrintLine();
        Console.WriteLine("Delivery Center");
        DeliveryUtilities.PrintLine();
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintTitle("Partial Method");
        UpdateStatus(center);

        DeliveryUtilities.PrintTitle("Assignment Completed");
    }

    static void DemonstrateCopy(string title, Shipment original, Shipment copy, string newCity)
    {
        Console.WriteLine();
        DeliveryUtilities.PrintLine();
        Console.WriteLine(title);
        DeliveryUtilities.PrintLine();

        PrintAddresses(original, copy);

        Console.WriteLine();
        Console.WriteLine("Changing copied shipment address...");
        Console.WriteLine();
        copy.DeliveryAddress.City = newCity;

        PrintAddresses(original, copy);

        Console.WriteLine($"Same Shipment Object : {ReferenceEquals(original, copy)}");
        Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(original.DeliveryAddress, copy.DeliveryAddress)}");
    }

    static void PrintAddresses(Shipment original, Shipment copy)
    {
        Console.WriteLine($"Original Shipment Address : {original.DeliveryAddress.City}");
        Console.WriteLine($"Copied Shipment Address   : {copy.DeliveryAddress.City}");
    }

    static void UpdateStatus(DeliveryCenter center)
    {
        Shipment? shipment;

        while ((shipment = center[InputReader.ReadText("Enter tracking code to update")]) is null)
            Console.WriteLine("Shipment not found.");

        Console.WriteLine($"Current status: {shipment.GetTrackingStatus()}");
        shipment.UpdateTrackingStatus(InputReader.ReadStatus());
    }
}
