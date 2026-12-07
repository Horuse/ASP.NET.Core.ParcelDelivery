using Domain.Branches;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IBranchRepository
{
    Task<Option<Branch>> GetById(BranchId id, CancellationToken cancellationToken);
    Task<Option<Branch>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Branch>> GetByIds(IReadOnlyCollection<BranchId> ids, CancellationToken cancellationToken);
    Task<bool> IsUsedInRoutes(BranchId id, CancellationToken cancellationToken);
    Task<Branch> Add(Branch branch, CancellationToken cancellationToken);
    Task Delete(Branch branch, CancellationToken cancellationToken);
}
