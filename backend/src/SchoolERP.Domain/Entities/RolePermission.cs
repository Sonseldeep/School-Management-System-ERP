namespace SchoolERP.Domain.Entities;

// Pure join entity -- composite key (RoleId, PermissionId).
public class RolePermission
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}
