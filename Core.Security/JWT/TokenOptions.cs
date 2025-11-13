namespace Core.Security.JWT;

public class TokenOptions
{
    public required string Audience { get; set; }
    public required string Issuer { get; set; }
    public int AccessTokenExpiration { get; set; }
    public required string SecurityKey { get; set; }
    public int RefreshTokenTTL { get; set; }

    public TokenOptions()
    {
    }

    public TokenOptions(string audience, string issuer, int accessTokenExpiration, string securityKey, int refreshTokenTTL)
    {
        Audience = audience;
        AccessTokenExpiration = accessTokenExpiration;
        SecurityKey = securityKey;
        RefreshTokenTTL = refreshTokenTTL;
        Issuer = issuer;
    }
}
