using System.Windows.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The text on one dashboard tile.</summary>
public sealed record MetricTile(string Value, string Caption, string Status)
{
    public static MetricTile Empty { get; } = new("–", string.Empty, "No data yet");
}

/// <summary>One label and value row, such as "Height: 178 cm".</summary>
public sealed record DetailItem(string Label, string Value);

/// <summary>One row that opens the history of a metric.</summary>
public sealed record MetricLink(string Name, string Summary, ICommand OpenCommand);

/// <summary>One choice in a Picker. The Picker shows the result of ToString.</summary>
public sealed record PickerOption<T>(T Value, string Name)
{
    public override string ToString() => Name;
}

/// <summary>One row in a history list.</summary>
public sealed record HistoryItem(string When, string Value, string Notes)
{
    /// <summary>Only set on the history page, where a record can be changed.</summary>
    public ICommand? EditCommand { get; init; }

    /// <summary>Only set on the history page, where a record can be deleted.</summary>
    public ICommand? DeleteCommand { get; init; }

    public bool HasNotes => Notes.Length > 0;

    public static HistoryItem From(HealthRecord record, DateTime today) => new(
        HealthCalculator.DescribeDay(record.OccurredAt, today),
        MetricInfo.For(record.Metric).Format(record.Value),
        record.Notes);
}

/// <summary>One card on the exercise page.</summary>
public sealed record ExerciseItem(
    string Name, string ImageFile, string When, string Duration, string Calories, string Intensity, string Notes)
{
    public required ICommand EditCommand { get; init; }

    public required ICommand DeleteCommand { get; init; }

    public bool HasNotes => Notes.Length > 0;
}