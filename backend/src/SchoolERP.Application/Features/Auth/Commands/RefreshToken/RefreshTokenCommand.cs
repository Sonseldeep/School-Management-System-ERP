using ErrorOr;
using MediatR;
using SchoolERP.Application.Features.Auth.Common;

namespace SchoolERP.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RawRefreshToken) : IRequest<ErrorOr<AuthTokensResult>>;