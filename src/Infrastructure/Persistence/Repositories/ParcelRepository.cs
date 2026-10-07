using Application.Common.Interfaces;
using Domain.Parcels;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ParcelRepository(ApplicationDbContext context) : IParcelRepository
{
    public async Task<IReadOnlyList<Parcel>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Parcels.ToListAsync(cancellationToken);
    }

    public async Task<Parcel?> GetById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Parcels.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Parcel?> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken)
    {
        return await context.Parcels.FirstOrDefaultAsync(x => x.TrackingNumber == trackingNumber, cancellationToken);
    }

    public async Task<Parcel> Add(Parcel parcel, CancellationToken cancellationToken)
    {
        await context.Parcels.AddAsync(parcel, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return parcel;
    }

    public async Task<Parcel> Update(Parcel parcel, CancellationToken cancellationToken)
    {
        context.Parcels.Update(parcel);
        await context.SaveChangesAsync(cancellationToken);

        return parcel;
    }

    public async Task Delete(Parcel parcel, CancellationToken cancellationToken)
    {
        context.Parcels.Remove(parcel);
        await context.SaveChangesAsync(cancellationToken);
    }
}
