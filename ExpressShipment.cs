namespace SmartDelivery;

public class ExpressShipment : Shipment
{
    public ExpressShipment(string trackingCode, decimal weight, DeliveryAddress address, string status)
        : base(trackingCode, weight, address, status)
    {
    }

    public override string ShipmentType => "Express";
    public override decimal EstimatedCost => 60m + Weight * 8m;
}
