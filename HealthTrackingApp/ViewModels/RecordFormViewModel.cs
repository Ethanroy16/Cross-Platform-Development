using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>
/// Shared by the forms that record something. The same form adds a new record
/// or, when <see cref="RecordId"/> is set, edits an existing one.
/// </summary>
public abstract class RecordFormViewModel : FormViewModel
{
    private readonly INavigationService navigation;
    private readonly TimeProvider clock;
    private int? loadedId;

    protected RecordFormViewModel(
        IHealthDataService data, INavigationService navigation, IDialogService dialogs, TimeProvider clock)
        : base(dialogs)
    {
        Data = data;
        this.navigation = navigation;
        this.clock = clock;
        SaveCommand = CreateCommand(SaveAsync);
    }

    public IAsyncRelayCommand SaveCommand { get; }

    /// <summary>The record to edit, or null to add a new one. Set by the page from the route.</summary>
    public int? RecordId
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Title));
            LoadCommand.Execute(null);
        }
    }

    public string Title => RecordId is null ? AddTitle : EditTitle;

    protected abstract string AddTitle { get; }

    protected abstract string EditTitle { get; }

    /// <summary>Which table the record to edit is in.</summary>
    protected abstract HealthMetric RecordedMetric { get; }

    protected IHealthDataService Data { get; }

    protected DateTime Now => clock.GetLocalNow().DateTime;

    protected override async Task LoadAsync()
    {
        // Loading twice would overwrite what the user has typed.
        if (RecordId is not int id || id == loadedId)
        {
            return;
        }

        HealthRecord? record = await Data.GetRecordAsync(RecordedMetric, id);
        loadedId = id;

        if (record is null)
        {
            await Dialogs.ShowAsync("Record not found", "It may have been deleted.");
            await navigation.GoToAsync(AppRoutes.Back);
            return;
        }

        ShowRecord(record);
    }

    /// <summary>Copies an existing record into the form.</summary>
    protected abstract void ShowRecord(HealthRecord record);

    /// <summary>Checks the form and saves it with <see cref="StoreAsync"/>.</summary>
    protected abstract Task SaveAsync();

    /// <summary>Adds or updates the record, tells the user and goes back.</summary>
    protected async Task StoreAsync(HealthRecord record, string title, string message)
    {
        if (RecordId is int id)
        {
            record.Id = id;
            await Data.UpdateRecordAsync(record);
        }
        else
        {
            await Data.AddRecordAsync(record);
        }

        await Dialogs.ShowAsync(title, message);
        await navigation.GoToAsync(AppRoutes.Back);
    }
}