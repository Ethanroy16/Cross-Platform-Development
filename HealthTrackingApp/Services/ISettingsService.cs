namespace HealthTrackingApp.Services;

/// <summary>App preferences that are kept between runs.</summary>
public interface ISettingsService
{
    bool DarkMode { get; set; }

    bool RemindersEnabled { get; set; }

    /// <summary>The time of day for the daily reminder.</summary>
    TimeSpan ReminderTime { get; set; }

    /// <summary>Applies the saved theme to the running app.</summary>
    void ApplyTheme();
}