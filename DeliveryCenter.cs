namespace SmartDelivery;

public class DeliveryCenter
{
    private readonly List<Shipment> shipments = new();

    public int Count => shipments.Count;

    public Shipment this[int index] => shipments[index];

    public Shipment? this[string trackingCode] =>
        shipments.Find(s => s.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase));

    public void AddShipment(Shipment shipment) => shipments.Add(shipment);

    public void PrintAll()
    {
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
            DeliveryUtilities.PrintLine();
        }
    }
}
