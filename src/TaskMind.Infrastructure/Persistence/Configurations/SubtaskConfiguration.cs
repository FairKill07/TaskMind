using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMind.Domain.Entities;

namespace TaskMind.Infrastructure.Persistence.Configurations;

public class SubtaskConfiguration : IEntityTypeConfiguration<Subtask>
{
    public void Configure(EntityTypeBuilder<Subtask> builder)
    {
        builder.ToTable("subtasks");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(s => s.TaskId)
            .HasColumnName("task_id")
            .IsRequired();

        builder.Property(s => s.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.IsCompleted)
            .HasColumnName("is_completed")
            .IsRequired();

        builder.Property(s => s.Position)
            .HasColumnName("position")
            .IsRequired();
    }
}
