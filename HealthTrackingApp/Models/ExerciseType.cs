namespace HealthTrackingApp.Models;

/// <summary>
/// Lookup table of exercise types. Sessions point at a row by id, so "walk" and
/// "walking" cannot be stored as two different activities.
/// </summary>
public class ExerciseType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ImageFile { get; set; } = string.Empty;

    /// <summary>Shown by the Picker control.</summary>
    public override string ToString() => Name;
}