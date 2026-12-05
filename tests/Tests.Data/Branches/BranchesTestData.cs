using Domain.Branches;

namespace Tests.Data.Branches;

public static class BranchesTestData
{
    public static Branch FirstTestBranch() => Branch.New(BranchId.New(), "Branch #1 Kyiv", "Kyiv", "Khreshchatyk St, 1");
    public static Branch SecondTestBranch() => Branch.New(BranchId.New(), "Branch #2 Lviv", "Lviv", "Svobody Ave, 2");
    public static Branch ThirdTestBranch() => Branch.New(BranchId.New(), "Branch #3 Odesa", "Odesa", "Deribasivska St, 3");
}
