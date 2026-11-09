using Domain.Parcels;

namespace Api.Dtos;

public record ParcelDto(
    Guid Id, string TrackingNumber, string RecipientName, decimal Weight, ParcelStatus Status,
    DateTime? ShippedAt, DateTime CreatedAt)
{
    public static ParcelDto FromDomainModel(Parcel parcel)
        => new(parcel.Id.Value, parcel.TrackingNumber, parcel.RecipientName, parcel.Weight, parcel.Status,
            parcel.ShippedAt, parcel.CreatedAt);
}

public record CreateParcelDto(string TrackingNumber, string RecipientName, decimal Weight);

public record UpdateParcelDto(
    string TrackingNumber, string RecipientName, decimal Weight, ParcelStatus Status, DateTime? ShippedAt);
