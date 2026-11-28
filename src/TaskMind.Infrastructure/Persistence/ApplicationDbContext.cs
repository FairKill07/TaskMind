using Microsoft.EntityFrameworkCore;
using TaskMind.Domain.Entities;

namespace TaskMind.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<AssistantTurn> AssistantTurns => Set<AssistantTurn>();
    public DbSet<AssistantThread> AssistantThreads => Set<AssistantThread>();
    public DbSet<AssistantAction> AssistantActions => Set<AssistantAction>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Domain.Entities.Task> Tasks => Set<Domain.Entities.Task>();
    public DbSet<Subtask> Subtasks => Set<Subtask>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<AppearanceSettings> AppearanceSettings => Set<AppearanceSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.Entity<AssistantTurn>().HasOne<User>().WithMany().HasForeignKey(t => t.UserId);
        modelBuilder.Entity<AssistantThread>().HasOne<User>().WithMany().HasForeignKey(t=>t.UserId);
        modelBuilder.Entity<AssistantTurn>().HasOne<AssistantThread>().WithMany().HasForeignKey(t=>t.ThreadId);
        modelBuilder.Entity<AssistantTurn>().HasIndex(t=>new {t.ThreadId,t.Id});
        modelBuilder.Entity<AssistantTurn>().HasIndex(t => new { t.ThreadId, t.ClientMessageId }).IsUnique();
        modelBuilder.Entity<AssistantTurn>().HasIndex(t => new { t.UserId, t.Id });
        modelBuilder.Entity<AssistantAction>().HasOne(a => a.Turn).WithMany(t => t.Actions).HasForeignKey(a => a.TurnId);
    }

    public override int SaveChanges()
    {
        ConvertDatesToUtc();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ConvertDatesToUtc();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ConvertDatesToUtc()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            foreach (var property in entry.Properties)
            {
                if (property.Metadata.ClrType == typeof(DateTime))
                {
                    var value = (DateTime?)property.CurrentValue;
                    if (value.HasValue && value.Value.Kind == DateTimeKind.Local)
                    {
                        property.CurrentValue = value.Value.ToUniversalTime();
                    }
                    else if (value.HasValue && value.Value.Kind == DateTimeKind.Unspecified)
                    {
                        property.CurrentValue = DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
                    }
                }
                else if (property.Metadata.ClrType == typeof(DateTime?))
                {
                    var value = (DateTime?)property.CurrentValue;
                    if (value.HasValue && value.Value.Kind == DateTimeKind.Local)
                    {
                        property.CurrentValue = value.Value.ToUniversalTime();
                    }
                    else if (value.HasValue && value.Value.Kind == DateTimeKind.Unspecified)
                    {
                        property.CurrentValue = DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
                    }
                }
            }
        }
    }
}
