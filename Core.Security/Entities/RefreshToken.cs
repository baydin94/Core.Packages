using Core.Persistence.Repositories;

namespace Core.Security.Entities;

public class RefreshToken : BaseEntity<Guid>
{
    public Guid UserId { get; set; }
    public byte[] TokenHash { get; set; } = default!;
    public DateTime Expires { get; set; }
    public string CreatedByIp { get; set; } = default!;
    public string DeviceId { get; set; } = default!;
    public DateTime? Revoked { get; set; }
    public string? RevokedByIp { get; set; }
    public byte[]? ReplacedByTokenHash { get; set; }
    public string? ReasonRevoked { get; set; }

    public virtual User User { get; set; } = default!;

    public RefreshToken()
    {
    }

    public RefreshToken(Guid userId, byte[] tokenHash, DateTime expires, string createdByIp)
    {
        UserId = userId;
        TokenHash = tokenHash;
        Expires = expires;
        CreatedByIp = createdByIp;
    }

    public RefreshToken(Guid id,Guid userId, byte[] tokenHash, DateTime expires, string createdByIp, string deviceId) : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        Expires = expires;
        CreatedByIp = createdByIp;
        DeviceId = deviceId;
    }
}
