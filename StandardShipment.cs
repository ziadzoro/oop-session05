namespace SmartDelivery;

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, decimal weight, DeliveryAddress address, string status)
        : base(trackingCode, weight, address, status)
    {
    }

    public override string ShipmentType => "Standard";
    public override decimal EstimatedCost => 30m + Weight * 5m;
}
