using System.Security.Cryptography;
using System.Text;

namespace SchoolERP.Application.Common;

public static class OtpCodeGenerator
{
    public static string Generate() =>
        RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
    
    public static string Hash(string code)
    {
        var bytes = Encoding.UTF8.GetBytes(code);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}
