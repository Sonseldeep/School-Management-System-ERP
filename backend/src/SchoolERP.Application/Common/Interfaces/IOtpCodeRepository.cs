using SchoolERP.Domain.Entities;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Common.Interfaces;

public interface IOtpCodeRepository
{
    Task AddAsync(OtpCode otpCode, CancellationToken cancellationToken = default);

    // Fetches the user's current active (unconsumed, unexpired) OTP for a
    // purpose, regardless of code -- the caller compares the hash and
    // increments AttemptCount itself, since a wrong guess still needs a row
    // to attach the attempt to.
    Task<OtpCode?> GetActiveByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default);

    // Most recent OTP for a purpose regardless of state -- used only to
    // check the resend cooldown against CreatedAtUtc.
    Task<OtpCode?> GetMostRecentByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default);

    // Marks any still-active OTP(s) for this purpose as consumed without
    // actually using them -- called before issuing a new one on resend, so
    // an old code can never be accepted after a newer one was requested.
    Task InvalidateActiveByPurposeAsync(Guid userId, OtpPurpose purpose, CancellationToken cancellationToken = default);
}
