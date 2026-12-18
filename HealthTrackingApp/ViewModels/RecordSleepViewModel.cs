using System.Runtime.CompilerServices;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The form that records a period of sleep.</summary>
public sealed class RecordSleepViewModel : RecordFormViewModel
{
    private static readonly TimeSpan LongestSleep = TimeSpan.FromHours(24);

    public RecordSleepViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(data, navigation, dialogs, clock)
    {
        DateTime today = Now.Date;
        SleepDate = today.AddDays(-1);
        SleepTime = new TimeSpan(23, 0, 0);
        WakeDate = today;
        WakeTime = new TimeSpan(7, 0, 0);
    }

    public DateTime? SleepDate { get; set => SetPeriodPart(ref field, value); }

    public TimeSpan? SleepTime { get; set => SetPeriodPart(ref field, value); }

    public DateTime? WakeDate { get; set => SetPeriodPart(ref field, value); }

    public TimeSpan? WakeTime { get; set => SetPeriodPart(ref field, value); }

    /// <summary>Updates as the user changes the dates and times, so a wrong date is easy to spot.</summary>
    public string DurationText
    {
        get
        {
            TimeSpan? duration = WakeDateTime - SleepDateTime;

            return duration is TimeSpan slept && slept > TimeSpan.Zero
                ? $"Time asleep: {HealthCalculator.FormatDuration(slept)}"
                : "Wake-up must be after bedtime";
        }
    }

    public IReadOnlyList<PickerOption<SleepQuality>> Qualities { get; } =
    [
        new(SleepQuality.Excellent, "Excellent"),
        new(SleepQuality.Good, "Good"),
        new(SleepQuality.Average, "Average"),
        new(SleepQuality.Poor, "Poor"),
        new(SleepQuality.VeryPoor, "Very poor")
    ];

    public PickerOption<SleepQuality>? SelectedQuality { get; set => SetProperty(ref field, value); }

    /// <summary>A double because that is what the Stepper control uses.</summary>
    public double Awakenings
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(AwakeningsText));
            }
        }
    }

    public string AwakeningsText => Awakenings is 1 ? "1 time" : $"{Awakenings:0} times";

    public bool HadNap { get; set => SetProperty(ref field, value); }

    public IReadOnlyList<PickerOption<int>> CaffeineOptions { get; } =
    [
        new(0, "None"),
        new(1, "1 drink"),
        new(2, "2 drinks"),
        new(3, "3 or more drinks")
    ];

    public PickerOption<int>? SelectedCaffeine { get; set => SetProperty(ref field, value); }

    public string? Notes { get; set => SetProperty(ref field, value); }

    protected override string AddTitle => "Record sleep";

    protected override string EditTitle => "Edit sleep";

    protected override HealthMetric RecordedMetric => HealthMetric.Sleep;

    private DateTime? SleepDateTime => InputValidator.Combine(SleepDate, SleepTime);

    private DateTime? WakeDateTime => InputValidator.Combine(WakeDate, WakeTime);

    protected override void ShowRecord(HealthRecord record)
    {
        SleepSession session = (SleepSession)record;

        SleepDate = session.SleepDateTime.Date;
        SleepTime = session.SleepDateTime.TimeOfDay;
        WakeDate = session.WakeDateTime.Date;
        WakeTime = session.WakeDateTime.TimeOfDay;
        SelectedQuality = Qualities.First(option => option.Value == session.Quality);
        Awakenings = session.NightAwakenings;
        HadNap = session.HadNap;
        SelectedCaffeine = CaffeineOptions.First(option => option.Value == session.CaffeineDrinks);
        Notes = session.Notes;
    }

    private void SetPeriodPart<T>(ref T part, T value, [CallerMemberName] string? propertyName = null)
    {
        if (SetProperty(ref part, value, propertyName))
        {
            OnPropertyChanged(nameof(DurationText));
        }
    }

    protected override async Task SaveAsync()
    {
        DateTime? asleep = SleepDateTime;
        DateTime? awake = WakeDateTime;

        bool isValid = ShowErrors(
            InputValidator.CheckPeriod(asleep, awake, Now, LongestSleep),
            SelectedQuality is null ? "Choose your sleep quality." : null);

        if (!isValid || asleep is null || awake is null || SelectedQuality is null)
        {
            return;
        }

        SleepSession session = new()
        {
            SleepDateTime = asleep.Value,
            WakeDateTime = awake.Value,
            Quality = SelectedQuality.Value,
            NightAwakenings = (int)Awakenings,
            HadNap = HadNap,
            CaffeineDrinks = SelectedCaffeine?.Value ?? 0,
            Notes = Notes?.Trim() ?? string.Empty
        };

        await StoreAsync(
            session, "Sleep saved", $"You slept for {HealthCalculator.FormatDuration(session.Duration)}.");
    }
}