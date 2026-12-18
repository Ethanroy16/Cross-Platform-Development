using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The form for the user's details and goals. Also sets up the profile the first time the app runs.</summary>
public sealed class EditProfileViewModel : FormViewModel
{
    private const int MaxAge = 120;

    private static readonly PickerOption<ActivityLevel>[] ActivityOptions =
    [
        new(ActivityLevel.NotVeryActive, "Not very active"),
        new(ActivityLevel.LightlyActive, "Lightly active"),
        new(ActivityLevel.ModeratelyActive, "Moderately active"),
        new(ActivityLevel.VeryActive, "Very active"),
        new(ActivityLevel.ExtremelyActive, "Extremely active")
    ];

    private readonly IHealthDataService data;
    private readonly INavigationService navigation;
    private readonly TimeProvider clock;
    private bool isLoaded;

    public EditProfileViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.navigation = navigation;
        this.clock = clock;

        SaveCommand = CreateCommand(SaveAsync);
        CancelCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.Back));
    }

    public IAsyncRelayCommand SaveCommand { get; }

    public IAsyncRelayCommand CancelCommand { get; }

    /// <summary>True the first time the app runs, when there is no profile to edit yet.</summary>
    public bool IsNewProfile
    {
        get;
        private set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(CanCancel));
                OnPropertyChanged(nameof(Title));
            }
        }
    }

    public bool CanCancel => !IsNewProfile;

    public string Title => IsNewProfile ? "Set up your profile" : "Edit profile";

    public IReadOnlyList<PickerOption<ActivityLevel>> ActivityLevels { get; } = ActivityOptions;

    public string? FullName { get; set => SetProperty(ref field, value); }

    public string? Email { get; set => SetProperty(ref field, value); }

    public DateTime? DateOfBirth { get; set => SetProperty(ref field, value); }

    public string? HeightText { get; set => SetProperty(ref field, value); }

    public string? WeightText { get; set => SetProperty(ref field, value); }

    public PickerOption<ActivityLevel>? SelectedActivity { get; set => SetProperty(ref field, value); }

    public string? StepGoalText { get; set => SetProperty(ref field, value); }

    public string? WaterGoalText { get; set => SetProperty(ref field, value); }

    public string? SleepGoalText { get; set => SetProperty(ref field, value); }

    public string? ExerciseGoalText { get; set => SetProperty(ref field, value); }

    public string? TargetWeightText { get; set => SetProperty(ref field, value); }

    /// <summary>The wording shown for an activity level.</summary>
    public static string NameOf(ActivityLevel level) => ActivityOptions[(int)level].Name;

    protected override async Task LoadAsync()
    {
        if (isLoaded)
        {
            return;
        }

        IsNewProfile = !await data.HasProfileAsync();

        if (IsNewProfile)
        {
            // Suggest the default goals, so a new user can accept them or change them.
            // The target weight is personal, so the user always fills that in.
            ShowGoals(new HealthGoals());
            TargetWeightText = null;
        }
        else
        {
            await ShowProfileAsync();
        }

        isLoaded = true;
    }

    private async Task ShowProfileAsync()
    {
        UserProfile user = await data.GetUserAsync();
        HealthRecord? weight = await data.GetLatestRecordAsync(HealthMetric.Weight);

        FullName = user.FullName;
        Email = user.Email;
        DateOfBirth = user.DateOfBirth;
        HeightText = $"{user.HeightCm:0.#}";
        WeightText = $"{weight?.Value:0.#}";
        SelectedActivity = ActivityOptions[(int)user.ActivityLevel];
        ShowGoals(await data.GetGoalsAsync());
    }

    private void ShowGoals(HealthGoals goals)
    {
        StepGoalText = $"{goals.DailySteps}";
        WaterGoalText = $"{goals.DailyWaterMl}";
        SleepGoalText = $"{goals.SleepHours:0.#}";
        ExerciseGoalText = $"{goals.WeeklyExerciseMinutes}";
        TargetWeightText = $"{goals.TargetWeightKg:0.#}";
    }

    private async Task SaveAsync()
    {
        DateTime now = clock.GetLocalNow().DateTime;
        string email = Email?.Trim() ?? string.Empty;

        bool emailOk = email.Length == 0 || InputValidator.IsValidEmail(email);
        bool heightOk = InputValidator.TryParseDecimal(HeightText, 50, 250, out double height);
        bool weightOk = InputValidator.TryParseDecimal(WeightText, 20, 400, out double weight);
        bool stepsOk = InputValidator.TryParseWholeNumber(StepGoalText, 500, 100_000, out int steps);
        bool waterOk = InputValidator.TryParseWholeNumber(WaterGoalText, 250, 10_000, out int water);
        bool sleepOk = InputValidator.TryParseDecimal(SleepGoalText, 1, 16, out double sleep);
        bool exerciseOk = InputValidator.TryParseWholeNumber(ExerciseGoalText, 10, 5_000, out int exercise);
        bool targetOk = InputValidator.TryParseDecimal(TargetWeightText, 20, 400, out double target);

        bool isValid = ShowErrors(
            string.IsNullOrWhiteSpace(FullName) ? "Enter your full name." : null,
            emailOk ? null : "Enter a valid email address, or leave it empty.",
            IsDateOfBirthValid(now) ? null : "Choose your date of birth. It cannot be in the future.",
            SelectedActivity is null ? "Choose your activity level." : null,
            heightOk ? null : "Height must be a number from 50 to 250 cm.",
            weightOk ? null : "Weight must be a number from 20 to 400 kg.",
            stepsOk ? null : "Daily step goal must be a whole number from 500 to 100000.",
            waterOk ? null : "Daily water goal must be a whole number from 250 to 10000 ml.",
            sleepOk ? null : "Sleep goal must be a number from 1 to 16 hours.",
            exerciseOk ? null : "Weekly exercise goal must be a whole number from 10 to 5000 minutes.",
            targetOk ? null : "Target weight must be a number from 20 to 400 kg.");

        if (!isValid)
        {
            return;
        }

        UserProfile user = new()
        {
            FullName = FullName?.Trim() ?? string.Empty,
            Email = email,
            DateOfBirth = DateOfBirth ?? now.Date,
            HeightCm = height,
            ActivityLevel = SelectedActivity?.Value ?? ActivityLevel.NotVeryActive
        };
        HealthGoals goals = new()
        {
            DailySteps = steps,
            DailyWaterMl = water,
            SleepHours = sleep,
            WeeklyExerciseMinutes = exercise,
            TargetWeightKg = target
        };

        await data.SaveProfileAsync(user, goals);
        await SaveWeightIfChangedAsync(weight, now);

        if (IsNewProfile)
        {
            await navigation.GoToAsync(AppRoutes.HomeTab);
            return;
        }

        await Dialogs.ShowAsync("Profile updated", "Your details and goals have been saved.");
        await navigation.GoToAsync(AppRoutes.Back);
    }

    private bool IsDateOfBirthValid(DateTime now) =>
        DateOfBirth is DateTime date
        && HealthCalculator.CalculateAge(date, now) is >= 0 and <= MaxAge;

    /// <summary>Adds a new weight record, so the earlier weights stay in the history.</summary>
    private async Task SaveWeightIfChangedAsync(double weight, DateTime now)
    {
        HealthRecord? latest = await data.GetLatestRecordAsync(HealthMetric.Weight);
        bool hasChanged = latest is null || Math.Abs(latest.Value - weight) >= 0.05;

        if (hasChanged)
        {
            await data.AddRecordAsync(new WeightRecord { RecordedAt = now, WeightKg = weight });
        }
    }
}