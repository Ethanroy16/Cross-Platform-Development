namespace HealthTrackingApp.Models;

/// <summary>The health areas the app tracks.</summary>
public enum HealthMetric
{
    Steps,
    Water,
    HeartRate,
    Weight,
    Sleep,
    Exercise
}

/// <summary>How active the user says they are in general.</summary>
public enum ActivityLevel
{
    NotVeryActive,
    LightlyActive,
    ModeratelyActive,
    VeryActive,
    ExtremelyActive
}

/// <summary>How hard an exercise session felt.</summary>
public enum ExerciseIntensity
{
    Low,
    Medium,
    High
}

/// <summary>The user's own rating of a night's sleep.</summary>
public enum SleepQuality
{
    VeryPoor,
    Poor,
    Average,
    Good,
    Excellent
}