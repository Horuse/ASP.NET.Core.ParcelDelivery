namespace Domain.Parcels;

public class Parcel
{
    public Guid Id { get; }
    public string TrackingNumber { get; private set; }
    public string RecipientName { get; private set; }
    public decimal Weight { get; private set; }
    public ParcelStatus Status { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime CreatedAt { get; }

    private Parcel(
        Guid id, string trackingNumber, string recipientName, decimal weight, ParcelStatus status,
        DateTime? shippedAt, DateTime createdAt
    )
    {
        (Id, TrackingNumber, RecipientName, Weight, Status, ShippedAt, CreatedAt) = (id, trackingNumber, recipientName,
            weight, status, shippedAt, createdAt);
    }

    public static Parcel New(Guid id, string trackingNumber, string recipientName, decimal weight)
    {
        return new Parcel(id, trackingNumber, recipientName, weight, ParcelStatus.Created, null, DateTime.UtcNow);
    }

    public void UpdateDetails(string recipientName, decimal weight, ParcelStatus status, DateTime? shippedAt)
    {
        (RecipientName, Weight, Status, ShippedAt) = (recipientName, weight, status, shippedAt);
    }
}