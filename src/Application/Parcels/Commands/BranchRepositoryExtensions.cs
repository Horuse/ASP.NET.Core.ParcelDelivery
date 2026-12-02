using Application.Common.Interfaces.Repositories;
using Application.Parcels.Exceptions;
using Domain.Branches;
using Domain.Parcels;
using LanguageExt;

namespace Application.Parcels.Commands;

internal static class BranchRepositoryExtensions
{
    public static async Task<Either<ParcelException, IReadOnlyList<Branch>>> GetRouteBranches(
        this IBranchRepository branchRepository,
        ParcelId parcelId,
        IReadOnlyList<BranchId> branchIds,
        CancellationToken cancellationToken
    )
    {
        var branches = await branchRepository.GetByIds(branchIds, cancellationToken);
        var missingBranchIds = branchIds.Except(branches.Select(b => b.Id)).ToList();

        return missingBranchIds.Count == 0
            ? Either<ParcelException, IReadOnlyList<Branch>>.Right(branches)
            : new ParcelBranchesNotFoundException(parcelId, missingBranchIds);
    }
}
