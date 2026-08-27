using SchoolERP.Domain.Common;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Domain.Entities;

public class OtpCode : BaseEntity, IAuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Never store the raw 6-digit code -- same principle as passwords and refresh tokens.
    public required string CodeHash { get; set; }

    public OtpPurpose Purpose { get; set; }

    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? ConsumedAtUtc { get; set; }
    public int AttemptCount { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }

    public bool IsActive => ConsumedAtUtc is null && DateTimeOffset.UtcNow < ExpiresAtUtc;
}
