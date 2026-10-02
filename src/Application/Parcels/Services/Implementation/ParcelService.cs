using Application.Common.Interfaces;
using Application.Parcels.Services.Abstract;
using Domain.Parcels;

namespace Application.Parcels.Services.Implementation;

public class ParcelService(IParcelRepository parcelRepository, ITrackingNumberGenerator trackingNumberGenerator)
    : IParcelService
{
    public Task<IReadOnlyList<Parcel>> GetParcels(CancellationToken cancellationToken)
    {
        return parcelRepository.GetAll(cancellationToken);
    }

    public Task<Parcel?> GetParcel(Guid id, CancellationToken cancellationToken)
    {
        return parcelRepository.GetById(id, cancellationToken);
    }

    public async Task<Parcel> Add(string recipientName, decimal weight, CancellationToken cancellationToken)
    {
        var trackingNumber = trackingNumberGenerator.Generate();

        var existingParcel = await parcelRepository.GetByTrackingNumber(
            trackingNumber,
            cancellationToken);

        if (existingParcel is not null)
            throw new ArgumentException(
                $"Parcel with tracking number '{trackingNumber}' already exists");

        var parcel = Parcel.New(Guid.NewGuid(), trackingNumber, recipientName, weight);
        return await parcelRepository.Add(parcel, cancellationToken);
    }

    public async Task<Parcel?> Update(
        Guid id, string recipientName, decimal weight, ParcelStatus status, DateTime? shippedAt,
        CancellationToken cancellationToken
    )
    {
        var parcel = await parcelRepository.GetById(id, cancellationToken);
        if (parcel is null)
            return null;

        parcel.UpdateDetails(recipientName, weight, status, shippedAt);
        return await parcelRepository.Update(parcel, cancellationToken);
    }

    public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
    {
        var parcel = await parcelRepository.GetById(id, cancellationToken);
        if (parcel is null)
            return false;

        await parcelRepository.Delete(parcel, cancellationToken);
        return true;
    }
}
