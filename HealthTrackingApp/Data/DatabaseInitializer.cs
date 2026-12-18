using HealthTrackingApp.Services;
using Microsoft.EntityFrameworkCore;

namespace HealthTrackingApp.Data;

/// <summary>Creates the database file and its tables the first time the app runs.</summary>
public sealed class DatabaseInitializer(IDbContextFactory<HealthDbContext> contextFactory) : IDatabaseInitializer
{
    /// <summary>Runs in the background, so the first page can show that the app is starting.</summary>
    public Task InitializeAsync() => Task.Run(() =>
    {
        using HealthDbContext context = contextFactory.CreateDbContext();
        context.Database.EnsureCreated();
    });
}