namespace SchoolERP.Application.Common.Interfaces;

public interface ITokenGenerator
{
    string GenerateAccessToken(Guid userId, string email, IEnumerable<string> roles, IEnumerable<string> permissions);

    // Returns the raw token (goes in the cookie, shown to the client once)
    // and its hash (what actually gets stored -- same principle as passwords).
    (string RawToken, string TokenHash) GenerateRefreshToken();

    // Used to look up an incoming refresh token by hash, and to detect reuse
    // of an already-rotated token 
    string HashRefreshToken(string rawToken);
}
