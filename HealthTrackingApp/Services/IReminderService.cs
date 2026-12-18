namespace HealthTrackingApp.Services;

/// <summary>Shows a daily reminder. Each platform has its own version, because each one shows notifications differently.</summary>
public interface IReminderService
{
    /// <summary>False on platforms where reminders are not built yet.</summary>
    bool IsSupported { get; }

    /// <summary>Explains when reminders appear on this platform.</summary>
    string Description { get; }

    /// <summary>Starts or moves the daily reminder. Returns false when the user has not allowed notifications.</summary>
    Task<bool> EnableAsync(TimeSpan timeOfDay);

    void Disable();
}

/// <summary>The wording of the reminder and when it is next due.</summary>
public static class Reminder
{
    public const string Title = "HealthTrack";
    public const string Message = "Take a moment to record your health and activity for today.";

    /// <summary>The next time the clock shows this time: later today, or otherwise tomorrow.</summary>
    public static DateTime NextTime(DateTime now, TimeSpan timeOfDay)
    {
        DateTime today = now.Date + timeOfDay;
        return today > now ? today : today.AddDays(1);
    }
}