using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Parcels;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ParcelPhotoRepository(ApplicationDbContext context) : IParcelPhotoRepository, IParcelPhotoQueries
{
    public async Task<IReadOnlyList<ParcelPhoto>> GetByParcelId(
        ParcelId parcelId, CancellationToken cancellationToken)
    {
        return await context.ParcelPhotos
            .AsNoTracking()
            .Where(x => x.ParcelId == parcelId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ParcelPhoto> Add(ParcelPhoto photo, CancellationToken cancellationToken)
    {
        await context.ParcelPhotos.AddAsync(photo, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return photo;
    }
}
