namespace HealthTrackingApp.Models;

/// <summary>A number of steps recorded by the user.</summary>
public class StepRecord : MeasurementRecord
{
    public int StepCount { get; set; }

    public override HealthMetric Metric => HealthMetric.Steps;

    public override double Value => StepCount;
}