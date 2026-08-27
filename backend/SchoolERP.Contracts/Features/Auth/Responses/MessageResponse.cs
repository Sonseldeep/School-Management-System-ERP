namespace SchoolERP.Contracts.Features.Auth.Responses;

// Generic acknowledgement shape for endpoints that don't return meaningful
// data (verify-email, forgot-password, logout, ...).
public record MessageResponse(string Message);
