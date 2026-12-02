using Domain.Branches;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IBranchQueries
{
    Task<Option<Branch>> GetById(BranchId id, CancellationToken cancellationToken);
}
