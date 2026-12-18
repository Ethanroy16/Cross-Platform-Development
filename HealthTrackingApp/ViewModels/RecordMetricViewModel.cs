using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>One form for every metric that is a single number: steps, water, heart rate and weight.</summary>
public sealed class RecordMetricViewModel : RecordFormViewModel
{
    public RecordMetricViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(data, navigation, dialogs, clock)
    {
        DateTime now = Now;
        Date = now.Date;
        Time = now.TimeOfDay;
    }

    /// <summary>The metric to record. Set by the page from the route.</summary>
    public HealthMetric Metric
    {
        get;
        set
        {
            field = value;
            ValueLabel = MetricInfo.For(value).EntryLabel;
            OnPropertyChanged(nameof(Title));
        }
    }

    public string ValueLabel { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string? ValueText { get; set => SetProperty(ref field, value); }

    public DateTime? Date { get; set => SetProperty(ref field, value); }

    public TimeSpan? Time { get; set => SetProperty(ref field, value); }

    public string? Notes { get; set => SetProperty(ref field, value); }

    protected override string AddTitle => $"Record {MetricName}";

    protected override string EditTitle => $"Edit {MetricName}";

    protected override HealthMetric RecordedMetric => Metric;

    private string MetricName => MetricInfo.For(Metric).Name.ToLowerInvariant();

    protected override void ShowRecord(HealthRecord record)
    {
        ValueText = $"{record.Value:0.#}";
        Date = record.OccurredAt.Date;
        Time = record.OccurredAt.TimeOfDay;
        Notes = record.Notes;
    }

    protected override async Task SaveAsync()
    {
        MetricInfo info = MetricInfo.For(Metric);
        DateTime? recordedAt = InputValidator.Combine(Date, Time);

        bool isValid = ShowErrors(
            TryReadValue(info, out double value) ? null : DescribeLimits(info),
            CheckDate(recordedAt));

        if (!isValid || recordedAt is null)
        {
            return;
        }

        MeasurementRecord record = CreateRecord(value);
        record.RecordedAt = recordedAt.Value;
        record.Notes = Notes?.Trim() ?? string.Empty;

        await StoreAsync(record, $"{info.Name} saved", $"You recorded {info.Format(value)}.");
    }

    private bool TryReadValue(MetricInfo info, out double value)
    {
        if (Metric == HealthMetric.Weight)
        {
            return InputValidator.TryParseDecimal(ValueText, info.Min, info.Max, out value);
        }

        bool isValid = InputValidator.TryParseWholeNumber(ValueText, (int)info.Min, (int)info.Max, out int number);
        value = number;
        return isValid;
    }

    private string DescribeLimits(MetricInfo info)
    {
        string kind = Metric == HealthMetric.Weight ? "a number" : "a whole number";
        return $"{info.EntryLabel} must be {kind} from {info.Min:N0} to {info.Max:N0}.";
    }

    private string? CheckDate(DateTime? recordedAt)
    {
        if (recordedAt is null)
        {
            return "Choose a date and time.";
        }

        return recordedAt > Now ? "The date and time cannot be in the future." : null;
    }

    private MeasurementRecord CreateRecord(double value) => Metric switch
    {
        HealthMetric.Steps => new StepRecord { StepCount = (int)value },
        HealthMetric.Water => new WaterRecord { AmountMl = (int)value },
        HealthMetric.HeartRate => new HeartRateReading { BeatsPerMinute = (int)value },
        HealthMetric.Weight => new WeightRecord { WeightKg = value },
        _ => throw new InvalidOperationException($"{Metric} has its own form.")
    };
}