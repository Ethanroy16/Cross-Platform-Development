using System.Globalization;
using HealthTrackingApp.Models;

namespace HealthTrackingApp.Services;

/// <summary>The sums and wording behind the dashboard, charts and history lists.</summary>
public static class HealthCalculator
{
    public const int DaysInWeek = 7;

    /// <summary>Progress towards a goal from 0 to 1. Never more than 1.</summary>
    public static double GoalProgress(double actual, double goal) =>
        goal <= 0 ? 0 : Math.Clamp(actual / goal, 0, 1);

    /// <summary>Age in whole years.</summary>
    public static int CalculateAge(DateTime dateOfBirth, DateTime today)
    {
        int age = today.Year - dateOfBirth.Year;
        return dateOfBirth.Date > today.Date.AddYears(-age) ? age - 1 : age;
    }

    /// <summary>Formats a duration as, for example, "7h 24m".</summary>
    public static string FormatDuration(TimeSpan duration) =>
        $"{(int)duration.TotalHours}h {duration.Minutes:00}m";

    /// <summary>Names a day the way a person would: Today, Yesterday, Monday or 24 Oct 2026.</summary>
    public static string DescribeDay(DateTime date, DateTime today)
    {
        int daysAgo = (today.Date - date.Date).Days;

        return daysAgo switch
        {
            0 => "Today",
            1 => "Yesterday",
            > 1 and < DaysInWeek => date.ToString("dddd", CultureInfo.CurrentCulture),
            _ => date.ToString("d MMM yyyy", CultureInfo.CurrentCulture)
        };
    }

    public static string Greeting(DateTime now) => now.Hour switch
    {
        < 12 => "Good morning",
        < 18 => "Good afternoon",
        _ => "Good evening"
    };

    /// <summary>
    /// Turns records into one chart point per day, oldest first. Metrics that add up (steps)
    /// show zero on an empty day. Readings (heart rate) are averaged and skip empty days.
    /// </summary>
    public static IReadOnlyList<ChartPoint> BuildDailySeries(
        IReadOnlyCollection<HealthRecord> records, MetricInfo info, DateTime today, int days)
    {
        List<ChartPoint> points = [];

        for (int daysAgo = days - 1; daysAgo >= 0; daysAgo--)
        {
            DateTime date = today.Date.AddDays(-daysAgo);
            List<double> values = records
                .Where(record => record.OccurredAt.Date == date)
                .Select(record => record.Value)
                .ToList();

            if (info.AddsUpOverDay)
            {
                points.Add(new ChartPoint(LabelFor(date, days), values.Sum()));
            }
            else if (values.Count > 0)
            {
                points.Add(new ChartPoint(LabelFor(date, days), values.Average()));
            }
        }

        return points;
    }

    private static string LabelFor(DateTime date, int days) =>
        date.ToString(days <= DaysInWeek ? "ddd" : "d MMM", CultureInfo.CurrentCulture);
}