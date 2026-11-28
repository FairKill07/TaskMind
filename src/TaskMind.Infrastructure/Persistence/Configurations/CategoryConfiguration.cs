using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMind.Domain.Entities;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnName("name");

        builder.HasIndex(c => c.Name)
            .IsUnique();

        // Color as owned type
        builder.OwnsOne(c => c.Color, color =>
        {
            color.Property(c => c.Value)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("color");
        });

        // Seed data
        builder.HasData(
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
                Name = "Design"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
                Name = "Development"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
                Name = "Analytics"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
                Name = "Mobile"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000005"),
                Name = "Backend"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000006"),
                Name = "Thesis"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000007"),
                Name = "Classes"
            },
            new
            {
                Id = Guid.Parse("10000000-0000-0000-0000-000000000008"),
                Name = "Sport"
            }
        );

        // Seed Color values (owned type)
        builder.OwnsOne(c => c.Color).HasData(
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000001"), Value = "Blue" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000002"), Value = "Green" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000003"), Value = "Purple" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000004"), Value = "Orange" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000005"), Value = "Indigo" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000006"), Value = "Red" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000007"), Value = "Yellow" },
            new { CategoryId = Guid.Parse("10000000-0000-0000-0000-000000000008"), Value = "Teal" }
        );
    }
}