namespace HealthTrackingApp.Models;

/// <summary>One exercise session with a start and an end.</summary>
public class ExerciseSession : HealthRecord
{
    /// <summary>Foreign key to <see cref="ExerciseType"/>.</summary>
    public int ExerciseTypeId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime EndedAt { get; set; }

    public ExerciseIntensity Intensity { get; set; }

    /// <summary>Null when the user does not know the figure.</summary>
    public int? CaloriesBurned { get; set; }

    /// <summary>Calculated, so it is never stored.</summary>
    public TimeSpan Duration => EndedAt - StartedAt;

    public override HealthMetric Metric => HealthMetric.Exercise;

    public override DateTime OccurredAt => StartedAt;

    public override double Value => Duration.TotalMinutes;
}