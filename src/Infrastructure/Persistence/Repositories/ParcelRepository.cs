using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using Domain.Parcels;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ParcelRepository(ApplicationDbContext context) : IParcelRepository, IParcelQueries
{
    public async Task<PagedResult<Parcel>> GetPage(ParcelsFilter filter, CancellationToken cancellationToken)
    {
        var query = context.Parcels.AsNoTracking();

        if (filter.Status is not null)
            query = query.Where(x => x.Status == filter.Status);

        if (filter.BranchId is not null)
            query = query.Where(x => x.Route.Any(r => r.BranchId == filter.BranchId));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(x => x.Route)
            .ThenInclude(x => x.Branch)
            .Include(x => x.Photos)
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PagedResult<Parcel>(items, filter.Page, filter.PageSize, totalCount);
    }

    async Task<Option<Parcel>> IParcelQueries.GetById(ParcelId id, CancellationToken cancellationToken)
    {
        var entity = await WithRoute(context.Parcels.AsNoTracking())
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Parcel>.None;
    }

    async Task<Option<Parcel>> IParcelQueries.GetByTrackingNumber(
        string trackingNumber, CancellationToken cancellationToken)
    {
        var entity = await WithRoute(context.Parcels.AsNoTracking())
            .FirstOrDefaultAsync(x => x.TrackingNumber == trackingNumber, cancellationToken);

        return entity ?? Option<Parcel>.None;
    }

    public async Task<Option<Parcel>> GetById(ParcelId id, CancellationToken cancellationToken)
    {
        var entity = await WithRoute(context.Parcels)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Parcel>.None;
    }

    public async Task<Option<Parcel>> GetByTrackingNumber(string trackingNumber, CancellationToken cancellationToken)
    {
        var entity = await context.Parcels
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TrackingNumber == trackingNumber, cancellationToken);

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
        await context.SaveChangesAsync(cancellationToken);

        return parcel;
    }

    public async Task Delete(Parcel parcel, CancellationToken cancellationToken)
    {
        context.Parcels.Remove(parcel);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Parcel> WithRoute(IQueryable<Parcel> query)
    {
        return query
            .Include(x => x.Route)
            .ThenInclude(x => x.Branch)
            .Include(x => x.Photos)
            .AsSplitQuery();
    }
}
