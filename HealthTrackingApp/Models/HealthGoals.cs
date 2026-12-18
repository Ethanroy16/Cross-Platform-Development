namespace HealthTrackingApp.Models;

/// <summary>The user's targets. One row per user.</summary>
public class HealthGoals
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DailySteps { get; set; } = 10_000;

    public int DailyWaterMl { get; set; } = 2_000;

    public double SleepHours { get; set; } = 8;

    public int WeeklyExerciseMinutes { get; set; } = 150;

    public double TargetWeightKg { get; set; } = 70;
}