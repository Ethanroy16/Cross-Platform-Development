using HealthTrackingApp.Models;
using HealthTrackingApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HealthTrackingApp.Data;

/// <summary>Keeps the user's data in the SQLite database. The app has one profile per device.</summary>
public sealed class DatabaseHealthDataService(IDbContextFactory<HealthDbContext> contextFactory) : IHealthDataService
{
    public async Task<bool> HasProfileAsync()
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.Users.AnyAsync();
    }

    public async Task<UserProfile> GetUserAsync()
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.Users.AsNoTracking().SingleAsync();
    }

    public async Task<HealthGoals> GetGoalsAsync()
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.Goals.AsNoTracking().SingleAsync();
    }

    public async Task SaveProfileAsync(UserProfile user, HealthGoals goals)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();

        // Both rows are saved or neither is, so there can never be a profile without goals.
        await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync();
        UserProfile? storedUser = await context.Users.SingleOrDefaultAsync();

        if (storedUser is null)
        {
            // The first save gives the user an id for the goals to point at.
            context.Users.Add(user);
            await context.SaveChangesAsync();
            goals.UserId = user.Id;
            context.Goals.Add(goals);
        }
        else
        {
            // Keep the keys of the stored rows and copy everything else over them.
            HealthGoals storedGoals = await context.Goals.SingleAsync();
            user.Id = storedUser.Id;
            goals.Id = storedGoals.Id;
            goals.UserId = storedUser.Id;
            context.Entry(storedUser).CurrentValues.SetValues(user);
            context.Entry(storedGoals).CurrentValues.SetValues(goals);
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task<IReadOnlyList<ExerciseType>> GetExerciseTypesAsync()
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.ExerciseTypes.AsNoTracking().OrderBy(type => type.Id).ToListAsync();
    }

    public Task<IReadOnlyList<HealthRecord>> GetRecordsAsync(HealthMetric metric, DateTime from, DateTime to) =>
        ReadRecordsAsync(metric, from, to, int.MaxValue);

    public async Task<HealthRecord?> GetLatestRecordAsync(HealthMetric metric)
    {
        IReadOnlyList<HealthRecord> newest =
            await ReadRecordsAsync(metric, DateTime.MinValue, DateTime.MaxValue, 1);

        return newest.Count > 0 ? newest[0] : null;
    }

    public async Task<HealthRecord?> GetRecordAsync(HealthMetric metric, int id)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();

        HealthRecord? record = metric switch
        {
            HealthMetric.Steps => await context.StepRecords.FindAsync(id),
            HealthMetric.Water => await context.WaterRecords.FindAsync(id),
            HealthMetric.HeartRate => await context.HeartRateReadings.FindAsync(id),
            HealthMetric.Weight => await context.WeightRecords.FindAsync(id),
            HealthMetric.Sleep => await context.SleepSessions.FindAsync(id),
            HealthMetric.Exercise => await context.ExerciseSessions.FindAsync(id),
            _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unknown health metric.")
        };

        return record;
    }

    public Task AddRecordAsync(HealthRecord record) => AddRecordsAsync([record]);

    public async Task AddRecordsAsync(IReadOnlyCollection<HealthRecord> records)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        int userId = await GetUserIdAsync(context);

        foreach (HealthRecord record in records)
        {
            record.UserId = userId;
        }

        context.AddRange(records);
        await context.SaveChangesAsync();
    }

    public async Task UpdateRecordAsync(HealthRecord record)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        record.UserId = await GetUserIdAsync(context);
        context.Update(record);
        await context.SaveChangesAsync();
    }

    public async Task DeleteRecordAsync(HealthRecord record)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();
        context.Remove(record);
        await context.SaveChangesAsync();
    }

    private static Task<int> GetUserIdAsync(HealthDbContext context) =>
        context.Users.Select(user => user.Id).SingleAsync();

    private static IQueryable<TRecord> FilterMeasurements<TRecord>(
        IQueryable<TRecord> records, DateTime from, DateTime to)
        where TRecord : MeasurementRecord =>
        records
            .Where(record => record.RecordedAt >= from && record.RecordedAt < to)
            .OrderByDescending(record => record.RecordedAt)
            .ThenByDescending(record => record.Id);

    private static async Task<IReadOnlyList<HealthRecord>> ReadNewestAsync<TRecord>(
        IQueryable<TRecord> records, int limit)
        where TRecord : HealthRecord
    {
        List<TRecord> list = await records.Take(limit).AsNoTracking().ToListAsync();
        return list;
    }

    /// <summary>Reads the newest records first, stopping at the limit.</summary>
    private async Task<IReadOnlyList<HealthRecord>> ReadRecordsAsync(
        HealthMetric metric, DateTime from, DateTime to, int limit)
    {
        await using HealthDbContext context = await contextFactory.CreateDbContextAsync();

        return metric switch
        {
            HealthMetric.Steps => await ReadNewestAsync(FilterMeasurements(context.StepRecords, from, to), limit),
            HealthMetric.Water => await ReadNewestAsync(FilterMeasurements(context.WaterRecords, from, to), limit),
            HealthMetric.HeartRate =>
                await ReadNewestAsync(FilterMeasurements(context.HeartRateReadings, from, to), limit),
            HealthMetric.Weight => await ReadNewestAsync(FilterMeasurements(context.WeightRecords, from, to), limit),
            HealthMetric.Sleep =>
                await ReadNewestAsync(
                    context.SleepSessions
                        .Where(sleep => sleep.WakeDateTime >= from && sleep.WakeDateTime < to)
                        .OrderByDescending(sleep => sleep.WakeDateTime),
                    limit),
            HealthMetric.Exercise =>
                await ReadNewestAsync(
                    context.ExerciseSessions
                        .Where(exercise => exercise.StartedAt >= from && exercise.StartedAt < to)
                        .OrderByDescending(exercise => exercise.StartedAt),
                    limit),
            _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unknown health metric.")
        };
    }
}