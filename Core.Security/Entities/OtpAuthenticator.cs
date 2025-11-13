using Core.Persistence.Repositories;

namespace Core.Security.Entities;

public class OtpAuthenticator: BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public byte[] SecretKey { get; set; } = default!;
    public bool IsVerified { get; set; }

    public virtual User User { get; set; } = default!;

    public OtpAuthenticator()
    {
    }

    public OtpAuthenticator(Guid userId, byte[] secretKey, bool isVerified)
    {
        UserId = userId;
        SecretKey = secretKey;
        IsVerified = isVerified;
    }

    public OtpAuthenticator(Guid id,Guid userId, byte[] secretKey, bool isVerified) : base(id)
    {
        UserId = userId;
        SecretKey = secretKey;
        IsVerified = isVerified;
    }
}
