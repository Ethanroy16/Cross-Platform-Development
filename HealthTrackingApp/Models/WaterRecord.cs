namespace HealthTrackingApp.Models;

/// <summary>An amount of water the user drank.</summary>
public class WaterRecord : MeasurementRecord
{
    public int AmountMl { get; set; }

    public override HealthMetric Metric => HealthMetric.Water;

    public override double Value => AmountMl;
}