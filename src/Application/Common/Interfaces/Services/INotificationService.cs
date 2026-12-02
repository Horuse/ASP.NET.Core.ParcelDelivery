using Domain.Parcels;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task NotifyParcelCreated(Parcel parcel, CancellationToken cancellationToken);
}
