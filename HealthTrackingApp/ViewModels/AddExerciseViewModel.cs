using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The form that records or edits an exercise session.</summary>
public sealed class AddExerciseViewModel : RecordFormViewModel
{
    private const int MaxCalories = 10_000;
    private static readonly TimeSpan LongestSession = TimeSpan.FromHours(12);

    public AddExerciseViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(data, navigation, dialogs, clock)
    {
        DateTime now = Now;
        DateTime halfAnHourAgo = now.AddMinutes(-30);
        StartDate = halfAnHourAgo.Date;
        StartTime = halfAnHourAgo.TimeOfDay;
        EndDate = now.Date;
        EndTime = now.TimeOfDay;
    }

    public IReadOnlyList<ExerciseType> ExerciseTypes { get; private set => SetProperty(ref field, value); } = [];

    public IReadOnlyList<PickerOption<ExerciseIntensity>> Intensities { get; } =
    [
        new(ExerciseIntensity.Low, "Low"),
        new(ExerciseIntensity.Medium, "Medium"),
        new(ExerciseIntensity.High, "High")
    ];

    public ExerciseType? SelectedType { get; set => SetProperty(ref field, value); }

    public PickerOption<ExerciseIntensity>? SelectedIntensity { get; set => SetProperty(ref field, value); }

    public DateTime? StartDate { get; set => SetProperty(ref field, value); }

    public TimeSpan? StartTime { get; set => SetProperty(ref field, value); }

    public DateTime? EndDate { get; set => SetProperty(ref field, value); }

    public TimeSpan? EndTime { get; set => SetProperty(ref field, value); }

    public string? CaloriesText { get; set => SetProperty(ref field, value); }

    public string? Notes { get; set => SetProperty(ref field, value); }

    protected override string AddTitle => "Add exercise";

    protected override string EditTitle => "Edit exercise";

    protected override HealthMetric RecordedMetric => HealthMetric.Exercise;

    protected override async Task LoadAsync()
    {
        // The list has to be there before an existing record can select one of its types.
        if (ExerciseTypes.Count == 0)
        {
            ExerciseTypes = await Data.GetExerciseTypesAsync();
        }

        await base.LoadAsync();
    }

    protected override void ShowRecord(HealthRecord record)
    {
        ExerciseSession session = (ExerciseSession)record;

        SelectedType = ExerciseTypes.First(type => type.Id == session.ExerciseTypeId);
        SelectedIntensity = Intensities.First(option => option.Value == session.Intensity);
        StartDate = session.StartedAt.Date;
        StartTime = session.StartedAt.TimeOfDay;
        EndDate = session.EndedAt.Date;
        EndTime = session.EndedAt.TimeOfDay;
        CaloriesText = $"{session.CaloriesBurned}";
        Notes = session.Notes;
    }

    protected override async Task SaveAsync()
    {
        DateTime? start = InputValidator.Combine(StartDate, StartTime);
        DateTime? end = InputValidator.Combine(EndDate, EndTime);
        bool hasCalories = !string.IsNullOrWhiteSpace(CaloriesText);
        bool caloriesAreValid =
            InputValidator.TryParseWholeNumber(CaloriesText, 1, MaxCalories, out int calories) || !hasCalories;

        bool isValid = ShowErrors(
            SelectedType is null ? "Choose an exercise type." : null,
            SelectedIntensity is null ? "Choose an intensity." : null,
            InputValidator.CheckPeriod(start, end, Now, LongestSession),
            caloriesAreValid ? null : $"Calories must be a whole number from 1 to {MaxCalories:N0}, or left empty.");

        if (!isValid || SelectedType is null || SelectedIntensity is null || start is null || end is null)
        {
            return;
        }

        ExerciseSession session = new()
        {
            ExerciseTypeId = SelectedType.Id,
            Intensity = SelectedIntensity.Value,
            StartedAt = start.Value,
            EndedAt = end.Value,
            CaloriesBurned = hasCalories ? calories : null,
            Notes = Notes?.Trim() ?? string.Empty
        };

        await StoreAsync(session, "Exercise saved", $"{SelectedType.Name} is in your exercise history.");
    }
}