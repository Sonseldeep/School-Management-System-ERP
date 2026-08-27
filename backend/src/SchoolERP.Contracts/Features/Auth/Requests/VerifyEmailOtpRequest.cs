namespace SchoolERP.Contracts.Features.Auth.Requests;

public record VerifyEmailOtpRequest(string Email, string Code);
