using Application.Common.Interfaces.Repositories;
using Application.Parcels.Exceptions;
using Domain.Parcels;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Parcels.Commands;

public record UpdateParcelCommand : IRequest<Either<ParcelException, Parcel>>
{
    public required Guid ParcelId { get; init; }
    public required string TrackingNumber { get; init; }
    public required string RecipientName { get; init; }
    public required decimal Weight { get; init; }
    public required ParcelStatus Status { get; init; }
    public required DateTime? ShippedAt { get; init; }
}

public class UpdateParcelCommandHandler(IParcelRepository parcelRepository)
    : IRequestHandler<UpdateParcelCommand, Either<ParcelException, Parcel>>
{
    public async Task<Either<ParcelException, Parcel>> Handle(
        UpdateParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        var parcelId = new ParcelId(request.ParcelId);
        var parcel = await parcelRepository.GetById(parcelId, cancellationToken);

        return await parcel.MatchAsync(
            p => CheckDuplicates(p.Id, request.TrackingNumber, cancellationToken)
                .BindAsync(_ => UpdateEntity(p, request, cancellationToken)),
            () => new ParcelNotFoundException(parcelId));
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
        CancellationToken cancellationToken
    )
    {
        try
        {
            parcel.UpdateDetails(
                request.TrackingNumber, request.RecipientName, request.Weight, request.Status, request.ShippedAt);
            return await parcelRepository.Update(parcel, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(parcel.Id, exception);
        }
    }
}
