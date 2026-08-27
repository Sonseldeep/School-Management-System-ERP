using ErrorOr;
using MediatR;

namespace SchoolERP.Application.Features.Auth.Commands.VerifyEmailOtp;

public record VerifyEmailOtpCommand(string Email, string Code) 
    : IRequest<ErrorOr<Success>>;