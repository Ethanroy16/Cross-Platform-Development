using System.Globalization;
using System.Text;
using HealthTrackingApp.Models;

namespace HealthTrackingApp.Services;

/// <summary>Turns records into comma-separated text that Excel and other spreadsheets can open.</summary>
public static class CsvExporter
{
    private const string Header = "Date,Type,Value,Unit,Notes";

    public static string Create(IEnumerable<HealthRecord> records)
    {
        StringBuilder csv = new();
        csv.AppendLine(Header);

        foreach (HealthRecord record in records)
        {
            // Dates and numbers use one fixed format, so the file reads the same in every country.
            csv.AppendLine(string.Join(
                ',',
                record.OccurredAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                MetricInfo.For(record.Metric).Name,
                record.Value.ToString("0.##", CultureInfo.InvariantCulture),
                UnitOf(record.Metric),
                Escape(record.Notes)));
        }

        return csv.ToString();
    }

    private static string UnitOf(HealthMetric metric) => metric switch
    {
        HealthMetric.Steps => "steps",
        HealthMetric.Water => "ml",
        HealthMetric.HeartRate => "bpm",
        HealthMetric.Weight => "kg",
        HealthMetric.Sleep => "hours",
        HealthMetric.Exercise => "minutes",
        _ => throw new ArgumentOutOfRangeException(nameof(metric), metric, "Unknown health metric.")
    };

    /// <summary>Quotes the notes, and stops a spreadsheet from running a note that looks like a formula.</summary>
    private static string Escape(string text)
    {
        bool looksLikeFormula = text.Length > 0 && "=+-@".Contains(text[0]);
        string safeText = looksLikeFormula ? $"'{text}" : text;
        return $"\"{safeText.Replace("\"", "\"\"")}\"";
    }
}