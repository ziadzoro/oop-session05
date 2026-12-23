namespace SmartDelivery;

public class InternationalShipment : Shipment
{
    public InternationalShipment(string trackingCode, decimal weight, DeliveryAddress address, string status)
        : base(trackingCode, weight, address, status)
    {
    }

    public override string ShipmentType => "International";
    public override decimal EstimatedCost => 200m + Weight * 20m;
}
