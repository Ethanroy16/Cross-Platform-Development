using HealthTrackingApp.Models;

namespace HealthTrackingApp;

/// <summary>Every Shell route in one place. The "//" routes match the Route values in AppShell.xaml.</summary>
public static class AppRoutes
{
    // Pages in AppShell.xaml. The "//" prefix switches to the page instead of pushing it on the stack.
    public const string Setup = "//setup";
    public const string HomeTab = "//home";
    public const string SleepTab = "//sleep";
    public const string HeartTab = "//heart";

    // Pages pushed on top of a tab.
    public const string AddExercise = "addexercise";
    public const string RecordSleep = "recordsleep";
    public const string RecordMetric = "recordmetric";
    public const string History = "history";
    public const string Profile = "profile";
    public const string EditProfile = "editprofile";
    public const string Settings = "settings";
    public const string About = "about";

    /// <summary>Goes back one page.</summary>
    public const string Back = "..";

    /// <summary>Name of the query parameter that carries a <see cref="HealthMetric"/>.</summary>
    public const string MetricParameter = "metric";

    /// <summary>Name of the query parameter that carries the id of the record to edit.</summary>
    public const string RecordIdParameter = "id";

    /// <summary>Route to the history page for one metric.</summary>
    public static string HistoryFor(HealthMetric metric) => $"{History}?{MetricParameter}={metric}";

    /// <summary>Route to the empty form that records one metric.</summary>
    public static string RecordFor(HealthMetric metric) => metric switch
    {
        HealthMetric.Sleep => RecordSleep,
        HealthMetric.Exercise => AddExercise,
        _ => $"{RecordMetric}?{MetricParameter}={metric}"
    };

    /// <summary>Route to the same form, filled in with an existing record.</summary>
    public static string EditFor(HealthRecord record)
    {
        string form = RecordFor(record.Metric);
        char separator = form.Contains('?') ? '&' : '?';
        return $"{form}{separator}{RecordIdParameter}={record.Id}";
    }

    /// <summary>Reads the metric back out of the route parameters.</summary>
    public static bool TryReadMetric(IDictionary<string, object> query, out HealthMetric metric)
    {
        metric = default;
        return query.TryGetValue(MetricParameter, out object? value) && Enum.TryParse(value.ToString(), out metric);
    }

    /// <summary>Reads the record id back out of the route parameters. False when adding a new record.</summary>
    public static bool TryReadRecordId(IDictionary<string, object> query, out int id)
    {
        id = 0;
        return query.TryGetValue(RecordIdParameter, out object? value) && int.TryParse(value.ToString(), out id);
    }
}