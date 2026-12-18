namespace HealthTrackingApp.Models;

/// <summary>
/// Personal details that rarely change. Age is calculated from the date of birth,
/// weight is stored as dated <see cref="WeightRecord"/> rows, and targets live in <see cref="HealthGoals"/>.
/// </summary>
public class UserProfile
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    /// <summary>Optional, so it is empty when the user did not give one.</summary>
    public string Email { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public double HeightCm { get; set; }

    public ActivityLevel ActivityLevel { get; set; }
}