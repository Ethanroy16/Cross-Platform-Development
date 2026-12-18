namespace HealthTrackingApp.Models;

/// <summary>A single heart rate reading.</summary>
public class HeartRateReading : MeasurementRecord
{
    public int BeatsPerMinute { get; set; }

    public override HealthMetric Metric => HealthMetric.HeartRate;

    public override double Value => BeatsPerMinute;
}