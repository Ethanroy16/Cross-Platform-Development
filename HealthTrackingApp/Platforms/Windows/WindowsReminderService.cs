using System.Diagnostics;
using HealthTrackingApp.Services;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace HealthTrackingApp.WinUI;

/// <summary>
/// Shows a Windows notification once a day. The Windows App SDK cannot schedule notifications,
/// so this waits in the background and only works while the app is open.
/// </summary>
public sealed class WindowsReminderService(TimeProvider clock) : IReminderService
{
    private CancellationTokenSource? cancellation;
    private bool isRegistered;

    public bool IsSupported => true;

    public string Description => "Shows a notification every day at this time, while the app is open.";

    public Task<bool> EnableAsync(TimeSpan timeOfDay)
    {
        Disable();
        Register();

        cancellation = new CancellationTokenSource();
        _ = RemindEveryDayAsync(timeOfDay, cancellation.Token);
        return Task.FromResult(true);
    }

    public void Disable()
    {
        cancellation?.Cancel();
        cancellation?.Dispose();
        cancellation = null;
    }

    private static void Show()
    {
        AppNotificationBuilder builder = new AppNotificationBuilder()
            .AddText(Reminder.Title)
            .AddText(Reminder.Message);

        AppNotificationManager.Default.Show(builder.BuildNotification());
    }

    /// <summary>Windows needs to know about the app once before it shows its notifications.</summary>
    private void Register()
    {
        if (isRegistered)
        {
            return;
        }

        // Without a handler, clicking the notification would start a second copy of the app.
        AppNotificationManager.Default.NotificationInvoked += (_, _) => Debug.WriteLine("Reminder opened.");
        AppNotificationManager.Default.Register();
        isRegistered = true;
    }

    private async Task RemindEveryDayAsync(TimeSpan timeOfDay, CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                DateTime now = clock.GetLocalNow().DateTime;
                await Task.Delay(Reminder.NextTime(now, timeOfDay) - now, clock, cancellationToken);
                Show();
            }
        }
        catch (OperationCanceledException)
        {
            // The reminder was turned off or moved to another time.
        }
        catch (Exception exception)
        {
            // A reminder that cannot be shown must never close the app.
            Debug.WriteLine(exception);
        }
    }
}