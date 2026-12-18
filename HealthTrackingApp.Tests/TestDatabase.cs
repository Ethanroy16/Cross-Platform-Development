using HealthTrackingApp.Data;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HealthTrackingApp.Tests;

/// <summary>A real SQLite database that lives in memory and disappears after the test.</summary>
public sealed class TestDatabase : IDbContextFactory<HealthDbContext>, IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly DbContextOptions<HealthDbContext> options;

    public TestDatabase()
    {
        // The database exists for as long as this connection stays open.
        connection.Open();
        options = new DbContextOptionsBuilder<HealthDbContext>().UseSqlite(connection).Options;

        using HealthDbContext context = CreateDbContext();
        context.Database.EnsureCreated();
    }

    public HealthDbContext CreateDbContext() => new(options);

    public void Dispose() => connection.Dispose();
}

/// <summary>Gives each test a new, empty database.</summary>
public abstract class EmptyDatabaseTest : IDisposable
{
    protected EmptyDatabaseTest()
    {
        Data = new DatabaseHealthDataService(Database);
    }

    protected TestDatabase Database { get; } = new();

    protected DatabaseHealthDataService Data { get; }

    protected FixedClock Clock { get; } = new();

    protected FakeNavigation Navigation { get; } = new();

    protected FakeDialogs Dialogs { get; } = new();

    public void Dispose()
    {
        Database.Dispose();
        GC.SuppressFinalize(this);
    }

    protected Task SaveTestProfileAsync() => Data.SaveProfileAsync(
        new UserProfile
        {
            FullName = "Alex Morgan",
            DateOfBirth = new DateTime(2005, 3, 14, 0, 0, 0, DateTimeKind.Utc),
            HeightCm = 178,
            ActivityLevel = ActivityLevel.ModeratelyActive
        },
        new HealthGoals());
}

/// <summary>Gives each test a new database with a profile and the sample records.</summary>
public abstract class ProfileTest : EmptyDatabaseTest, IAsyncLifetime
{
    public async Task InitializeAsync()
    {
        await SaveTestProfileAsync();
        await Data.AddRecordsAsync(SampleData.CreateRecords(FixedClock.Now));
    }

    public Task DisposeAsync() => Task.CompletedTask;
}