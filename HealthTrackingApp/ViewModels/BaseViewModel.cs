using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>Loading, busy state and error handling shared by every ViewModel.</summary>
public abstract class BaseViewModel : ObservableObject
{
    protected BaseViewModel(IDialogService dialogs)
    {
        Dialogs = dialogs;
        LoadCommand = CreateCommand(LoadAsync);
    }

    /// <summary>Run by the page each time it appears.</summary>
    public IAsyncRelayCommand LoadCommand { get; }

    public bool IsBusy { get; private set => SetProperty(ref field, value); }

    protected IDialogService Dialogs { get; }

    /// <summary>Override to fetch the data the page shows.</summary>
    protected virtual Task LoadAsync() => Task.CompletedTask;

    /// <summary>Creates a command that cannot crash the app and ignores double taps.</summary>
    protected IAsyncRelayCommand CreateCommand(Func<Task> action) =>
        new AsyncRelayCommand(() => RunSafelyAsync(action));

    /// <summary>Asks the user before a record is deleted for good.</summary>
    protected Task<bool> ConfirmDeleteAsync() =>
        Dialogs.ConfirmAsync("Delete record", "Delete this record? This cannot be undone.");

    private async Task RunSafelyAsync(Func<Task> action)
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            await action();
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            await Dialogs.ShowAsync("Something went wrong", "Please try again.");
        }
        finally
        {
            IsBusy = false;
        }
    }
}