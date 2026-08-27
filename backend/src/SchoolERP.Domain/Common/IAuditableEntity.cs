namespace SchoolERP.Domain.Common;

// Implemented by entities that track creation/modification time.
// Stamped automatically by ApplicationDbContext.SaveChangesAsync -- entities
// never set these themselves, keeping the Domain model anemic.
public interface IAuditableEntity
{
    DateTimeOffset CreatedAtUtc { get; set; }
    DateTimeOffset? UpdatedAtUtc { get; set; }
}
