namespace SmartDelivery;

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment) =>
        $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight:0.##} KG | {shipment.GetTrackingStatus()}";

    public static bool IsDelivered(this Shipment shipment) =>
        shipment.GetTrackingStatus() == "Delivered";
}
