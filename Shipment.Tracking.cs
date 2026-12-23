namespace SmartDelivery;

public abstract partial class Shipment : ITrackable
{
    private string trackingStatus;

    public string GetTrackingStatus() => trackingStatus;

    public void UpdateTrackingStatus(string newStatus)
    {
        if (trackingStatus == newStatus)
        {
            Console.WriteLine($"Tracking status is already: {newStatus}");
            return;
        }

        trackingStatus = newStatus;
        OnTrackingStatusChanged(newStatus);
    }

    partial void OnTrackingStatusChanged(string newStatus);
}
