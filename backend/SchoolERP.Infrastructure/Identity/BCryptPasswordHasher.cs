using SchoolERP.Application.Common.Interfaces;

namespace SchoolERP.Infrastructure.Identity;

// EnhancedHashPassword/EnhancedVerify (BCrypt.Net-Next) pre-hash with SHA-384
// before applying BCrypt, avoiding BCrypt's classic 72-byte input truncation.
public class BCryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => 
        BCrypt.Net.BCrypt.EnhancedHashPassword(password);

    public bool Verify(string password, string hash) => 
        BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
}
