namespace HealthTrackingApp.Services;

/// <summary>Lets a ViewModel show a message without knowing about .NET MAUI.</summary>
public interface IDialogService
{
    Task ShowAsync(string title, string message);

    /// <summary>Asks a yes or no question. Returns true for yes.</summary>
    Task<bool> ConfirmAsync(string title, string message);
}