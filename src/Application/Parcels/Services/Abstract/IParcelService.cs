using Domain.Parcels;

namespace Application.Parcels.Services.Abstract;

public interface IParcelService
{
    Task<IReadOnlyList<Parcel>> GetParcels(CancellationToken cancellationToken);

    Task<Parcel?> GetParcel(Guid id, CancellationToken cancellationToken);

    Task<Parcel> Add(string recipientName, decimal weight, CancellationToken cancellationToken);

    Task<Parcel?> Update(
        Guid id, string recipientName, decimal weight, ParcelStatus status, DateTime? shippedAt,
        CancellationToken cancellationToken
    );

    Task<bool> Delete(Guid id, CancellationToken cancellationToken);
}
