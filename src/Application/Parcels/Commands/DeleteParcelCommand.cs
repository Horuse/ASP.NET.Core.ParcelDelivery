using Application.Common.Interfaces.Repositories;
using Application.Parcels.Exceptions;
using Domain.Parcels;
using LanguageExt;
using MediatR;

namespace Application.Parcels.Commands;

public record DeleteParcelCommand : IRequest<Either<ParcelException, Parcel>>
{
    public required Guid ParcelId { get; init; }
}

public class DeleteParcelCommandHandler(IParcelRepository parcelRepository)
    : IRequestHandler<DeleteParcelCommand, Either<ParcelException, Parcel>>
{
    public async Task<Either<ParcelException, Parcel>> Handle(
        DeleteParcelCommand request,
        CancellationToken cancellationToken
    )
    {
        var parcelId = new ParcelId(request.ParcelId);
        var parcel = await parcelRepository.GetById(parcelId, cancellationToken);

        return await parcel.MatchAsync(
            p => DeleteEntity(p, cancellationToken),
            () => new ParcelNotFoundException(parcelId));
    }

    private async Task<Either<ParcelException, Parcel>> DeleteEntity(
        Parcel parcel,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await parcelRepository.Delete(parcel, cancellationToken);
            return parcel;
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(parcel.Id, exception);
        }
    }
}
