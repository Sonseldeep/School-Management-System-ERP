using ErrorOr;
using MediatR;

namespace SchoolERP.Application.Features.Auth.Commands.ResendVerificationOtp;

public record ResendVerificationOtpCommand(string Email) 
    : IRequest<ErrorOr<Success>>;