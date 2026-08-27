namespace SchoolERP.Contracts.Features.Auth.Requests;

public record ResetPasswordRequest(string Email, string Code, string NewPassword);
