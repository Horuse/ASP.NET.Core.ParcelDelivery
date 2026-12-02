using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Parcels.Exceptions;
using Domain.Branches;
using Domain.Parcels;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Parcels.Commands;

public record UpdateParcelCommand : IRequest<Either<ParcelException, Parcel>>
{
    public required Guid ParcelId { get; init; }
    public required string TrackingNumber { get; init; }
    public required string Description { get; init; }
    public required string RecipientName { get; init; }
    public required decimal Weight { get; init; }
    public required ParcelStatus Status { get; init; }
    public required DateTime? ShippedAt { get; init; }
    public required IReadOnlyList<Guid> BranchIds { get; init; }
    public ParcelDimensionsInput? Dimensions { get; init; }
}

public class UpdateParcelCommandHandler(
    IParcelRepository parcelRepository,
    IBranchRepository branchRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateParcelCommand, Either<ParcelException, Parcel>>
{
    public async Task<Either<ParcelException, Parcel>> Handle(
        UpdateParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        var parcelId = new ParcelId(request.ParcelId);
        var branchIds = request.BranchIds.Select(x => new BranchId(x)).ToList();

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var parcel = await parcelRepository.GetById(parcelId, cancellationToken);

            var result = await parcel.MatchAsync(
                p => CheckDuplicates(p.Id, request.TrackingNumber, cancellationToken)
                    .BindAsync(_ => branchRepository.GetRouteBranches(p.Id, branchIds, cancellationToken))
                    .BindAsync(_ => UpdateEntity(p, request, branchIds, cancellationToken)),
                () => new ParcelNotFoundException(parcelId));

            await result.Match(
                _ => transaction.CommitAsync(cancellationToken),
                _ => transaction.RollbackAsync(cancellationToken));

            return result;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ParcelUnhandledException(parcelId, exception);
        }
    }

    private async Task<Either<ParcelException, Unit>> CheckDuplicates(
        ParcelId currentParcelId,
        string trackingNumber,
        CancellationToken cancellationToken
    )
    {
        var parcel = await parcelRepository.GetByTrackingNumber(trackingNumber, cancellationToken);

        return parcel.Match<Either<ParcelException, Unit>>(
            p => p.Id == currentParcelId ? Unit.Default : new ParcelAlreadyExistsException(p.Id),
            () => Unit.Default);
    }

    private async Task<Either<ParcelException, Parcel>> UpdateEntity(
        Parcel parcel,
        UpdateParcelCommand request,
        IReadOnlyList<BranchId> branchIds,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var dimensions = request.Dimensions?.ToDomainModel() ?? ParcelDimensions.Empty();
            parcel.UpdateDetails(request.TrackingNumber, request.Description, request.RecipientName, request.Weight,
                request.Status, request.ShippedAt, dimensions, branchIds);

            return await parcelRepository.Update(parcel, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(parcel.Id, exception);
        }
    }
}
