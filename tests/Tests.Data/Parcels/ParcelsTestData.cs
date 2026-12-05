using Domain.Branches;
using Domain.Parcels;

namespace Tests.Data.Parcels;

public static class ParcelsTestData
{
    public static Parcel FirstTestParcel(params BranchId[] route)
        => Parcel.New(ParcelId.New(), "10000000000001", "Books", "First recipient", 1.5m,
            ParcelDimensions.New(30m, 20m, 10m, 500m), route);

    public static Parcel SecondTestParcel(params BranchId[] route)
        => Parcel.New(ParcelId.New(), "10000000000002", "Clothes", "Second recipient", 2.5m,
            ParcelDimensions.Empty(), route);

    public static Parcel ThirdTestParcel(params BranchId[] route)
        => Parcel.New(ParcelId.New(), "10000000000003", "Electronics", "Third recipient", 3.5m,
            ParcelDimensions.New(40m, 30m, 20m, 12000m), route);

    public static ParcelPhoto TestPhoto(ParcelId parcelId)
        => ParcelPhoto.New(ParcelPhotoId.New(), parcelId, "label.jpg");
}
