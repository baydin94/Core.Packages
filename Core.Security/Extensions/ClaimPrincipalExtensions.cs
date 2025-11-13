using Core.Security.Constants;
using System.Security.Claims;

namespace Core.Security.Extensions;

public static class ClaimPrincipalExtensions
{
    public static List<string>? Claims(this ClaimsPrincipal claimsPrincipal, string claimType)
    {
        var result = claimsPrincipal?.FindAll(claimType)?.Select(x => x.Value).ToList();
        return result;
    }

    public static List<string>? ClaimRoles(this ClaimsPrincipal claimsPrincipal)
    {
        var rolesString = claimsPrincipal?.Claims(CustomClaimTypes.Roles)?.FirstOrDefault();
        return rolesString?.Split(',').ToList();
    }

    public static List<string>? ClaimPermissions(this ClaimsPrincipal claimsPrincipal)
    {
        var permissionsString = claimsPrincipal?.Claims(CustomClaimTypes.Permissions)?.FirstOrDefault();
        return permissionsString?.Split(',').ToList();
    }

    public static Guid GetUserId(this ClaimsPrincipal claimsPrincipal) => Guid.Parse(claimsPrincipal?.Claims(CustomClaimTypes.UserId)?.FirstOrDefault()!);
}
