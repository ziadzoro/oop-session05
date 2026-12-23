namespace SmartDelivery;

public class DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }

    public DeliveryAddress(string city, string street)
    {
        City = city;
        Street = street;
    }

    public DeliveryAddress Copy() => new DeliveryAddress(City, Street);

    public override string ToString() => $"{Street}, {City}";
}
