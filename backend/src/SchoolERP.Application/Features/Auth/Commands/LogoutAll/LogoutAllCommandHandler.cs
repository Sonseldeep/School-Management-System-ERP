using ErrorOr;
using MediatR;
using SchoolERP.Application.Common.Interfaces;

namespace SchoolERP.Application.Features.Auth.Commands.LogoutAll;

public class LogoutAllCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutAllCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
    {
        await refreshTokenRepository.RevokeAllForUserAsync(request.UserId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success;
    }
}