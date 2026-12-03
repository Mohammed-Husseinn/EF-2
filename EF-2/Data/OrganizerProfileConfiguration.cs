using EntityFrameworkApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkApp.Data;

public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
{
    public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
    {
        builder.HasKey(profile => profile.OrganizerProfileId);
        builder.Property(profile => profile.Bio).HasMaxLength(1000);

        builder.HasOne(profile => profile.Organizer)
            .WithOne(organizer => organizer.Profile)
            .HasForeignKey<OrganizerProfile>(profile => profile.OrganizerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
