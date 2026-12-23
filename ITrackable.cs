namespace SmartDelivery;

public interface ITrackable
{
    string GetTrackingStatus();
    void UpdateTrackingStatus(string newStatus);
}
