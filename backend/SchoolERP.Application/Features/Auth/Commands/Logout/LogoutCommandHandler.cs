using ErrorOr;
using MediatR;
using SchoolERP.Application.Common.Interfaces;

namespace SchoolERP.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler(
    ITokenGenerator tokenGenerator,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var hash = tokenGenerator.HashRefreshToken(request.RawRefreshToken);
        var token = await refreshTokenRepository.GetByTokenHashAsync(hash, cancellationToken);

        if (token is null || token.RevokedAtUtc is not null)
        {
            return Result.Success;
        }
        
        token.RevokedAtUtc = DateTimeOffset.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}