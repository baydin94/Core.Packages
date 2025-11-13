using System.Security.Claims;

namespace Core.Security.Constants;

public static class CustomClaimTypes
{
    public const string UserId = "user_id";
    public const string Name = "name";
    public const string Email = "email";
    public const string Roles = "roles";
    public const string Permissions = "permissions";
    public const string DeviceId = "device_id";
    public const string IpAddress = "ip";
    public const string phoneHah = "phone_hash";
    public const string phoneVerify = "phone_verify";
}
