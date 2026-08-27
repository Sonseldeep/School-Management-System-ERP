namespace SchoolERP.Application.Features.Auth.Common;

// Application-internal only -- never returned directly as an HTTP response.
// The controller splits this into the JSON body (AccessToken, user info)
// and the HttpOnly cookie (RefreshToken)
public record AuthTokensResult(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    Guid UserId,
    string Email,
    List<string> Roles);
