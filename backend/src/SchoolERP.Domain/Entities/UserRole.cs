namespace SchoolERP.Domain.Entities;

// Pure join entity -- composite key (UserId, RoleId), no surrogate Id needed.
public class UserRole
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
