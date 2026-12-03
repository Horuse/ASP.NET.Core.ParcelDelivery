using Application.Common.Interfaces.Services;
using Domain.Parcels;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class LoggingNotificationService(ILogger<LoggingNotificationService> logger) : INotificationService
{
    public Task NotifyParcelCreated(Parcel parcel, CancellationToken cancellationToken)
    {
        logger.LogInformation("Parcel {TrackingNumber} created for {RecipientName}",
            parcel.TrackingNumber, parcel.RecipientName);

        return Task.CompletedTask;
    }
}
