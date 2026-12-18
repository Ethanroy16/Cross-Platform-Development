using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>App preferences and the user's data. Each setting is saved as soon as it changes, so there is no Save button.</summary>
public sealed class SettingsViewModel : BaseViewModel
{
    private readonly ISettingsService settings;
    private readonly IReminderService reminders;
    private readonly IHealthDataService data;
    private readonly IExportService exporter;
    private readonly TimeProvider clock;

    public SettingsViewModel(
        ISettingsService settings,
        IReminderService reminders,
        IHealthDataService data,
        IExportService exporter,
        INavigationService navigation,
        IDialogService dialogs,
        TimeProvider clock)
        : base(dialogs)
    {
        this.settings = settings;
        this.reminders = reminders;
        this.data = data;
        this.exporter = exporter;
        this.clock = clock;

        ApplyReminderCommand = CreateCommand(ApplyReminderAsync);
        ExportCommand = CreateCommand(ExportAsync);
        AddSampleDataCommand = CreateCommand(AddSampleDataAsync);
        AboutCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.About));
    }

    /// <summary>Runs by itself when the reminder settings change.</summary>
    public IAsyncRelayCommand ApplyReminderCommand { get; }

    public IAsyncRelayCommand ExportCommand { get; }

    public IAsyncRelayCommand AddSampleDataCommand { get; }

    public IAsyncRelayCommand AboutCommand { get; }

    public bool DarkMode
    {
        get => settings.DarkMode;
        set
        {
            if (settings.DarkMode == value)
            {
                return;
            }

            settings.DarkMode = value;
            settings.ApplyTheme();
            OnPropertyChanged();
        }
    }

    public bool CanRemind => reminders.IsSupported;

    public string ReminderDescription => reminders.Description;

    public bool RemindersEnabled
    {
        get => settings.RemindersEnabled;
        set
        {
            if (settings.RemindersEnabled == value)
            {
                return;
            }

            settings.RemindersEnabled = value;
            OnPropertyChanged();
            ApplyReminderCommand.Execute(null);
        }
    }

    public TimeSpan? ReminderTime
    {
        get => settings.ReminderTime;
        set
        {
            if (value is not TimeSpan time || time == settings.ReminderTime)
            {
                return;
            }

            settings.ReminderTime = time;
            OnPropertyChanged();

            if (RemindersEnabled)
            {
                ApplyReminderCommand.Execute(null);
            }
        }
    }

    /// <summary>Makes the reminder match the settings.</summary>
    private async Task ApplyReminderAsync()
    {
        bool isEnabled = RemindersEnabled;
        TimeSpan time = settings.ReminderTime;

        if (!isEnabled)
        {
            reminders.Disable();
        }
        else if (!await reminders.EnableAsync(time))
        {
            settings.RemindersEnabled = false;
            OnPropertyChanged(nameof(RemindersEnabled));
            await Dialogs.ShowAsync(
                "Reminders are off", "Allow notifications for HealthTrack in your device settings, then try again.");
            return;
        }

        // The user may have changed a setting while the permission question was open.
        if (isEnabled != RemindersEnabled || time != settings.ReminderTime)
        {
            await ApplyReminderAsync();
        }
    }

    private async Task ExportAsync()
    {
        IReadOnlyList<HealthRecord> records = await GetAllRecordsAsync();

        if (records.Count == 0)
        {
            await Dialogs.ShowAsync("Nothing to export", "Record something first, then export it.");
            return;
        }

        string fileName = $"HealthTrack {clock.GetLocalNow():yyyy-MM-dd}.csv";
        string? savedPath = await exporter.ExportAsync(fileName, CsvExporter.Create(records));

        if (savedPath is not null)
        {
            await Dialogs.ShowAsync("Data exported", $"Your records were saved to {savedPath}");
        }
    }

    private async Task AddSampleDataAsync()
    {
        if ((await GetAllRecordsAsync()).Any(record => record.Metric != HealthMetric.Weight))
        {
            await Dialogs.ShowAsync(
                "Sample data not added", "You already have records, and sample data would mix with them.");
            return;
        }

        if (!await Dialogs.ConfirmAsync("Add sample data", "Add 30 days of made-up records?"))
        {
            return;
        }

        await data.AddRecordsAsync(SampleData.CreateRecords(clock.GetLocalNow().DateTime));
        await Dialogs.ShowAsync("Sample data added", "Open the Home tab to see it.");
    }

    private async Task<IReadOnlyList<HealthRecord>> GetAllRecordsAsync()
    {
        List<HealthRecord> all = [];

        foreach (HealthMetric metric in Enum.GetValues<HealthMetric>())
        {
            all.AddRange(await data.GetRecordsAsync(metric, DateTime.MinValue, DateTime.MaxValue));
        }

        return all;
    }
}