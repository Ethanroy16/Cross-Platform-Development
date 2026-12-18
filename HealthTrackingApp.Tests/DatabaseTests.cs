using HealthTrackingApp.Data;
using HealthTrackingApp.Models;

namespace HealthTrackingApp.Tests;

public class DatabaseTests : ProfileTest
{
    private static readonly DateTime Today = FixedClock.Now.Date;

    [Theory]
    [InlineData(HealthMetric.Steps)]
    [InlineData(HealthMetric.Water)]
    [InlineData(HealthMetric.HeartRate)]
    [InlineData(HealthMetric.Weight)]
    [InlineData(HealthMetric.Sleep)]
    [InlineData(HealthMetric.Exercise)]
    public async Task GetRecords_ReturnsTheRightMetric_NewestFirst(HealthMetric metric)
    {
        IReadOnlyList<HealthRecord> records =
            await Data.GetRecordsAsync(metric, Today.AddDays(-29), Today.AddDays(1));

        Assert.NotEmpty(records);
        Assert.All(records, record => Assert.Equal(metric, record.Metric));
        Assert.Equal(records.OrderByDescending(record => record.OccurredAt), records);
    }

    [Fact]
    public async Task SleepSession_IsStoredInFull()
    {
        SleepSession saved = new()
        {
            SleepDateTime = Today.AddHours(1),
            WakeDateTime = Today.AddHours(9),
            Quality = SleepQuality.Excellent,
            NightAwakenings = 2,
            HadNap = true,
            CaffeineDrinks = 1,
            Notes = "Slept well"
        };
        await Data.AddRecordAsync(saved);

        // A second service reads from the database, as if the app had been closed and opened again.
        DatabaseHealthDataService reopened = new(Database);
        SleepSession? loaded = await reopened.GetLatestRecordAsync(HealthMetric.Sleep) as SleepSession;

        Assert.NotNull(loaded);
        Assert.Equal(saved.SleepDateTime, loaded.SleepDateTime);
        Assert.Equal(saved.WakeDateTime, loaded.WakeDateTime);
        Assert.Equal(saved.Quality, loaded.Quality);
        Assert.Equal(saved.NightAwakenings, loaded.NightAwakenings);
        Assert.True(loaded.HadNap);
        Assert.Equal(saved.CaffeineDrinks, loaded.CaffeineDrinks);
        Assert.Equal(saved.Notes, loaded.Notes);
    }
}