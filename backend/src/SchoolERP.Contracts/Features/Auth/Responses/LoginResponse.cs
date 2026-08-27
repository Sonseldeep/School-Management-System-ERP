namespace SchoolERP.Contracts.Features.Auth.Responses;

// The refresh token is deliberately NOT a field here -- it goes in an
// HttpOnly cookie only, never in a JSON body.
public record LoginResponse(string AccessToken, Guid UserId, string Email, List<string> Roles);
