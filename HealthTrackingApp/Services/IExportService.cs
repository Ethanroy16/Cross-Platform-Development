namespace HealthTrackingApp.Services;

/// <summary>Hands a text file to the user in the way that suits the platform.</summary>
public interface IExportService
{
    /// <summary>Saves or shares the file. Returns where it was saved, or null when it was shared.</summary>
    Task<string?> ExportAsync(string fileName, string content);
}