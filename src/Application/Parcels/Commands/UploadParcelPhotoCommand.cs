using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Parcels.Exceptions;
using Domain.Parcels;
using LanguageExt;
using MediatR;

namespace Application.Parcels.Commands;

public record UploadParcelPhotoCommand : IRequest<Either<ParcelException, ParcelPhoto>>
{
    public required Guid ParcelId { get; init; }
    public required string OriginalName { get; init; }
    public required long Length { get; init; }
    public required Stream Content { get; init; }
}

public class UploadParcelPhotoCommandHandler(
    IParcelRepository parcelRepository,
    IParcelPhotoRepository parcelPhotoRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadParcelPhotoCommand, Either<ParcelException, ParcelPhoto>>
{
    public async Task<Either<ParcelException, ParcelPhoto>> Handle(
        UploadParcelPhotoCommand request,
        CancellationToken cancellationToken
    )
    {
        var parcelId = new ParcelId(request.ParcelId);
        var parcel = await parcelRepository.GetById(parcelId, cancellationToken);

        return await parcel.MatchAsync(
            p => UploadPhoto(p, request, cancellationToken),
            () => new ParcelNotFoundException(parcelId));
    }

    private async Task<Either<ParcelException, ParcelPhoto>> UploadPhoto(
        Parcel parcel,
        UploadParcelPhotoCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var photo = ParcelPhoto.New(ParcelPhotoId.New(), parcel.Id, request.OriginalName);
            var created = await parcelPhotoRepository.Add(photo, cancellationToken);
            await fileStorage.Upload(created.GetStoragePath(), request.Content, cancellationToken);

            return created;
        }
        catch (Exception exception)
        {
            return new ParcelUnhandledException(parcel.Id, exception);
        }
    }
}
