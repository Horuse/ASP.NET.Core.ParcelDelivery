using Domain.Parcels;

namespace Application.Common.Interfaces;

public interface IParcelRepository
{
    Task<IReadOnlyList<Parcel>> GetAll(CancellationToken cancellationToken);

    Task<Parcel?> GetById(Guid id, CancellationToken cancellationToken);
    Task<Parcel?> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken);
    Task<Parcel> Add(Parcel parcel, CancellationToken cancellationToken);
    Task<Parcel> Update(Parcel parcel, CancellationToken cancellationToken);
    Task Delete(Parcel parcel, CancellationToken cancellationToken);
}