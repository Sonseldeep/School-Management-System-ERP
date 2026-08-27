using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Entities;

public class RefreshToken : BaseEntity, IAuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // Never store the raw token -- same principle as password hashing.
    public required string TokenHash { get; set; }

    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }

    // Set when this token is rotated out for a new one -- lets us detect
    // reuse of an already-rotated token (theft signal, see design doc Section 10).
    public string? ReplacedByTokenHash { get; set; }

    public string? CreatedByIp { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }

    public bool IsActive => RevokedAtUtc is null && DateTimeOffset.UtcNow < ExpiresAtUtc;
}
