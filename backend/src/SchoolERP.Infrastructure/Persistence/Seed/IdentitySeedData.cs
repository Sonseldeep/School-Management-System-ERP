using Microsoft.EntityFrameworkCore;
using SchoolERP.Domain.Entities;

namespace SchoolERP.Infrastructure.Persistence.Seed;

// Fixed, hardcoded Guids for reference/lookup data -- required by EF Core's
// HasData (values must be known at model-build time, so Guid.CreateVersion7()
// can't be used here). These never change once a database has been created
// against them, so treat the literals below as permanent.
public static class IdentitySeedData
{
    public static class RoleIds
    {
        public static readonly Guid SuperAdmin  = Guid.Parse("00000000-0000-0000-0000-000000000001");
        public static readonly Guid Admin       = Guid.Parse("00000000-0000-0000-0000-000000000002");
        public static readonly Guid Teacher     = Guid.Parse("00000000-0000-0000-0000-000000000003");
        public static readonly Guid Student     = Guid.Parse("00000000-0000-0000-0000-000000000004");
        public static readonly Guid Parent      = Guid.Parse("00000000-0000-0000-0000-000000000005");
        public static readonly Guid Accountant  = Guid.Parse("00000000-0000-0000-0000-000000000006");
        public static readonly Guid Hr          = Guid.Parse("00000000-0000-0000-0000-000000000007");
        public static readonly Guid Librarian   = Guid.Parse("00000000-0000-0000-0000-000000000008");
        public static readonly Guid Staff       = Guid.Parse("00000000-0000-0000-0000-000000000009");
    }

    public static class PermissionIds
    {
        // The three fine-grained, permission-based overrides identified in
        // design doc Section 3 -- not a general-purpose permission system.
        public static readonly Guid ApproveRefund   = Guid.Parse("00000000-0000-0000-0000-000000000101");
        public static readonly Guid PublishResults  = Guid.Parse("00000000-0000-0000-0000-000000000102");
        public static readonly Guid FinalizePayroll = Guid.Parse("00000000-0000-0000-0000-000000000103");
    }

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = RoleIds.SuperAdmin, Name = "SuperAdmin" },
            new Role { Id = RoleIds.Admin, Name = "Admin" },
            new Role { Id = RoleIds.Teacher, Name = "Teacher" },
            new Role { Id = RoleIds.Student, Name = "Student" },
            new Role { Id = RoleIds.Parent, Name = "Parent" },
            new Role { Id = RoleIds.Accountant, Name = "Accountant" },
            new Role { Id = RoleIds.Hr, Name = "HR" },
            new Role { Id = RoleIds.Librarian, Name = "Librarian" },
            new Role { Id = RoleIds.Staff, Name = "Staff" }
        );

        modelBuilder.Entity<Permission>().HasData(
            new Permission { Id = PermissionIds.ApproveRefund, Name = "ApproveRefund" },
            new Permission { Id = PermissionIds.PublishResults, Name = "PublishResults" },
            new Permission { Id = PermissionIds.FinalizePayroll, Name = "FinalizePayroll" }
        );
    }
}
