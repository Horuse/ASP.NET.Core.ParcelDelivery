using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Branches;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class BranchRepository(ApplicationDbContext context) : IBranchRepository, IBranchQueries
{
    public async Task<IReadOnlyList<Branch>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Branches
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Branch>> GetById(BranchId id, CancellationToken cancellationToken)
    {
        var entity = await context.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Branch>.None;
    }

    public async Task<Option<Branch>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity ?? Option<Branch>.None;
    }

    public async Task<IReadOnlyList<Branch>> GetByIds(
        IReadOnlyCollection<BranchId> ids, CancellationToken cancellationToken)
    {
        return await context.Branches
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsUsedInRoutes(BranchId id, CancellationToken cancellationToken)
    {
        return await context.ParcelBranches.AnyAsync(x => x.BranchId == id, cancellationToken);
    }

    public async Task<Branch> Add(Branch branch, CancellationToken cancellationToken)
    {
        await context.Branches.AddAsync(branch, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return branch;
    }

    public async Task Delete(Branch branch, CancellationToken cancellationToken)
    {
        context.Branches.Remove(branch);
        await context.SaveChangesAsync(cancellationToken);
    }
}
