using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The latest heart rate and this week's readings.</summary>
public sealed class HeartViewModel : BaseViewModel
{
    private readonly IHealthDataService data;
    private readonly TimeProvider clock;

    public HeartViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.clock = clock;
        RecordCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.RecordFor(HealthMetric.HeartRate)));
        HistoryCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.HistoryFor(HealthMetric.HeartRate)));
    }

    public IAsyncRelayCommand RecordCommand { get; }

    public IAsyncRelayCommand HistoryCommand { get; }

    public MetricTile Latest { get; private set => SetProperty(ref field, value); } = MetricTile.Empty;

    public IReadOnlyList<HistoryItem> Recent { get; private set => SetProperty(ref field, value); } = [];

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;
        IReadOnlyList<HealthRecord> records = await data.GetRecordsAsync(
            HealthMetric.HeartRate, today.AddDays(1 - HealthCalculator.DaysInWeek), today.AddDays(1));

        Recent = records.Select(record => HistoryItem.From(record, today)).ToList();
        Latest = records.Count == 0
            ? MetricTile.Empty
            : new(Recent[0].Value, Recent[0].When, $"7 day average: {records.Average(record => record.Value):0} bpm");
    }
}