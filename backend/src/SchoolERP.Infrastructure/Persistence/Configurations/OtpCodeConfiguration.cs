using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Entities;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.ToTable("OtpCodes");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.CodeHash)
            .IsRequired();

        // Verification/resend/cooldown all look up "this user's OTPs for
        // this purpose, most recent first" -- index matches that shape now
        // that lookup is no longer by CodeHash (see IOtpCodeRepository).
        builder.HasIndex(o => new { o.UserId, o.Purpose, o.CreatedAtUtc });

        builder.HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
