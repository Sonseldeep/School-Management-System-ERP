using ErrorOr;
using MediatR;
using SchoolERP.Application.Features.Auth.Common;
using SchoolERP.Domain.Entities;

namespace SchoolERP.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<ErrorOr<AuthTokensResult>>;