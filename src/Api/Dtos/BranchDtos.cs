using Domain.Branches;

namespace Api.Dtos;

public record BranchDto(Guid Id, string Name, string City, string Address, DateTime CreatedAt)
{
    public static BranchDto FromDomainModel(Branch branch)
        => new(branch.Id.Value, branch.Name, branch.City, branch.Address, branch.CreatedAt);
}

public record CreateBranchDto(string Name, string City, string Address);
