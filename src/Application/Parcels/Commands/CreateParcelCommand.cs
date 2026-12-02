using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Parcels.Exceptions;
using Domain.Branches;
using Domain.Parcels;
using LanguageExt;
using MediatR;

namespace Application.Parcels.Commands;

public record CreateParcelCommand : IRequest<Either<ParcelException, Parcel>>
{
    public required string TrackingNumber { get; init; }
    public required string Description { get; init; }
    public required string RecipientName { get; init; }
    public required decimal Weight { get; init; }
    public required IReadOnlyList<Guid> BranchIds { get; init; }
    public ParcelDimensionsInput? Dimensions { get; init; }
}

public class CreateParcelCommandHandler(
    IParcelRepository parcelRepository,
    IBranchRepository branchRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateParcelCommand, Either<ParcelException, Parcel>>
{
    public async Task<Either<ParcelException, Parcel>> Handle(
        CreateParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        var branchIds = request.BranchIds.Select(x => new BranchId(x)).ToList();
        var existingParcel = await parcelRepository.GetByTrackingNumber(request.TrackingNumber, cancellationToken);

        return await existingParcel.MatchAsync(
            p => new ParcelAlreadyExistsException(p.Id),
            () => branchRepository.GetRouteBranches(ParcelId.Empty(), branchIds, cancellationToken)
                .BindAsync(_ => CreateEntity(request, branchIds, cancellationToken)));
    }

    private async Task<Either<ParcelException, Parcel>> CreateEntity(
        CreateParcelCommand request,
        IReadOnlyList<BranchId> branchIds,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var dimensions = request.Dimensions?.ToDomainModel() ?? ParcelDimensions.Empty();
            var parcel = Parcel.New(ParcelId.New(), request.TrackingNumber, request.Description,
                request.RecipientName, request.Weight, dimensions, branchIds);

            var created = await parcelRepository.Add(parcel, cancellationToken);
            await notificationService.NotifyParcelCreated(created, cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(ParcelId.Empty(), exception);
        }
    }
}
