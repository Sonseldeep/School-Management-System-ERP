using ErrorOr;
using MediatR;

namespace SchoolERP.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) 
    : IRequest<ErrorOr<Success>>;