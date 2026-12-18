namespace HealthTrackingApp.Models;

/// <summary>The user's weight on a date. Kept as history because weight changes over time.</summary>
public class WeightRecord : MeasurementRecord
{
    public double WeightKg { get; set; }

    public override HealthMetric Metric => HealthMetric.Weight;

    public override double Value => WeightKg;
}