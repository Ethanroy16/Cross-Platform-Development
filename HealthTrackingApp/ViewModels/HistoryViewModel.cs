using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The trend chart and the list of past records for one metric.</summary>
public sealed class HistoryViewModel : BaseViewModel
{
    private const int DaysInMonth = 30;

    private readonly IHealthDataService data;
    private readonly INavigationService navigation;
    private readonly TimeProvider clock;

    public HistoryViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.navigation = navigation;
        this.clock = clock;
        RecordCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.RecordFor(Metric)));
    }

    public IAsyncRelayCommand RecordCommand { get; }

    /// <summary>The metric to show. Set by the page from the route, then loads the data.</summary>
    public HealthMetric Metric
    {
        get;
        set
        {
            field = value;
            Title = $"{MetricInfo.For(value).Name} history";
            LoadCommand.Execute(null);
        }
    }

    public string Title { get; private set => SetProperty(ref field, value); } = "History";

    /// <summary>True shows the last 7 days, false shows the last 30.</summary>
    public bool IsWeek
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                LoadCommand.Execute(null);
            }
        }
    } = true;

    public IReadOnlyList<ChartPoint> Points { get; private set => SetProperty(ref field, value); } = [];

    public IReadOnlyList<HistoryItem> Items { get; private set => SetProperty(ref field, value); } = [];

    public string Summary { get; private set => SetProperty(ref field, value); } = string.Empty;

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;
        HealthMetric metric = Metric;
        bool isWeek = IsWeek;
        int days = isWeek ? HealthCalculator.DaysInWeek : DaysInMonth;
        MetricInfo info = MetricInfo.For(metric);

        IReadOnlyList<HealthRecord> records = await data.GetRecordsAsync(
            metric, today.AddDays(1 - days), today.AddDays(1));

        Points = HealthCalculator.BuildDailySeries(records, info, today, days);
        Items = records.Select(record => CreateItem(record, today)).ToList();
        Summary = Summarise(records, info, days);

        // The user may have picked something else while the data was loading.
        if (metric != Metric || isWeek != IsWeek)
        {
            await LoadAsync();
        }
    }

    private HistoryItem CreateItem(HealthRecord record, DateTime today) =>
        HistoryItem.From(record, today) with
        {
            EditCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.EditFor(record))),
            DeleteCommand = CreateCommand(() => DeleteAsync(record))
        };

    private async Task DeleteAsync(HealthRecord record)
    {
        if (await ConfirmDeleteAsync())
        {
            await data.DeleteRecordAsync(record);
            await LoadAsync();
        }
    }

    private static string Summarise(IReadOnlyList<HealthRecord> records, MetricInfo info, int days)
    {
        if (records.Count == 0)
        {
            return $"Nothing recorded in the last {days} days.";
        }

        double average = info.AddsUpOverDay
            ? records.Sum(record => record.Value) / days
            : records.Average(record => record.Value);

        return info.AddsUpOverDay
            ? $"Daily average over {days} days: {info.Format(average)}"
            : $"Average reading over {days} days: {info.Format(average)}";
    }
}