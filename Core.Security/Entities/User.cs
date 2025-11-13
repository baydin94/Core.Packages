using Core.Persistence.Repositories;
using Core.Security.Enums;

namespace Core.Security.Entities;

public class User : BaseEntity<Guid>
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public AuthenticatorType AuthenticatorType { get; set; }

    public string? PhoneNumber { get; set; }
    public bool PhoneVerified { get; set; }

    public required Byte[] PasswordSalt { get; set; }
    public required Byte[] PasswordHash { get; set; }
    public bool Status { get; set; }

    public virtual ICollection<UserOperationClaim> UserOperationClaims { get; set; } = new List<UserOperationClaim>();
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public virtual ICollection<OtpAuthenticator> OtpAuthenticators { get; set; } = new List<OtpAuthenticator>();
    public virtual ICollection<EmailAuthenticator> EmailAuthenticators { get; set; } = new List<EmailAuthenticator>();

    public User()
    {
    }

    public User(string firstName, string lastName, string email, byte[] passwordSalt, byte[] passwordHash, bool status)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordSalt = passwordSalt;
        PasswordHash = passwordHash;
        Status = status;
    }

    public User(Guid id,string firstName, string lastName, string email, byte[] passwordSalt, byte[] passwordHash, bool status) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordSalt = passwordSalt;
        PasswordHash = passwordHash;
        Status = status;
    }
}
