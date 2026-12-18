using HealthTrackingApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthTrackingApp.Data;

/// <summary>The database tables, their relationships and their rules.</summary>
public sealed class HealthDbContext(DbContextOptions<HealthDbContext> options) : DbContext(options)
{
    private const int NameLength = 100;
    private const int NotesLength = 500;

    public DbSet<UserProfile> Users => Set<UserProfile>();

    public DbSet<HealthGoals> Goals => Set<HealthGoals>();

    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();

    public DbSet<ExerciseSession> ExerciseSessions => Set<ExerciseSession>();

    public DbSet<SleepSession> SleepSessions => Set<SleepSession>();

    public DbSet<HeartRateReading> HeartRateReadings => Set<HeartRateReading>();

    public DbSet<StepRecord> StepRecords => Set<StepRecord>();

    public DbSet<WaterRecord> WaterRecords => Set<WaterRecord>();

    public DbSet<WeightRecord> WeightRecords => Set<WeightRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureUser(modelBuilder);
        ConfigureExerciseTypes(modelBuilder);

        ConfigureRecord<StepRecord>(modelBuilder, nameof(StepRecord.RecordedAt));
        ConfigureRecord<WaterRecord>(modelBuilder, nameof(WaterRecord.RecordedAt));
        ConfigureRecord<HeartRateReading>(modelBuilder, nameof(HeartRateReading.RecordedAt));
        ConfigureRecord<WeightRecord>(modelBuilder, nameof(WeightRecord.RecordedAt));
        ConfigureRecord<SleepSession>(modelBuilder, nameof(SleepSession.WakeDateTime));
        ConfigureRecord<ExerciseSession>(modelBuilder, nameof(ExerciseSession.StartedAt));

        // Store these as words, so the tables can be read and a reordered enum cannot change old data.
        modelBuilder.Entity<UserProfile>().Property(user => user.ActivityLevel).HasConversion<string>();
        modelBuilder.Entity<SleepSession>().Property(session => session.Quality).HasConversion<string>();
        modelBuilder.Entity<ExerciseSession>().Property(session => session.Intensity).HasConversion<string>();
    }

    private static void ConfigureUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>().Property(user => user.FullName).HasMaxLength(NameLength);

        // One user has one set of goals.
        modelBuilder.Entity<HealthGoals>()
            .HasOne<UserProfile>()
            .WithOne()
            .HasForeignKey<HealthGoals>(goals => goals.UserId);
    }

    private static void ConfigureExerciseTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExerciseType>(type =>
        {
            type.Property(row => row.Name).HasMaxLength(NameLength);
            type.HasIndex(row => row.Name).IsUnique();
            type.HasData(
                new ExerciseType { Id = 1, Name = "Walking", ImageFile = "walking.png" },
                new ExerciseType { Id = 2, Name = "Running", ImageFile = "running.png" },
                new ExerciseType { Id = 3, Name = "Cycling", ImageFile = "cycling.png" },
                new ExerciseType { Id = 4, Name = "Swimming", ImageFile = "swimming.png" },
                new ExerciseType { Id = 5, Name = "Gym", ImageFile = "gym.png" },
                new ExerciseType { Id = 6, Name = "Football", ImageFile = "football.png" });
        });

        // A type cannot be deleted while a session still uses it.
        modelBuilder.Entity<ExerciseSession>()
            .HasOne<ExerciseType>()
            .WithMany()
            .HasForeignKey(session => session.ExerciseTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    /// <summary>One user has many records. The index keeps the date searches behind the charts fast.</summary>
    private static void ConfigureRecord<TRecord>(ModelBuilder modelBuilder, string dateColumn)
        where TRecord : HealthRecord
    {
        modelBuilder.Entity<TRecord>(table =>
        {
            table.Property<string>(nameof(HealthRecord.Notes)).HasMaxLength(NotesLength);
            table.HasOne<UserProfile>().WithMany().HasForeignKey(nameof(HealthRecord.UserId));
            table.HasIndex(nameof(HealthRecord.UserId), dateColumn);
        });
    }
}