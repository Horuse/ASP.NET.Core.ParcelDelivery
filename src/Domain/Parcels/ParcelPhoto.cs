namespace Domain.Parcels;

public class ParcelPhoto
{
    public ParcelPhotoId Id { get; private set; }
    public ParcelId ParcelId { get; private set; }
    public string OriginalName { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private ParcelPhoto(ParcelPhotoId id, ParcelId parcelId, string originalName, DateTime createdAt)
    {
        (Id, ParcelId, OriginalName, CreatedAt) = (id, parcelId, originalName, createdAt);
    }

    public static ParcelPhoto New(ParcelPhotoId id, ParcelId parcelId, string originalName)
    {
        return new ParcelPhoto(id, parcelId, originalName, DateTime.UtcNow);
    }

    public string GetStoragePath() => $"{ParcelId}/{Id}{Path.GetExtension(OriginalName)}";
}
