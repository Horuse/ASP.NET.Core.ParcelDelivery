using Domain.Parcels;

namespace Tests.Data.Parcels;

public static class ParcelsTestData
{
    public static Parcel FirstTestParcel() => Parcel.New(ParcelId.New(), "10000000000001", "First recipient", 1.5m);
    public static Parcel SecondTestParcel() => Parcel.New(ParcelId.New(), "10000000000002", "Second recipient", 2.5m);
    public static Parcel ThirdTestParcel() => Parcel.New(ParcelId.New(), "10000000000003", "Third recipient", 3.5m);
}
