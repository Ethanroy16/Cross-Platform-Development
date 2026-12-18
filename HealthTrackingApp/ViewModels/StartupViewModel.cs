using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>Opens the database, then goes to the profile set-up the first time and to Home after that.</summary>
public sealed class StartupViewModel(
    IDatabaseInitializer database,
    IHealthDataService data,
    ISettingsService settings,
    IReminderService reminders,
    INavigationService navigation,
    IDialogService dialogs)
    : BaseViewModel(dialogs)
{
    /// <summary>True when the database could not be opened. Shows the button to try again.</summary>
    public bool HasFailed { get; private set => SetProperty(ref field, value); }

    protected override async Task LoadAsync()
    {
        HasFailed = false;

        try
        {
            await database.InitializeAsync();
            bool hasProfile = await data.HasProfileAsync();
            await navigation.GoToAsync(hasProfile ? AppRoutes.HomeTab : AppRoutes.Setup);
        }
        catch
        {
            HasFailed = true;
            throw;
        }

        // Last, so a problem with reminders can never stop the app from opening.
        // Android forgets its alarms after a restart, and Windows after the app closes.
        if (settings.RemindersEnabled)
        {
            await reminders.EnableAsync(settings.ReminderTime);
        }
    }
}