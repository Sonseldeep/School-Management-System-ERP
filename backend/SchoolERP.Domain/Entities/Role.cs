using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Entities;

public class Role : BaseEntity
{
    public required string Name { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}
