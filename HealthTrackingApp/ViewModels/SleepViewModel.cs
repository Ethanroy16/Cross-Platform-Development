using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>Last night's sleep, the sleep goal and recent nights.</summary>
public sealed class SleepViewModel : BaseViewModel
{
    private readonly IHealthDataService data;
    private readonly TimeProvider clock;

    public SleepViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.clock = clock;
        RecordCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.RecordSleep));
        HistoryCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.HistoryFor(HealthMetric.Sleep)));
    }

    public IAsyncRelayCommand RecordCommand { get; }

    public IAsyncRelayCommand HistoryCommand { get; }

    public MetricTile Latest { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public double GoalProgress { get; private set => SetProperty(ref field, value); }

    public string GoalText { get; private set => SetProperty(ref field, value); } = string.Empty;

    public IReadOnlyList<HistoryItem> Recent { get; private set => SetProperty(ref field, value); } = [];

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;
        HealthGoals goals = await data.GetGoalsAsync();
        IReadOnlyList<HealthRecord> records = await data.GetRecordsAsync(
            HealthMetric.Sleep, today.AddDays(1 - HealthCalculator.DaysInWeek), today.AddDays(1));
        SleepSession? latest = records.OfType<SleepSession>().FirstOrDefault();

        Latest = latest is null
            ? MetricTile.Empty
            : new(
                HealthCalculator.FormatDuration(latest.Duration),
                HealthCalculator.DescribeDay(latest.WakeDateTime, today),
                $"{latest.SleepDateTime:t} to {latest.WakeDateTime:t}");
        GoalProgress = HealthCalculator.GoalProgress(latest?.Value ?? 0, goals.SleepHours);
        GoalText = $"{GoalProgress:P0} of your {goals.SleepHours:0.#} hour goal";
        Recent = records.Select(record => HistoryItem.From(record, today)).ToList();
    }
}