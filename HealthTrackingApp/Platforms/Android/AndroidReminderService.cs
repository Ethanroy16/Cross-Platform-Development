using Android.App;
using Android.Content;
using AndroidX.Core.App;
using HealthTrackingApp.Services;

namespace HealthTrackingApp;

/// <summary>Asks Android to wake the app once a day, even when it is closed, and shows a notification.</summary>
public sealed class AndroidReminderService(TimeProvider clock) : IReminderService
{
    private const int RequestCode = 1;

    public bool IsSupported => true;

    public string Description => "Shows a notification every day at about this time, even when the app is closed.";

    public async Task<bool> EnableAsync(TimeSpan timeOfDay)
    {
        PermissionStatus status = await Permissions.RequestAsync<NotificationPermission>();

        if (status != PermissionStatus.Granted)
        {
            return false;
        }

        DateTime now = clock.GetLocalNow().DateTime;
        TimeSpan delay = Reminder.NextTime(now, timeOfDay) - now;
        long firstTime = clock.GetUtcNow().Add(delay).ToUnixTimeMilliseconds();

        if (CreateAlarmIntent() is not PendingIntent alarm)
        {
            return false;
        }

        // Inexact lets Android group alarms together, which saves battery.
        GetAlarmManager()?.SetInexactRepeating(AlarmType.RtcWakeup, firstTime, AlarmManager.IntervalDay, alarm);
        return true;
    }

    public void Disable()
    {
        if (CreateAlarmIntent() is PendingIntent alarm)
        {
            GetAlarmManager()?.Cancel(alarm);
        }
    }

    private static AlarmManager? GetAlarmManager() =>
        Platform.AppContext.GetSystemService(Context.AlarmService) as AlarmManager;

    /// <summary>The same request code gives the same alarm, so a new time replaces the old one.</summary>
    private static PendingIntent? CreateAlarmIntent()
    {
        Intent intent = new(Platform.AppContext, typeof(ReminderReceiver));
        return PendingIntent.GetBroadcast(Platform.AppContext, RequestCode, intent, ReminderReceiver.IntentFlags);
    }
}

/// <summary>Android calls this when the daily alarm goes off.</summary>
[BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class ReminderReceiver : BroadcastReceiver
{
    private const string ChannelId = "reminders";
    private const int NotificationId = 1;

    /// <summary>Newer versions of Android require intents that other apps cannot change.</summary>
    internal static PendingIntentFlags IntentFlags => OperatingSystem.IsAndroidVersionAtLeast(23)
        ? PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable
        : PendingIntentFlags.UpdateCurrent;

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null)
        {
            return;
        }

        CreateChannel(context);

        Intent openApp = new(context, typeof(MainActivity));
        PendingIntent? openAppLater = PendingIntent.GetActivity(context, 0, openApp, IntentFlags);

        NotificationCompat.Builder builder = new(context, ChannelId);
        builder.SetSmallIcon(FindIcon(context));
        builder.SetContentTitle(Reminder.Title);
        builder.SetContentText(Reminder.Message);
        builder.SetContentIntent(openAppLater);
        builder.SetAutoCancel(true);

        if (builder.Build() is Notification notification)
        {
            NotificationManagerCompat.From(context)?.Notify(NotificationId, notification);
        }
    }

    /// <summary>Android 8 and later only show notifications that belong to a channel.</summary>
    private static void CreateChannel(Context context)
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(26)
            && context.GetSystemService(Context.NotificationService) is NotificationManager manager)
        {
            NotificationChannel channel = new(ChannelId, "Health reminders", NotificationImportance.Default);
            manager.CreateNotificationChannel(channel);
        }
    }

    /// <summary>Uses the heart tab icon, or Android's own icon if it cannot be found.</summary>
    private static int FindIcon(Context context)
    {
        int heart = context.Resources?.GetIdentifier("heart", "drawable", context.PackageName) ?? 0;
        return heart != 0 ? heart : global::Android.Resource.Drawable.IcDialogInfo;
    }
}

/// <summary>Android 13 and later ask the user before an app may show notifications.</summary>
public sealed class NotificationPermission : Permissions.BasePlatformPermission
{
    public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
        OperatingSystem.IsAndroidVersionAtLeast(33)
            ? [(global::Android.Manifest.Permission.PostNotifications, true)]
            : [];
}