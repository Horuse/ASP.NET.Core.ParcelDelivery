using Application.Parcels.Services.Abstract;

namespace Application.Parcels.Services.Implementation;

public class TrackingNumberGenerator : ITrackingNumberGenerator
{
    public string Generate()
    {
        return Random.Shared.NextInt64(
            10_000_000_000_000,
            100_000_000_000_000
        ).ToString();
    }
}