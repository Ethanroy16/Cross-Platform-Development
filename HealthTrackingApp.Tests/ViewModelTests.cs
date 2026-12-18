using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Tests;

public class ViewModelTests : ProfileTest
{
    [Fact]
    public async Task EditProfile_WithLettersInTheStepGoal_ShowsAnErrorAndSavesNothing()
    {
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.StepGoalText = "10000asdas d";

        await viewModel.SaveCommand.ExecuteAsync(null);

        HealthGoals goals = await Data.GetGoalsAsync();
        Assert.True(viewModel.HasErrors);
        Assert.Empty(Dialogs.Titles);
        Assert.Empty(Navigation.Routes);
        Assert.Equal(10_000, goals.DailySteps);
    }

    [Fact]
    public async Task EditProfile_WithValidValues_SavesTheGoal()
    {
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.StepGoalText = "12000";

        await viewModel.SaveCommand.ExecuteAsync(null);

        HealthGoals goals = await Data.GetGoalsAsync();
        Assert.False(viewModel.HasErrors);
        Assert.Equal(12_000, goals.DailySteps);
        Assert.Equal(AppRoutes.Back, Assert.Single(Navigation.Routes));
    }

    [Theory]
    [InlineData("sam@example.com", "sam@example.com", true)]
    [InlineData("", "", false)]
    public async Task EditProfile_WithAnEmailOrNone_ShowsItOnTheProfile(
        string typedEmail, string shownEmail, bool isShown)
    {
        EditProfileViewModel editor = new(Data, Navigation, Dialogs, Clock);
        await editor.LoadCommand.ExecuteAsync(null);
        editor.Email = typedEmail;
        await editor.SaveCommand.ExecuteAsync(null);

        ProfileViewModel profile = new(Data, Navigation, Dialogs, Clock);
        await profile.LoadCommand.ExecuteAsync(null);

        Assert.False(editor.HasErrors);
        Assert.Equal(shownEmail, profile.Email);
        Assert.Equal(isShown, profile.HasEmail);
    }

    [Fact]
    public async Task EditProfile_WithAnInvalidEmail_ShowsAnError()
    {
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.Email = "not an email";

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasErrors);
        Assert.Empty(Navigation.Routes);
    }

    [Fact]
    public async Task EditProfile_WithANewWeight_KeepsTheOldOneInTheHistory()
    {
        DateTime today = FixedClock.Now.Date;
        IReadOnlyList<HealthRecord> before =
            await Data.GetRecordsAsync(HealthMetric.Weight, today.AddDays(-30), today.AddDays(1));
        EditProfileViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        viewModel.WeightText = "71";

        await viewModel.SaveCommand.ExecuteAsync(null);

        IReadOnlyList<HealthRecord> after =
            await Data.GetRecordsAsync(HealthMetric.Weight, today.AddDays(-30), today.AddDays(1));
        Assert.Equal(before.Count + 1, after.Count);
        Assert.Equal(71, after[0].Value, 3);
    }

    [Fact]
    public async Task RecordMetric_WithAValidHeartRate_SavesIt()
    {
        RecordMetricViewModel viewModel = new(Data, Navigation, Dialogs, Clock)
        {
            Metric = HealthMetric.HeartRate,
            ValueText = "68"
        };

        await viewModel.SaveCommand.ExecuteAsync(null);

        HealthRecord? latest = await Data.GetLatestRecordAsync(HealthMetric.HeartRate);
        Assert.NotNull(latest);
        Assert.Equal(68, latest.Value, 3);
    }

    [Fact]
    public async Task RecordMetric_InTheFuture_ShowsAnError()
    {
        RecordMetricViewModel viewModel = new(Data, Navigation, Dialogs, Clock)
        {
            Metric = HealthMetric.Water,
            ValueText = "500",
            Date = FixedClock.Now.Date.AddDays(1)
        };

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasErrors);
        Assert.Empty(Navigation.Routes);
    }

    [Fact]
    public async Task RecordSleep_WithTheWrongDate_ShowsAnError()
    {
        RecordSleepViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        viewModel.SelectedQuality = viewModel.Qualities[0];
        viewModel.SleepDate = viewModel.SleepDate?.AddDays(-1);

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasErrors);
        Assert.Empty(Navigation.Routes);
    }

    [Fact]
    public async Task AddExercise_WithNothingChosen_ShowsAnError()
    {
        AddExerciseViewModel viewModel = new(Data, Navigation, Dialogs, Clock);

        await viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasErrors);
        Assert.Empty(Navigation.Routes);
    }

    [Fact]
    public async Task History_ForThirtyDays_ShowsThirtyPoints()
    {
        HistoryViewModel viewModel = new(Data, Navigation, Dialogs, Clock) { Metric = HealthMetric.Steps };

        viewModel.IsWeek = false;
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal("Steps history", viewModel.Title);
        Assert.Equal(30, viewModel.Points.Count);
    }

    [Fact]
    public async Task Home_ShowsTodaysSampleSteps()
    {
        HomeViewModel viewModel = new(Data, Navigation, Dialogs, Clock);

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal($"{8450:N0}", viewModel.StepsTile.Value);
        Assert.Equal(7, viewModel.WeeklySteps.Count);
        Assert.Equal("Keep going!", viewModel.StepsMessageTitle);
    }
}