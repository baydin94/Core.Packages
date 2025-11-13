using Core.Persistence.Repositories;

namespace Core.Security.Entities;

public class OperationClaim : BaseEntity<Guid>
{
    public required string Name { get; set; }

    public virtual ICollection<UserOperationClaim> UserOperationClaims { get; set; } = new List<UserOperationClaim>();
    public OperationClaim()
    {
    }
    public OperationClaim(string name)
    {
        Name = name;
    }
    public OperationClaim(Guid id, string name) : base(id)
    {
        Name = name;
    }
}
