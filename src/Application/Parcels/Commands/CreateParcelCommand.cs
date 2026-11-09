using Application.Common.Interfaces.Repositories;
using Application.Parcels.Exceptions;
using Domain.Parcels;
using LanguageExt;
using MediatR;

namespace Application.Parcels.Commands;

public record CreateParcelCommand : IRequest<Either<ParcelException, Parcel>>
{
    public required string TrackingNumber { get; init; }
    public required string RecipientName { get; init; }
    public required decimal Weight { get; init; }
}

public class CreateParcelCommandHandler(IParcelRepository parcelRepository)
    : IRequestHandler<CreateParcelCommand, Either<ParcelException, Parcel>>
{
    public async Task<Either<ParcelException, Parcel>> Handle(
        CreateParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingParcel = await parcelRepository.GetByTrackingNumber(request.TrackingNumber, cancellationToken);

        return await existingParcel.MatchAsync(
            p => new ParcelAlreadyExistsException(p.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<ParcelException, Parcel>> CreateEntity(
        CreateParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var parcel = Parcel.New(ParcelId.New(), request.TrackingNumber, request.RecipientName, request.Weight);
            return await parcelRepository.Add(parcel, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(ParcelId.Empty(), exception);
        }
    }
}
