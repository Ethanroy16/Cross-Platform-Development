using HealthTrackingApp.Services;

namespace HealthTrackingApp.MauiServices;

/// <summary>Shows messages with the platform's own alert.</summary>
public sealed class DialogService : IDialogService
{
    public Task ShowAsync(string title, string message) =>
        Shell.Current.DisplayAlertAsync(title, message, "OK");

    public Task<bool> ConfirmAsync(string title, string message) =>
        Shell.Current.DisplayAlertAsync(title, message, "Yes", "No");
}