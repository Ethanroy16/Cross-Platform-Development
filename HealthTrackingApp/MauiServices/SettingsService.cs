using HealthTrackingApp.Services;

namespace HealthTrackingApp.MauiServices;

/// <summary>Keeps the settings with the .NET MAUI Preferences service.</summary>
public sealed class SettingsService(IPreferences preferences) : ISettingsService
{
    private const string DarkModeKey = "dark_mode";
    private const string RemindersKey = "reminders_enabled";
    private const string ReminderMinutesKey = "reminder_minutes";
    private const int EightInTheEvening = 20 * 60;

    public bool DarkMode
    {
        get => preferences.Get(DarkModeKey, false);
        set => preferences.Set(DarkModeKey, value);
    }

    public bool RemindersEnabled
    {
        get => preferences.Get(RemindersKey, false);
        set => preferences.Set(RemindersKey, value);
    }

    /// <summary>Stored as minutes after midnight, because Preferences cannot store a TimeSpan.</summary>
    public TimeSpan ReminderTime
    {
        get => TimeSpan.FromMinutes(preferences.Get(ReminderMinutesKey, EightInTheEvening));
        set => preferences.Set(ReminderMinutesKey, (int)value.TotalMinutes);
    }

    public void ApplyTheme()
    {
        if (Application.Current is Application app)
        {
            app.UserAppTheme = DarkMode ? AppTheme.Dark : AppTheme.Light;
        }
    }
}