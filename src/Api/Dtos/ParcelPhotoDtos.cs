using Domain.Parcels;

namespace Api.Dtos;

public record ParcelPhotoDto(Guid Id, Guid ParcelId, string OriginalName, DateTime CreatedAt)
{
    public static ParcelPhotoDto FromDomainModel(ParcelPhoto photo)
        => new(photo.Id.Value, photo.ParcelId.Value, photo.OriginalName, photo.CreatedAt);
}
