namespace Domain.Parcels;

public class ParcelDimensions
{
    public decimal? LengthCm { get; private set; }
    public decimal? WidthCm { get; private set; }
    public decimal? HeightCm { get; private set; }
    public decimal? DeclaredValue { get; private set; }

    private ParcelDimensions(decimal? lengthCm, decimal? widthCm, decimal? heightCm, decimal? declaredValue)
    {
        (LengthCm, WidthCm, HeightCm, DeclaredValue) = (lengthCm, widthCm, heightCm, declaredValue);
    }

    public static ParcelDimensions New(decimal? lengthCm, decimal? widthCm, decimal? heightCm, decimal? declaredValue)
    {
        return new ParcelDimensions(lengthCm, widthCm, heightCm, declaredValue);
    }

    public static ParcelDimensions Empty() => new(null, null, null, null);
}
