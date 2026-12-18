namespace HealthTrackingApp.Models;

/// <summary>
/// One period of sleep. Both ends are full date-times, so going to sleep at 21:00 and
/// waking at 21:30 is always 30 minutes and never 24.5 hours.
/// </summary>
public class SleepSession : HealthRecord
{
    public DateTime SleepDateTime { get; set; }

    public DateTime WakeDateTime { get; set; }

    public SleepQuality Quality { get; set; }

    public int NightAwakenings { get; set; }

    public bool HadNap { get; set; }

    public int CaffeineDrinks { get; set; }

    /// <summary>Calculated, so it is never stored.</summary>
    public TimeSpan Duration => WakeDateTime - SleepDateTime;

    public override HealthMetric Metric => HealthMetric.Sleep;

    /// <summary>A night's sleep belongs to the day the user woke up.</summary>
    public override DateTime OccurredAt => WakeDateTime;

    public override double Value => Duration.TotalHours;
}