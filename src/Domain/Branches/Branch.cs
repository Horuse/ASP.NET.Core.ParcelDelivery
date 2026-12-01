namespace Domain.Branches;

public class Branch
{
    public BranchId Id { get; private set; }
    public string Name { get; private set; }
    public string City { get; private set; }
    public string Address { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Branch(BranchId id, string name, string city, string address, DateTime createdAt)
    {
        (Id, Name, City, Address, CreatedAt) = (id, name, city, address, createdAt);
    }

    public static Branch New(BranchId id, string name, string city, string address)
    {
        return new Branch(id, name, city, address, DateTime.UtcNow);
    }
}
