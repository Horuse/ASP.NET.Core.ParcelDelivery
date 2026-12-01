using Domain.Branches;

namespace Domain.Parcels;

public class Parcel
{
    private readonly List<ParcelBranch> _route = [];
    private readonly List<ParcelPhoto> _photos = [];

    public ParcelId Id { get; private set; }
    public string TrackingNumber { get; private set; }
    public string Description { get; private set; }
    public string RecipientName { get; private set; }
    public decimal Weight { get; private set; }
    public ParcelStatus Status { get; private set; }
    public DateTime? ShippedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public ParcelDimensions Dimensions { get; private set; } = ParcelDimensions.Empty();

    public IReadOnlyCollection<ParcelBranch> Route => _route;
    public IReadOnlyCollection<ParcelPhoto> Photos => _photos;

    private Parcel(
        ParcelId id, string trackingNumber, string description, string recipientName, decimal weight,
        ParcelStatus status, DateTime? shippedAt, DateTime createdAt, DateTime? updatedAt
    )
    {
        (Id, TrackingNumber, Description, RecipientName, Weight, Status, ShippedAt, CreatedAt, UpdatedAt) =
            (id, trackingNumber, description, recipientName, weight, status, shippedAt, createdAt, updatedAt);
    }

    public static Parcel New(
        ParcelId id, string trackingNumber, string description, string recipientName, decimal weight,
        ParcelDimensions dimensions, IReadOnlyList<BranchId> route
    )
    {
        var parcel = new Parcel(id, trackingNumber, description, recipientName, weight, ParcelStatus.Created, null,
            DateTime.UtcNow, null)
        {
            Dimensions = dimensions
        };
        parcel.SyncRoute(route);

        return parcel;
    }

    public void UpdateDetails(
        string trackingNumber, string description, string recipientName, decimal weight, ParcelStatus status,
        DateTime? shippedAt, ParcelDimensions dimensions, IReadOnlyList<BranchId> route
    )
    {
        (TrackingNumber, Description, RecipientName, Weight, Status, ShippedAt, Dimensions) =
            (trackingNumber, description, recipientName, weight, status, shippedAt, dimensions);
        SyncRoute(route);
        UpdatedAt = DateTime.UtcNow;
    }

    private void SyncRoute(IReadOnlyList<BranchId> route)
    {
        _route.RemoveAll(x => !route.Contains(x.BranchId));

        for (var index = 0; index < route.Count; index++)
        {
            var stopOrder = index + 1;
            var existing = _route.FirstOrDefault(x => x.BranchId == route[index]);

            if (existing is null)
                _route.Add(ParcelBranch.New(Id, route[index], stopOrder));
            else
                existing.ChangeStopOrder(stopOrder);
        }
    }
}
