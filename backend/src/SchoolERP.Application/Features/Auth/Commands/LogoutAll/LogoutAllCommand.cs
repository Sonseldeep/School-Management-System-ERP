using ErrorOr;
using MediatR;

namespace SchoolERP.Application.Features.Auth.Commands.LogoutAll;

// UserId comes from the authenticated caller's JWT claims (set by the
// controller), never from the request body 
public record LogoutAllCommand(Guid UserId) : IRequest<ErrorOr<Success>>;