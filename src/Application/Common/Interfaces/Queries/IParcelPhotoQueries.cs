using Domain.Parcels;

namespace Application.Common.Interfaces.Queries;

public interface IParcelPhotoQueries
{
    Task<IReadOnlyList<ParcelPhoto>> GetByParcelId(ParcelId parcelId, CancellationToken cancellationToken);
}
