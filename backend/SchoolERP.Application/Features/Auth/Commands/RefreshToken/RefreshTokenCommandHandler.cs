using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Application.Features.Auth.Common;

namespace SchoolERP.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    ITokenGenerator tokenGenerator,
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    IOptions<JwtOptions> jwtOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, ErrorOr<AuthTokensResult>>
{
    public async Task<ErrorOr<AuthTokensResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var incomingHash = tokenGenerator.HashRefreshToken(request.RawRefreshToken);
        var existingToken = await refreshTokenRepository.GetByTokenHashAsync(incomingHash, cancellationToken);

        if (existingToken is null)
        {
            return AuthErrors.InvalidOrExpiredRefreshToken;
        }

        if (!existingToken.IsActive)
        {
            // Reuse of an already-rotated/revoked token is a theft signal --
            // revoke every active token for this user 
            await refreshTokenRepository.RevokeAllForUserAsync(existingToken.UserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return AuthErrors.InvalidOrExpiredRefreshToken;
        }

        var user = await userRepository.GetByIdWithRolesAsync(existingToken.UserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return AuthErrors.InvalidOrExpiredRefreshToken;
        }

        var roleNames = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        
        var permissionNames = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name))
            .Distinct()
            .ToList();

        var newAccessToken = tokenGenerator.GenerateAccessToken(user.Id, user.Email, roleNames, permissionNames);
        var (newRawRefreshToken, newRefreshTokenHash) = tokenGenerator.GenerateRefreshToken();
        var newExpiresAt = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpiryDays);

        // Rotation: revoke the old token and chain it to the new one.
        existingToken.RevokedAtUtc = DateTimeOffset.UtcNow;
        existingToken.ReplacedByTokenHash = newRefreshTokenHash;

        await refreshTokenRepository.AddAsync(new Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshTokenHash,
            ExpiresAtUtc = newExpiresAt,
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokensResult(newAccessToken, newRawRefreshToken, newExpiresAt, user.Id, user.Email, roleNames);
    }
}