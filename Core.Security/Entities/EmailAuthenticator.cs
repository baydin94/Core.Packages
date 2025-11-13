using Core.Persistence.Repositories;

namespace Core.Security.Entities;

public class EmailAuthenticator : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public string? ActivationKey { get; set; }
    public bool IsVerified { get; set; }

    public User User { get; set; } = default!;

    public EmailAuthenticator()
    {
    }

    public EmailAuthenticator(Guid userId, bool isVerified)
    {
        UserId = userId;
        IsVerified = isVerified;
    }

    public EmailAuthenticator(Guid id, Guid userId, bool isVerified) : base(id)
    {
        UserId = userId;
        IsVerified = isVerified;
    }
}
