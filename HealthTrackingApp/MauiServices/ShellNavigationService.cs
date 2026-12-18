using HealthTrackingApp.Services;

namespace HealthTrackingApp.MauiServices;

/// <summary>Changes page with .NET MAUI Shell.</summary>
public sealed class ShellNavigationService : INavigationService
{
    public Task GoToAsync(string route) => Shell.Current.GoToAsync(route);
}