using Application.Common.Interfaces.Repositories;
using Domain.Parcels;

namespace Infrastructure.Persistence.Repositories;

public class ParcelPhotoRepository(ApplicationDbContext context) : IParcelPhotoRepository
{
    public async Task<ParcelPhoto> Add(ParcelPhoto photo, CancellationToken cancellationToken)
    {
        await context.ParcelPhotos.AddAsync(photo, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return photo;
    }
}
