namespace SmartDelivery;

public abstract partial class Shipment
{
    private static int TotalShipmentsCreated;

    public string TrackingCode { get; }
    public decimal Weight { get; }
    public DeliveryAddress DeliveryAddress { get; private set; }
    public abstract string ShipmentType { get; }
    public abstract decimal EstimatedCost { get; }

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    protected Shipment(string trackingCode, decimal weight, DeliveryAddress address, string status)
    {
        TrackingCode = trackingCode;
        Weight = weight;
        DeliveryAddress = address;
        trackingStatus = status;
        TotalShipmentsCreated++;
    }

    public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

    public Shipment CopyShipment() => DeepCopy();

    public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

    public Shipment DeepCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        copy.DeliveryAddress = DeliveryAddress.Copy();
        return copy;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code  : {TrackingCode}");
        Console.WriteLine($"Type           : {ShipmentType}");
        Console.WriteLine($"Weight         : {Weight:0.##} KG");
        Console.WriteLine($"Address        : {DeliveryAddress}");
        Console.WriteLine($"Status         : {GetTrackingStatus()}");
        Console.WriteLine($"Estimated Cost : {EstimatedCost:0.00} EGP");
    }

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}
