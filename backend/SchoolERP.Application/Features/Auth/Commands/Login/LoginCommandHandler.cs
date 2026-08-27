using ErrorOr;
using MediatR;
using Microsoft.Extensions.Options;
using SchoolERP.Application.Common.Errors;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Application.Common.Options;
using SchoolERP.Application.Features.Auth.Common;

namespace SchoolERP.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator,
    IRefreshTokenRepository refreshTokenRepository,
    IOptions<JwtOptions> jwtOptions,
    IUnitOfWork unitOfWork) : IRequestHandler<LoginCommand, ErrorOr<AuthTokensResult>>
{
    public async Task<ErrorOr<AuthTokensResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailWithRolesAsync(request.Email, cancellationToken);

        // Same error whether the email doesn't exist or the password is
        // wrong -- never let a login endpoint reveal which one it was.
        
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return AuthErrors.InvalidCredentials;
        }

        if (!user.IsActive)
        {
            return AuthErrors.AccountInactive;
        }

        if (!user.EmailVerified)
        {
            return AuthErrors.AccountNotVerified;
        }

        var roleNames = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        
        var permissionNames = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name))
            .Distinct()
            .ToList();

        var accessToken = tokenGenerator.GenerateAccessToken(user.Id, user.Email, roleNames, permissionNames);
        var (rawRefreshToken, refreshTokenHash) = tokenGenerator.GenerateRefreshToken();
        var expiresAt = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpiryDays);

        await refreshTokenRepository.AddAsync(new Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            ExpiresAtUtc = expiresAt,
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthTokensResult(accessToken, rawRefreshToken, expiresAt, user.Id, user.Email, roleNames);
    }
}