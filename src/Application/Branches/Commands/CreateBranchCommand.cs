using Application.Branches.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Branches;
using LanguageExt;
using MediatR;

namespace Application.Branches.Commands;

public record CreateBranchCommand : IRequest<Either<BranchException, Branch>>
{
    public required string Name { get; init; }
    public required string City { get; init; }
    public required string Address { get; init; }
}

public class CreateBranchCommandHandler(IBranchRepository branchRepository)
    : IRequestHandler<CreateBranchCommand, Either<BranchException, Branch>>
{
    public async Task<Either<BranchException, Branch>> Handle(
        CreateBranchCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingBranch = await branchRepository.GetByName(request.Name, cancellationToken);

        return await existingBranch.MatchAsync(
            b => new BranchAlreadyExistsException(b.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<BranchException, Branch>> CreateEntity(
        CreateBranchCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var branch = Branch.New(BranchId.New(), request.Name, request.City, request.Address);
            return await branchRepository.Add(branch, cancellationToken);
        }
        catch (Exception exception)
        {
            return new BranchUnhandledException(BranchId.Empty(), exception);
        }
    }
}
