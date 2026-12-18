namespace HealthTrackingApp.Services;

/// <summary>Gets the database ready before any page uses it.</summary>
public interface IDatabaseInitializer
{
    Task InitializeAsync();
}