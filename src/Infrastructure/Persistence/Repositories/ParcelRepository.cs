using Application.Common.Interfaces;
using Domain.Parcels;

namespace Infrastructure.Persistence.Repositories;

public class ParcelRepository : IParcelRepository
{
    private readonly List<Parcel> _parcels = [];

    public Task<IReadOnlyList<Parcel>> GetAll(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Parcel>>(_parcels.ToList());
    }

    public Task<Parcel?> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_parcels.FirstOrDefault(x => x.Id == id));
    }

    public Task<Parcel?> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken)
    {
        return Task.FromResult(_parcels.FirstOrDefault(x => x.TrackingNumber == trackingNumber));
    }

    public Task<Parcel> Add(Parcel parcel, CancellationToken cancellationToken)
    {
        _parcels.Add(parcel);
        return Task.FromResult(parcel);
    }

    public Task<Parcel> Update(Parcel parcel, CancellationToken cancellationToken)
    {
        return Task.FromResult(parcel);
    }

    public Task Delete(Parcel parcel, CancellationToken cancellationToken)
    {
        _parcels.Remove(parcel);
        return Task.CompletedTask;
    }
}
