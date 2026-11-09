using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Parcels;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ParcelRepository(ApplicationDbContext context) : IParcelRepository, IParcelQueries
{
    public async Task<IReadOnlyList<Parcel>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Parcels.ToListAsync(cancellationToken);
    }

    public async Task<Option<Parcel>> GetById(ParcelId id, CancellationToken cancellationToken)
    {
        var entity = await context.Parcels.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Parcel>.None;
    }

    public async Task<Option<Parcel>> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken)
    {
        var entity = await context.Parcels.FirstOrDefaultAsync(x => x.TrackingNumber == trackingNumber, cancellationToken);

        return entity ?? Option<Parcel>.None;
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