using Core.Security.Constants;
using Core.Security.Entities;
using System.Security.Claims;

namespace Core.Security.Claims;

public static class ClaimsFactory
{
    public static List<Claim> Create(User user, IList<string> roles, IList<string> permissions)
    {
        var claims = new List<Claim>
        {
            new Claim(CustomClaimTypes.UserId, user.Id.ToString()),
            new Claim(CustomClaimTypes.Email, user.Email),
            new Claim(CustomClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new Claim(CustomClaimTypes.Roles, string.Join(",",roles)),
            new Claim(CustomClaimTypes.Permissions, string.Join(",", permissions))
        };

        return claims;
    }
}
