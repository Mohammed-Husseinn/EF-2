using EntityFrameworkApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkApp.Data;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.HasKey(badge => badge.BadgeId);
        builder.Property(badge => badge.Code).IsRequired().HasMaxLength(50);

        builder.HasOne(badge => badge.Attendee)
            .WithOne(attendee => attendee.Badge)
            .HasForeignKey<Badge>(badge => badge.AttendeeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
