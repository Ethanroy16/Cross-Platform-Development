using HealthTrackingApp.Services;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Tests;

public class StartupTests : EmptyDatabaseTest
{
    private readonly FakeSettings settings = new();
    private readonly FakeReminders reminders = new();

    [Theory]
    [InlineData(false, AppRoutes.Setup)]
    [InlineData(true, AppRoutes.HomeTab)]
    public async Task Startup_OpensSetupOnlyTheFirstTime(bool hasProfile, string expectedRoute)
    {
        if (hasProfile)
        {
            await SaveTestProfileAsync();
        }

        StartupViewModel viewModel = CreateViewModel(new WorkingDatabase());

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(expectedRoute, Assert.Single(Navigation.Routes));
        Assert.False(viewModel.HasFailed);
    }

    [Fact]
    public async Task Startup_WhenTheDatabaseFails_OffersToTryAgain()
    {
        StartupViewModel viewModel = CreateViewModel(new BrokenDatabase());

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasFailed);
        Assert.Empty(Navigation.Routes);
        Assert.Single(Dialogs.Titles);
    }

    [Fact]
    public async Task Startup_TurnsTheReminderBackOn()
    {
        settings.RemindersEnabled = true;
        StartupViewModel viewModel = CreateViewModel(new WorkingDatabase());

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(settings.ReminderTime, reminders.ActiveTime);
    }

    private StartupViewModel CreateViewModel(IDatabaseInitializer database) =>
        new(database, Data, settings, reminders, Navigation, Dialogs);

    private sealed class WorkingDatabase : IDatabaseInitializer
    {
        public Task InitializeAsync() => Task.CompletedTask;
    }

    private sealed class BrokenDatabase : IDatabaseInitializer
    {
        public Task InitializeAsync() => throw new IOException("The disk is full.");
    }
}