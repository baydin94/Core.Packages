using Core.Security.Claims;
using Core.Security.Encryption;
using Core.Security.Entities;
using Core.Security.Hashing;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Core.Security.JWT;

public class JWTHelper : ITokenHelper
{
    private readonly TokenOptions _tokenOptions;
    private DateTime _accessTokenExpiration;    
    public JWTHelper(IConfiguration configuration)
    {
        const string configurationSection = "TokenOptions";
        _tokenOptions = configuration.GetSection(configurationSection).Get<TokenOptions>() ?? throw new NullReferenceException($"\"{configurationSection}\" section cannot found in configuration.");

        if (string.IsNullOrWhiteSpace(_tokenOptions.Issuer)
            || string.IsNullOrWhiteSpace(_tokenOptions.Audience)
            || string.IsNullOrWhiteSpace(_tokenOptions.SecurityKey))
            throw new InvalidOperationException("TokenOptions is misconfigured.");
    }

    public AccessToken CreateAccessToken(User user, IList<OperationClaim> operationClaims)
    {
        _accessTokenExpiration = DateTime.Now.AddMinutes(_tokenOptions.AccessTokenExpiration);
        SecurityKey securityKey = SecurityKeyHelper.CreateSecurityKey(_tokenOptions.SecurityKey);
        SigningCredentials signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);
        JwtSecurityToken jwt = CreateJwtSecurityToken(_tokenOptions, user, signingCredentials, operationClaims);
        JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
        string? token = jwtSecurityTokenHandler.WriteToken(jwt);

        return new AccessToken { Token = token, Expiration = _accessTokenExpiration };
    }

    public RefreshToken CreateRefreshToken(User user, string ipAddress, string deviceId)
    {
        HashingHelper.CreateRefreshTokenHash(RandomRefreshToken(), out byte[] tokenHash);

        RefreshToken refreshToken = new()
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            Expires = DateTime.UtcNow.AddDays(7),
            CreatedByIp = ipAddress,
            DeviceId = deviceId,
        };
        return refreshToken;
    }

    public string RandomRefreshToken()
    {
        byte[] numberByte = new byte[32];
        using var random = RandomNumberGenerator.Create();
        random.GetBytes(numberByte);
        return Convert.ToBase64String(numberByte);
    }

    public JwtSecurityToken CreateJwtSecurityToken(TokenOptions tokenOptions, User user, SigningCredentials signingCredentials, IList<OperationClaim> operationClaims)
    {
        JwtSecurityToken jwt = new(
            tokenOptions.Audience,
            tokenOptions.Issuer,
            expires: _accessTokenExpiration,
            notBefore: DateTime.Now,
            claims: SetClaims(user, operationClaims),
            signingCredentials: signingCredentials
            );
        return jwt;
    }

    public IEnumerable<Claim> SetClaims(User user, IList<OperationClaim> operationClaims)
    {
        IList<string> roles = operationClaims.Select(c => c.Name).ToList();
        IList<string> permissions = new List<string>();

        return ClaimsFactory.Create(user, roles, permissions);
    }
}
