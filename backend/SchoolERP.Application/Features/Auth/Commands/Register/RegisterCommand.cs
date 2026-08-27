using ErrorOr;
using MediatR;
using SchoolERP.Contracts.Features.Auth.Responses;

namespace SchoolERP.Application.Features.Auth.Commands.Register;

// Self-registration creates an authenticated-but-unprivileged account (no
// role assigned). Role assignment is a separate, later Admin action -- this
// matches how most of the school (Teachers, Students, Parents) actually get
// accounts: an Admin creates the profile, which provisions the login.
public record RegisterCommand(string Email, string Password) : IRequest<ErrorOr<RegisterResponse>>;