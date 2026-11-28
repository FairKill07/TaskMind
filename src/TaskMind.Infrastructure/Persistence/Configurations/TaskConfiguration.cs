using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMind.Domain.Enums;

namespace TaskMind.Infrastructure.Persistence.Configurations;

public class TaskConfiguration : IEntityTypeConfiguration<Domain.Entities.Task>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Task> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(t => t.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(t => t.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(t => t.Description)
            .HasColumnName("description")
            .HasMaxLength(5000);

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion(
                status => status.ToString().ToLower(),
                value => Enum.Parse<TaskMind.Domain.Enums.TaskStatus>(value, true));

        builder.Property(t => t.Priority)
            .HasColumnName("priority")
            .IsRequired()
            .HasConversion(
                priority => priority.ToString().ToLower(),
                value => Enum.Parse<Priority>(value, true));

        builder.Property(t => t.CategoryId)
            .HasColumnName("category_id")
            .IsRequired(false);

        builder.Property(t => t.DueAt)
            .HasColumnName("due_at")
            .IsRequired(false);

        builder.Property(t => t.EstimatedTimeMinutes)
            .HasColumnName("estimated_time_minutes")
            .IsRequired(false);

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.Property(t => t.CompletedAt)
            .HasColumnName("completed_at")
            .IsRequired(false);

        builder.HasOne<Domain.Entities.User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Domain.Entities.Category>()
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Subtasks)
            .WithOne()
            .HasForeignKey(s => s.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Tags)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "task_tags",
                j => j.HasOne<Domain.Entities.Tag>()
                    .WithMany()
                    .HasForeignKey("tag_id")
                    .OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne<Domain.Entities.Task>()
                    .WithMany()
                    .HasForeignKey("task_id")
                    .OnDelete(DeleteBehavior.Cascade));
    }
}
