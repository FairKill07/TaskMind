using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMind.Domain.Entities;
using TaskMind.Domain.Enums;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Infrastructure.Persistence.Configurations;

public class AppearanceSettingsConfiguration : IEntityTypeConfiguration<AppearanceSettings>
{
    public void Configure(EntityTypeBuilder<AppearanceSettings> builder)
    {
        builder.ToTable("appearance_settings");

        builder.HasKey(a => a.UserId);

        builder.Property(a => a.UserId)
            .HasColumnName("user_id")
            .ValueGeneratedNever();

        builder.Property(a => a.Theme)
            .HasColumnName("theme")
            .IsRequired()
            .HasConversion(
                theme => theme.ToString().ToLower(),
                value => Enum.Parse<Theme>(value, true));

        builder.OwnsOne(a => a.AccentColor, color =>
        {
            color.Property(co => co.Value)
                .HasColumnName("accent_color")
                .HasMaxLength(50)
                .IsRequired();
        });

        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<AppearanceSettings>(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
