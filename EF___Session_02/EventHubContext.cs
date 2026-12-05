using Microsoft.EntityFrameworkCore;

public class EventHubContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; } = null!;
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; } = null!;
    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<Attendee> Attendees { get; set; } = null!;
    public DbSet<Badge> Badges { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Event: Fluent API directly in OnModelCreating
        modelBuilder.Entity<Event>(builder =>
        {
            builder.ToTable("Events");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Description).IsRequired();
            builder.Property(e => e.StartDate).IsRequired();
            builder.Property(e => e.MaxAttendees).IsRequired();

            builder.HasOne(e => e.Organizer)
                   .WithMany(o => o.Events)
                   .HasForeignKey(e => e.OrganizerId)
                   .OnDelete(DeleteBehavior.Restrict);
        });

        // OrganizerProfile + Badge: Fluent API in separate configuration classes
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubContext).Assembly);
    }
}
