using HealthTrackingApp.Services;

namespace HealthTrackingApp.Tests;

/// <summary>A clock that always says the same time, so the tests do not depend on today's date.</summary>
public sealed class FixedClock : TimeProvider
{
    public static DateTime Now { get; } = new(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc);

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(Now);
}

/// <summary>Remembers the routes a ViewModel asked for.</summary>
public sealed class FakeNavigation : INavigationService
{
    public List<string> Routes { get; } = [];

    public Task GoToAsync(string route)
    {
        Routes.Add(route);
        return Task.CompletedTask;
    }
}

/// <summary>Remembers the titles of the messages a ViewModel showed.</summary>
public sealed class FakeDialogs : IDialogService
{
    public List<string> Titles { get; } = [];

    public bool Answer { get; set; } = true;

    public Task ShowAsync(string title, string message)
    {
        Titles.Add(title);
        return Task.CompletedTask;
    }

    public Task<bool> ConfirmAsync(string title, string message)
    {
        Titles.Add(title);
        return Task.FromResult(Answer);
    }
}

/// <summary>Settings that are only kept for one test.</summary>
public sealed class FakeSettings : ISettingsService
{
    public bool DarkMode { get; set; }

    public bool RemindersEnabled { get; set; }

    public TimeSpan ReminderTime { get; set; } = new(20, 0, 0);

    public void ApplyTheme()
    {
        // There is no app to change in a test.
    }
}

/// <summary>Remembers the time a ViewModel asked to be reminded at.</summary>
public sealed class FakeReminders : IReminderService
{
    public bool IsAllowed { get; set; } = true;

    public TimeSpan? ActiveTime { get; private set; }

    public bool IsSupported => true;

    public string Description => "Test reminders";

    public Task<bool> EnableAsync(TimeSpan timeOfDay)
    {
        ActiveTime = IsAllowed ? timeOfDay : null;
        return Task.FromResult(IsAllowed);
    }

    public void Disable() => ActiveTime = null;
}