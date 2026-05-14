using System.Security.Cryptography;
using System.Text;

namespace PreFoodTraceabilitySystem.Api.Utils;

public static class Hashing
{
    public static string ToSha256(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }
}
