using Domain.Parcels;

namespace Application.Common.Interfaces.Repositories;

public interface IParcelPhotoRepository
{
    Task<ParcelPhoto> Add(ParcelPhoto photo, CancellationToken cancellationToken);
}
