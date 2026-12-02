using Application.Common.Models;
using Domain.Parcels;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IParcelQueries
{
    Task<PagedResult<Parcel>> GetPage(ParcelsFilter filter, CancellationToken cancellationToken);
    Task<Option<Parcel>> GetById(ParcelId id, CancellationToken cancellationToken);
    Task<Option<Parcel>> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken);
}
