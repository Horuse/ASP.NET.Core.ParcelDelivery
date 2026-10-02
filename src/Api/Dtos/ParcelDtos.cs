using System.ComponentModel.DataAnnotations;
using Domain.Parcels;

namespace Api.Dtos;

public record ParcelDto(
    Guid Id, string TrackingNumber, string RecipientName, decimal Weight, ParcelStatus Status,
    DateTime? ShippedAt, DateTime CreatedAt)
{
    public static ParcelDto FromDomainModel(Parcel parcel)
        => new(parcel.Id, parcel.TrackingNumber, parcel.RecipientName, parcel.Weight, parcel.Status,
            parcel.ShippedAt, parcel.CreatedAt);
}

public record CreateParcelDto(
    [Required, MaxLength(255)] string RecipientName,
    [Range(0.01, 1000)] decimal Weight);

public record UpdateParcelDto(
    [Required, MaxLength(255)] string RecipientName,
    [Range(0.01, 1000)] decimal Weight,
    ParcelStatus Status,
    DateTime? ShippedAt);
