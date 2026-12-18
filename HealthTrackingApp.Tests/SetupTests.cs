using HealthTrackingApp.Data;
using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HealthTrackingApp.Tests;

/// <summary>The first time the app runs, when there is no profile yet.</summary>
public class SetupTests : EmptyDatabaseTest
{
    [Fact]
    public async Task HasProfile_IsTrueOnlyAfterSaving()
    {
        Assert.False(await Data.HasProfileAsync());

        await SaveTestProfileAsync();

        Assert.True(await Data.HasProfileAsync());
    }

    [Fact]
    public async Task Setup_CreatesTheProfileAndOpensHome()
    {
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.FullName = "Sam Byrne";
        viewModel.DateOfBirth = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        viewModel.HeightText = "170";
        viewModel.WeightText = "65";
        viewModel.TargetWeightText = "63.5";
        viewModel.SelectedActivity = viewModel.ActivityLevels[0];

        await viewModel.SaveCommand.ExecuteAsync(null);

        UserProfile user = await Data.GetUserAsync();
        HealthRecord? weight = await Data.GetLatestRecordAsync(HealthMetric.Weight);
        Assert.Equal("Sam Byrne", user.FullName);
        Assert.Equal(65, weight?.Value ?? 0, 3);
        Assert.Equal(AppRoutes.HomeTab, Assert.Single(Navigation.Routes));
    }

    [Fact]
    public async Task Setup_WithNothingFilledIn_ShowsErrorsAndSavesNothing()
    {
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasErrors);
        Assert.False(await Data.HasProfileAsync());
    }

    [Fact]
    public async Task NewProfile_OpensEveryPageWithoutRecords()
    {
        await SaveTestProfileAsync();
        BaseViewModel[] pages =
        [
            new HomeViewModel(Data, Navigation, Dialogs, Clock),
            new ExerciseListViewModel(Data, Navigation, Dialogs, Clock),
            new ProgressViewModel(Data, Navigation, Dialogs, Clock),
            new HistoryViewModel(Data, Navigation, Dialogs, Clock),
            new SleepViewModel(Data, Navigation, Dialogs, Clock),
            new HeartViewModel(Data, Navigation, Dialogs, Clock),
            new ProfileViewModel(Data, Navigation, Dialogs, Clock)
        ];

        foreach (BaseViewModel page in pages)
        {
            await page.LoadCommand.ExecuteAsync(null);
        }

        // A page that fails to load shows a message.
        Assert.Empty(Dialogs.Titles);
    }

    [Fact]
    public async Task SavingTheProfileTwice_UpdatesIt()
    {
        await SaveTestProfileAsync();
        UserProfile user = await Data.GetUserAsync();
        HealthGoals goals = await Data.GetGoalsAsync();
        user.HeightCm = 180;
        goals.DailySteps = 12_000;

        await Data.SaveProfileAsync(user, goals);

        // A second service reads from the database, as if the app had been closed and opened again.
        DatabaseHealthDataService reopened = new(Database);
        Assert.Equal(180, (await reopened.GetUserAsync()).HeightCm, 3);
        Assert.Equal(12_000, (await reopened.GetGoalsAsync()).DailySteps);
    }
}