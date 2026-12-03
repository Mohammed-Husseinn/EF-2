using EntityFrameworkApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkApp.Data;

public class EventContext : DbContext
{
    public EventContext(DbContextOptions<EventContext> options) : base(options) { }

    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Badge> Badges => Set<Badge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Event>(builder =>
        {
            builder.HasKey(eventEntity => eventEntity.EventId);
            builder.Property(eventEntity => eventEntity.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(eventEntity => eventEntity.Organizer)
                .WithMany(organizer => organizer.Events)
                .HasForeignKey(eventEntity => eventEntity.OrganizerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
        modelBuilder.ApplyConfiguration(new BadgeConfiguration());
    }
}
