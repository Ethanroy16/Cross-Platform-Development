using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The user's details and goals, with the way into Settings.</summary>
public sealed class ProfileViewModel : BaseViewModel
{
    private readonly IHealthDataService data;
    private readonly TimeProvider clock;

    public ProfileViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.clock = clock;

        EditCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.EditProfile));
        SettingsCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.Settings));
    }

    public IAsyncRelayCommand EditCommand { get; }

    public IAsyncRelayCommand SettingsCommand { get; }

    public string FullName { get; private set => SetProperty(ref field, value); } = string.Empty;

    public string Email
    {
        get;
        private set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(HasEmail));
            }
        }
    } = string.Empty;

    public bool HasEmail => Email.Length > 0;

    public IReadOnlyList<DetailItem> Details { get; private set => SetProperty(ref field, value); } = [];

    public IReadOnlyList<DetailItem> Goals { get; private set => SetProperty(ref field, value); } = [];

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;
        UserProfile user = await data.GetUserAsync();
        HealthGoals goals = await data.GetGoalsAsync();
        HealthRecord? weight = await data.GetLatestRecordAsync(HealthMetric.Weight);

        FullName = user.FullName;
        Email = user.Email;
        Details =
        [
            new("Date of birth", $"{user.DateOfBirth:d MMMM yyyy}"),
            new("Age", $"{HealthCalculator.CalculateAge(user.DateOfBirth, today)}"),
            new("Height", $"{user.HeightCm:0.#} cm"),
            new("Weight", weight is null ? "Not recorded" : MetricInfo.For(HealthMetric.Weight).Format(weight.Value)),
            new("Activity level", EditProfileViewModel.NameOf(user.ActivityLevel))
        ];
        Goals =
        [
            new("Daily steps", $"{goals.DailySteps:N0}"),
            new("Daily water", MetricInfo.For(HealthMetric.Water).Format(goals.DailyWaterMl)),
            new("Sleep", $"{goals.SleepHours:0.#} hours"),
            new("Weekly exercise", $"{goals.WeeklyExerciseMinutes:N0} minutes"),
            new("Target weight", $"{goals.TargetWeightKg:0.0} kg")
        ];
    }
}