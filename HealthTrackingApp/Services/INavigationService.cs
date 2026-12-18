namespace HealthTrackingApp.Services;

/// <summary>Lets a ViewModel change page without knowing about .NET MAUI.</summary>
public interface INavigationService
{
    /// <summary>Goes to one of the routes in <see cref="AppRoutes"/>.</summary>
    Task GoToAsync(string route);
}