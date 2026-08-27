using ErrorOr;
using MediatR;

namespace SchoolERP.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string RawRefreshToken)
    : IRequest<ErrorOr<Success>>;