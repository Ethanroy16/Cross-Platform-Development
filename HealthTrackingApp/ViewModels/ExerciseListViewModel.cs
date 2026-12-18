using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>The exercise sessions of the last 30 days.</summary>
public sealed class ExerciseListViewModel : BaseViewModel
{
    private const int DaysShown = 30;

    private readonly IHealthDataService data;
    private readonly INavigationService navigation;
    private readonly TimeProvider clock;

    public ExerciseListViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        this.data = data;
        this.navigation = navigation;
        this.clock = clock;
        AddCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.AddExercise));
    }

    public IAsyncRelayCommand AddCommand { get; }

    public IReadOnlyList<ExerciseItem> Sessions { get; private set => SetProperty(ref field, value); } = [];

    protected override async Task LoadAsync()
    {
        DateTime today = clock.GetLocalNow().Date;

        IReadOnlyList<ExerciseType> types = await data.GetExerciseTypesAsync();
        Dictionary<int, ExerciseType> typesById = types.ToDictionary(type => type.Id);
        IReadOnlyList<HealthRecord> records = await data.GetRecordsAsync(
            HealthMetric.Exercise, today.AddDays(-DaysShown), today.AddDays(1));

        Sessions = records
            .OfType<ExerciseSession>()
            .Select(session => CreateItem(session, typesById[session.ExerciseTypeId], today))
            .ToList();
    }

    private ExerciseItem CreateItem(ExerciseSession session, ExerciseType type, DateTime today) => new(
        type.Name,
        type.ImageFile,
        $"{HealthCalculator.DescribeDay(session.StartedAt, today)}, {session.StartedAt:t} – {session.EndedAt:t}",
        $"Duration: {HealthCalculator.FormatDuration(session.Duration)}",
        session.CaloriesBurned is int calories ? $"Calories: {calories:N0} kcal" : "Calories: not recorded",
        $"Intensity: {session.Intensity}",
        session.Notes)
    {
        EditCommand = CreateCommand(() => navigation.GoToAsync(AppRoutes.EditFor(session))),
        DeleteCommand = CreateCommand(() => DeleteAsync(session))
    };

    private async Task DeleteAsync(ExerciseSession session)
    {
        if (await ConfirmDeleteAsync())
        {
            await data.DeleteRecordAsync(session);
            await LoadAsync();
        }
    }
}