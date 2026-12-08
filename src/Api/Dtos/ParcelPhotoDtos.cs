using Domain.Parcels;

namespace Api.Dtos;

public record ParcelPhotoDto(Guid Id, Guid ParcelId, string OriginalName, string Url, DateTime CreatedAt)
{
    public static ParcelPhotoDto FromDomainModel(ParcelPhoto photo, string requestPath)
        => new(photo.Id.Value, photo.ParcelId.Value, photo.OriginalName,
            $"{requestPath.TrimEnd('/')}/{photo.GetStoragePath()}", photo.CreatedAt);
}
