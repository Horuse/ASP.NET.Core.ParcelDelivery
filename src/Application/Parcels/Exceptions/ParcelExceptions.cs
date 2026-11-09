using Domain.Parcels;

namespace Application.Parcels.Exceptions;

public abstract class ParcelException(ParcelId parcelId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public ParcelId ParcelId { get; } = parcelId;
}

public class ParcelAlreadyExistsException(ParcelId parcelId)
    : ParcelException(parcelId, $"Parcel already exists under id {parcelId}");

public class ParcelNotFoundException(ParcelId parcelId)
    : ParcelException(parcelId, $"Parcel not found under id {parcelId}");

public class ParcelUnhandledException(ParcelId parcelId, Exception? innerException = null)
    : ParcelException(parcelId, $"Unhandled exception under id {parcelId}", innerException);
