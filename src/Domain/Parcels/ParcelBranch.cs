using Domain.Branches;

namespace Domain.Parcels;

public class ParcelBranch
{
    public ParcelId ParcelId { get; private set; }
    public BranchId BranchId { get; private set; }
    public int StopOrder { get; private set; }

    public Parcel? Parcel { get; private set; }
    public Branch? Branch { get; private set; }

    private ParcelBranch(ParcelId parcelId, BranchId branchId, int stopOrder)
    {
        (ParcelId, BranchId, StopOrder) = (parcelId, branchId, stopOrder);
    }

    public static ParcelBranch New(ParcelId parcelId, BranchId branchId, int stopOrder)
    {
        return new ParcelBranch(parcelId, branchId, stopOrder);
    }

    public void ChangeStopOrder(int stopOrder)
    {
        StopOrder = stopOrder;
    }
}
