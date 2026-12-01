namespace Domain.Parcels;

public record ParcelPhotoId(Guid Value)
{
    public static ParcelPhotoId Empty() => new(Guid.Empty);
    public static ParcelPhotoId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
