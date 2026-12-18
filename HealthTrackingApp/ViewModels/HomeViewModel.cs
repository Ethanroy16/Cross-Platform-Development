using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>Today's summary shown on the Health overview page.</summary>
public sealed class HomeViewModel : BaseViewModel
{
    private const int GlassOfWaterMl = 250;

    private readonly IHealthDataService data;
    private readonly TimeProvider clock;
    private HealthRecord? lastQuickAdd;

    public HomeViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.clock = clock;

        OpenProfileCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.Profile));
        OpenStepsCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.HistoryFor(HealthMetric.Steps)));
        OpenWaterCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.HistoryFor(HealthMetric.Water)));
        OpenSleepCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.SleepTab));
        OpenHeartCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.HeartTab));
        AddWaterCommand = CreateCommand(AddWaterAsync);
        UndoWaterCommand = CreateCommand(UndoWaterAsync);
    }

    public IAsyncRelayCommand OpenProfileCommand { get; }

    public IAsyncRelayCommand OpenStepsCommand { get; }

    public IAsyncRelayCommand OpenWaterCommand { get; }

    public IAsyncRelayCommand OpenSleepCommand { get; }

    public IAsyncRelayCommand OpenHeartCommand { get; }

    /// <summary>Records one glass of water without opening a form.</summary>
    public IAsyncRelayCommand AddWaterCommand { get; }

    public IAsyncRelayCommand UndoWaterCommand { get; }

    public string AddWaterText { get; } = $"💧 Add {GlassOfWaterMl} ml of water";

    /// <summary>True straight after a quick add, so a wrong tap is easy to put right.</summary>
    public bool CanUndoWater { get; private set => SetProperty(ref field, value); }

    public string Greeting { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string GoalsMetText { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string OverallProgressText { get; private set => SetProperty(ref field, value); } = string.Empty;

    public MetricTile StepsTile { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public MetricTile WaterTile { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public MetricTile SleepTile { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public MetricTile HeartTile { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public IReadOnlyList<ChartPoint> WeeklySteps { get; private set => SetProperty(ref field, value); } = [];

    public string WeeklyStepsTotal { get; private set => SetProperty(ref field, value); } = string.Empty;

    /// <summary>The chart in words, for screen readers.</summary>
    public string ChartDescription { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string StepsMessageTitle { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string StepsMessage { get; private set => SetProperty(ref field, value); } = string.Empty;

    protected override async Task LoadAsync()
    {
        // The record may have been changed on another page since it was added.
        RememberQuickAdd(null);

        DateTime now = clock.GetLocalNow().DateTime;
        DateTime today = now.Date;
        DateTime tomorrow = today.AddDays(1);

        HealthGoals goals = await data.GetGoalsAsync();
        IReadOnlyList<HealthRecord> week = await data.GetRecordsAsync(
            HealthMetric.Steps, today.AddDays(1 - HealthCalculator.DaysInWeek), tomorrow);
        IReadOnlyList<HealthRecord> water = await data.GetRecordsAsync(HealthMetric.Water, today, tomorrow);
        IReadOnlyList<HealthRecord> sleep = await data.GetRecordsAsync(HealthMetric.Sleep, today, tomorrow);
        HealthRecord? heart = await data.GetLatestRecordAsync(HealthMetric.HeartRate);

        double stepsToday = week.Where(record => record.OccurredAt >= today).Sum(record => record.Value);
        double waterToday = water.Sum(record => record.Value);
        double hoursSlept = sleep.Sum(record => record.Value);

        await ShowGreetingAsync(now);
        ShowTiles(goals, stepsToday, waterToday, hoursSlept);
        ShowHeartTile(heart, today);
        ShowOverallProgress(
            HealthCalculator.GoalProgress(stepsToday, goals.DailySteps),
            HealthCalculator.GoalProgress(waterToday, goals.DailyWaterMl),
            HealthCalculator.GoalProgress(hoursSlept, goals.SleepHours));
        ShowStepsChart(week, today);
        ShowStepsMessage(goals.DailySteps - stepsToday);
    }

    private async Task AddWaterAsync()
    {
        WaterRecord glass = new() { RecordedAt = clock.GetLocalNow().DateTime, AmountMl = GlassOfWaterMl };

        await data.AddRecordAsync(glass);
        await LoadAsync();
        RememberQuickAdd(glass);
    }

    private async Task UndoWaterAsync()
    {
        if (lastQuickAdd is not null)
        {
            await data.DeleteRecordAsync(lastQuickAdd);
            await LoadAsync();
        }
    }

    private void RememberQuickAdd(HealthRecord? record)
    {
        lastQuickAdd = record;
        CanUndoWater = record is not null;
    }

    private async Task ShowGreetingAsync(DateTime now)
    {
        UserProfile user = await data.GetUserAsync();
        Greeting = $"{HealthCalculator.Greeting(now)}, {user.FullName}. Here is a summary of your health today.";
    }

    private void ShowTiles(HealthGoals goals, double steps, double water, double hoursSlept)
    {
        double waterGoalLitres = goals.DailyWaterMl / 1000.0;

        StepsTile = new(
            $"{steps:N0}",
            "steps today",
            $"{HealthCalculator.GoalProgress(steps, goals.DailySteps):P0} of goal");
        WaterTile = new(
            MetricInfo.For(HealthMetric.Water).Format(water),
            $"of {waterGoalLitres:0.0#} L goal",
            $"{HealthCalculator.GoalProgress(water, goals.DailyWaterMl):P0} of goal");
        SleepTile = new(
            MetricInfo.For(HealthMetric.Sleep).Format(hoursSlept),
            "last night",
            $"{HealthCalculator.GoalProgress(hoursSlept, goals.SleepHours):P0} of goal");
    }

    /// <summary>Shows the number and its date only. The app does not judge whether a reading is healthy.</summary>
    private void ShowHeartTile(HealthRecord? heart, DateTime today)
    {
        HeartTile = heart is null
            ? MetricTile.Empty
            : new(
                MetricInfo.For(HealthMetric.HeartRate).Format(heart.Value),
                "latest reading",
                HealthCalculator.DescribeDay(heart.OccurredAt, today));
    }

    private void ShowOverallProgress(params double[] progress)
    {
        OverallProgressText = $"{progress.Average():P0}";
        GoalsMetText = $"{progress.Count(value => value >= 1)} of {progress.Length} daily goals reached";
    }

    private void ShowStepsChart(IReadOnlyList<HealthRecord> week, DateTime today)
    {
        WeeklySteps = HealthCalculator.BuildDailySeries(
            week, MetricInfo.For(HealthMetric.Steps), today, HealthCalculator.DaysInWeek);
        WeeklyStepsTotal = $"{week.Sum(record => record.Value):N0}";
        ChartDescription = $"Line chart of steps over the last 7 days. Total {WeeklyStepsTotal} steps.";
    }

    private void ShowStepsMessage(double stepsLeft)
    {
        bool goalReached = stepsLeft <= 0;

        StepsMessageTitle = goalReached ? "Goal reached!" : "Keep going!";
        StepsMessage = goalReached
            ? "You have reached your step goal for today."
            : $"You are {stepsLeft:N0} steps away from your daily goal.";
    }
}