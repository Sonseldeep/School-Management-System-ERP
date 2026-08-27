using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Common.Interfaces;
using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Infrastructure.Persistence.Repositories;

public class OtpCodeRepository(ApplicationDbContext context) : IOtpCodeRepository
{
    public async Task AddAsync(OtpCode otpCode, CancellationToken cancellationToken = default) =>
        await context.OtpCodes.AddAsync(otpCode, cancellationToken);

    public Task<OtpCode?> GetActiveByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default) =>
        context.OtpCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose &&
                        o.ConsumedAtUtc == null && o.ExpiresAtUtc > DateTimeOffset.UtcNow)
            .OrderByDescending(o => o.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<OtpCode?> GetMostRecentByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default) =>
        context.OtpCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose)
            .OrderByDescending(o => o.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task InvalidateActiveByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default)
    {
        var activeOtps = await context.OtpCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose &&
                        o.ConsumedAtUtc == null && o.ExpiresAtUtc > DateTimeOffset.UtcNow)
            .ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        foreach (var otp in activeOtps)
        {
            otp.ConsumedAtUtc = now;
        }
    }
}
