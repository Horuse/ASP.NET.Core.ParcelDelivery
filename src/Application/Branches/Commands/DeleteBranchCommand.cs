using Application.Branches.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Branches;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Branches.Commands;

public record DeleteBranchCommand : IRequest<Either<BranchException, Branch>>
{
    public required Guid BranchId { get; init; }
}

public class DeleteBranchCommandHandler(IBranchRepository branchRepository)
    : IRequestHandler<DeleteBranchCommand, Either<BranchException, Branch>>
{
    public async Task<Either<BranchException, Branch>> Handle(
        DeleteBranchCommand request,
        CancellationToken cancellationToken
    )
    {
        var branchId = new BranchId(request.BranchId);
        var branch = await branchRepository.GetById(branchId, cancellationToken);

        return await branch.MatchAsync(
            b => CheckNotUsed(b.Id, cancellationToken)
                .BindAsync(_ => DeleteEntity(b, cancellationToken)),
            () => new BranchNotFoundException(branchId));
    }

    private async Task<Either<BranchException, Unit>> CheckNotUsed(
        BranchId branchId,
        CancellationToken cancellationToken
    )
    {
        var isUsed = await branchRepository.IsUsedInRoutes(branchId, cancellationToken);

        return isUsed
            ? new BranchInUseException(branchId)
            : Unit.Default;
    }

    private async Task<Either<BranchException, Branch>> DeleteEntity(
        Branch branch,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await branchRepository.Delete(branch, cancellationToken);
            return branch;
        }
        catch (Exception exception)
        {
            return new BranchUnhandledException(branch.Id, exception);
        }
    }
}
