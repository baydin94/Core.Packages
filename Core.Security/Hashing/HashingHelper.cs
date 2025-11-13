using System.Security.Cryptography;
using System.Text;

namespace Core.Security.Hashing;

public static class HashingHelper
{
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using HMACSHA512 hmac = new();

        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        using HMACSHA512 hmac = new(passwordSalt);
        byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(passwordHash);
    }

    public static void CreateRefreshTokenHash(string refreshToken, out byte[] refreshTokenHash)
    {
        using HMACSHA512 hmac = new();
        refreshTokenHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
    }

    public static bool VerifyRefreshTokenHash(string refreshToken, byte[] storedHash)
    {
        using HMACSHA512 hmac = new();
        byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
        return computedHash.SequenceEqual(storedHash);
    }
}
