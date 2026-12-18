using HealthTrackingApp.Services;

namespace HealthTrackingApp.MauiServices;

/// <summary>Used on iOS and Mac, so the app still runs there without reminders.</summary>
public sealed class UnsupportedReminderService : IReminderService
{
    public bool IsSupported => false;

    public string Description => "Reminders are only available on Android and Windows.";

    public Task<bool> EnableAsync(TimeSpan timeOfDay) => Task.FromResult(false);

    public void Disable()
    {
        // There is never a reminder to stop.
    }
}