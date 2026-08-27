using SchoolERP.Domain.Entities;

namespace SchoolERP.Application.Common.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    // Used by Logout-All, password reset, and refresh-token-reuse detection
    Task RevokeAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
