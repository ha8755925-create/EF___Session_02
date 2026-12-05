using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrganizerProfile
{
    public int Id { get; set; }
    public string? Biography { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}

public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
{
    public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
    {
        builder.ToTable("OrganizerProfiles");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Biography).HasMaxLength(500);
        builder.Property(p => p.Website).HasMaxLength(300);
        builder.Property(p => p.LogoUrl).HasMaxLength(300);

        builder.HasOne(p => p.Organizer)
               .WithOne(o => o.Profile)
               .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
