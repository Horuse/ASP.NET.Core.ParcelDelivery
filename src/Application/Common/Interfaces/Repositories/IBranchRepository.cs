using Domain.Branches;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IBranchRepository
{
    Task<Option<Branch>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Branch>> GetByIds(IReadOnlyCollection<BranchId> ids, CancellationToken cancellationToken);
    Task<Branch> Add(Branch branch, CancellationToken cancellationToken);
}
