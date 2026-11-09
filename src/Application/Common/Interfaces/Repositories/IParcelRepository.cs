using Domain.Parcels;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IParcelRepository
{
    Task<Option<Parcel>> GetById(ParcelId id, CancellationToken cancellationToken);
    Task<Option<Parcel>> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken);
    Task<Parcel> Add(Parcel parcel, CancellationToken cancellationToken);
    Task<Parcel> Update(Parcel parcel, CancellationToken cancellationToken);
    Task Delete(Parcel parcel, CancellationToken cancellationToken);
}
