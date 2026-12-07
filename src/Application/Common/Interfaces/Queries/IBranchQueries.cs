using Domain.Branches;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IBranchQueries
{
    Task<IReadOnlyList<Branch>> GetAll(CancellationToken cancellationToken);
    Task<Option<Branch>> GetById(BranchId id, CancellationToken cancellationToken);
}
