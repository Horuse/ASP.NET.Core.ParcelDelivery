using Domain.Parcels;

namespace Application.Parcels.Commands;

public record ParcelDimensionsInput(decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, decimal? DeclaredValue)
{
    public ParcelDimensions ToDomainModel() => ParcelDimensions.New(LengthCm, WidthCm, HeightCm, DeclaredValue);
}
