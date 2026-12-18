using HealthTrackingApp.Models;

namespace HealthTrackingApp.Services;

/// <summary>
/// Reads and writes the user's health data. The ViewModels only know this interface,
/// so the way the data is stored can change without changing them.
/// </summary>
public interface IHealthDataService
{
    /// <summary>False until the user has set up their profile.</summary>
    Task<bool> HasProfileAsync();

    Task<UserProfile> GetUserAsync();

    Task<HealthGoals> GetGoalsAsync();

    /// <summary>Creates the profile and goals the first time, and updates them after that.</summary>
    Task SaveProfileAsync(UserProfile user, HealthGoals goals);

    Task<IReadOnlyList<ExerciseType>> GetExerciseTypesAsync();

    /// <summary>Gets the records of one metric from <paramref name="from"/> up to, but not including, <paramref name="to"/>, newest first.</summary>
    Task<IReadOnlyList<HealthRecord>> GetRecordsAsync(HealthMetric metric, DateTime from, DateTime to);

    /// <summary>Gets the newest record of one metric, or null when there is none.</summary>
    Task<HealthRecord?> GetLatestRecordAsync(HealthMetric metric);

    /// <summary>Gets one record by its id, or null when it has been deleted.</summary>
    Task<HealthRecord?> GetRecordAsync(HealthMetric metric, int id);

    Task AddRecordAsync(HealthRecord record);

    /// <summary>Adds many records at once.</summary>
    Task AddRecordsAsync(IReadOnlyCollection<HealthRecord> records);

    /// <summary>Replaces the stored record that has the same id.</summary>
    Task UpdateRecordAsync(HealthRecord record);

    Task DeleteRecordAsync(HealthRecord record);
}