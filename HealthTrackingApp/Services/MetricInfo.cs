using HealthTrackingApp.Models;

namespace HealthTrackingApp.Services;

/// <summary>One point on a trend chart.</summary>
public sealed record ChartPoint(string Label, double Value);

/// <summary>Describes a metric: its name, how it is entered, its limits and how it is displayed.</summary>
public sealed record MetricInfo(string Name, string EntryLabel, double Min, double Max, bool AddsUpOverDay)
{
    /// <summary>Formats a value with its unit. Set by <see cref="For"/>.</summary>
    public required Func<double, string> Format { get; init; }

    public static MetricInfo For(HealthMetric metric) => metric switch
    {
        HealthMetric.Steps => new("Steps", "Number of steps", 1, 100_000, true)
        {
            Format = value => $"{value:N0} steps"
        },
        HealthMetric.Water => new("Water", "Amount (ml)", 50, 5_000, true)
        {
            Format = value => $"{value / 1000:0.0#} L"
        },
        HealthMetric.HeartRate => new("Heart rate", "Heart rate (bpm)", 25, 250, false)
        {
            Format = value => $"{value:0} bpm"
        },
        HealthMetric.Weight => new("Weight", "Weight (kg)", 20, 400, false)
        {
            Format = value => $"{value:0.0} kg"
        },
        HealthMetric.Sleep => new("Sleep", "Hours slept", 0, 24, true)
        {
            Format = value => HealthCalculator.FormatDuration(TimeSpan.FromHours(value))
        },
        HealthMetric.Exercise => new("Exercise", "Minutes", 1, 1_440, true)
        {
            Format = value => HealthCalculator.FormatDuration(TimeSpan.FromMinutes(value))
        },
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unknown health metric.")
    };
}