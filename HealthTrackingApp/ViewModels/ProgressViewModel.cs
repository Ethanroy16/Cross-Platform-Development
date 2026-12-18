using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>This week's totals against the user's goals, with a way into each metric's history.</summary>
public sealed class ProgressViewModel : BaseViewModel
{
    private static readonly HealthMetric[] LinkedMetrics = Enum.GetValues<HealthMetric>();

    private readonly IHealthDataService data;
    private readonly INavigationService navigation;
    private readonly TimeProvider clock;

    public ProgressViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.navigation = navigation;
        this.clock = clock;

        RecordStepsCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.RecordFor(HealthMetric.Steps)));
        RecordWaterCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.RecordFor(HealthMetric.Water)));
    }

    public IAsyncRelayCommand RecordStepsCommand { get; }

    public IAsyncRelayCommand RecordWaterCommand { get; }

    public string StepsTotal { get; private set => SetProperty(ref field, value); } = string.Empty;

    public double StepsProgress { get; private set => SetProperty(ref field, value); }

    public string StepsGoalText { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string ExerciseTotal { get; private set => SetProperty(ref field, value); } = string.Empty;

    public double ExerciseProgress { get; private set => SetProperty(ref field, value); }

    public string ExerciseGoalText { get; private set => SetProperty(ref field, value); } = string.Empty;

    public IReadOnlyList<MetricLink> Metrics { get; private set => SetProperty(ref field, value); } = [];

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;
        HealthGoals goals = await data.GetGoalsAsync();

        double steps = await SumLastWeekAsync(HealthMetric.Steps, today);
        double minutes = await SumLastWeekAsync(HealthMetric.Exercise, today);
        double weeklyStepGoal = goals.DailySteps * (double)HealthCalculator.DaysInWeek;

        StepsTotal = $"{steps:N0}";
        StepsProgress = HealthCalculator.GoalProgress(steps, weeklyStepGoal);
        StepsGoalText = $"{StepsProgress:P0} of {weeklyStepGoal:N0} steps ({goals.DailySteps:N0} per day)";

        ExerciseTotal = HealthCalculator.FormatDuration(TimeSpan.FromMinutes(minutes));
        ExerciseProgress = HealthCalculator.GoalProgress(minutes, goals.WeeklyExerciseMinutes);
        ExerciseGoalText = $"{ExerciseProgress:P0} of {goals.WeeklyExerciseMinutes:N0} minutes";

        List<MetricLink> links = [];

        foreach (HealthMetric metric in LinkedMetrics)
        {
            links.Add(await CreateLinkAsync(metric, today));
        }

        Metrics = links;
    }

    private async Task<double> SumLastWeekAsync(HealthMetric metric, DateTime today)
    {
        IReadOnlyList<HealthRecord> records = await data.GetRecordsAsync(
            metric, today.AddDays(1 - HealthCalculator.DaysInWeek), today.AddDays(1));

        return records.Sum(record => record.Value);
    }

    private async Task<MetricLink> CreateLinkAsync(HealthMetric metric, DateTime today)
    {
        MetricInfo info = MetricInfo.For(metric);
        HealthRecord? latest = await data.GetLatestRecordAsync(metric);
        string summary = latest is null
            ? "No records yet"
            : $"{HealthCalculator.DescribeDay(latest.OccurredAt, today)}: {info.Format(latest.Value)}";

        return new MetricLink(
            info.Name, summary, CreateCommand(() => navigation.GoToAsync(AppRoutes.HistoryFor(metric))));
    }
}