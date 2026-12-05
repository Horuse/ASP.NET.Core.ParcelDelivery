using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Parcels;

namespace Tests.Common.Doubles;

public class InMemoryNotificationService : INotificationService
{
    private readonly ConcurrentQueue<ParcelId> _createdParcels = new();

    public IReadOnlyCollection<ParcelId> CreatedParcels => _createdParcels.ToList();

    public Task NotifyParcelCreated(Parcel parcel, CancellationToken cancellationToken)
    {
        _createdParcels.Enqueue(parcel.Id);
        return Task.CompletedTask;
    }
}
