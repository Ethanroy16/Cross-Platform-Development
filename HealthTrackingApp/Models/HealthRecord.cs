namespace HealthTrackingApp.Models;

/// <summary>Fields shared by everything the user records.</summary>
public abstract class HealthRecord
{
    public int Id { get; set; }

    /// <summary>Foreign key to <see cref="UserProfile"/>.</summary>
    public int UserId { get; set; }

    public string Notes { get; set; } = string.Empty;

    /// <summary>The health area this record belongs to.</summary>
    public abstract HealthMetric Metric { get; }

    /// <summary>The date and time used to place the record on a chart.</summary>
    public abstract DateTime OccurredAt { get; }

    /// <summary>The number to plot, in the metric's own unit.</summary>
    public abstract double Value { get; }
}

/// <summary>A record taken at one moment, such as a heart rate reading.</summary>
public abstract class MeasurementRecord : HealthRecord
{
    /// <summary>Date and time together, so they can never disagree.</summary>
    public DateTime RecordedAt { get; set; }

    public override DateTime OccurredAt => RecordedAt;
}