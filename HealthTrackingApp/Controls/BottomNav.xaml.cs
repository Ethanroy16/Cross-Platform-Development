using HealthTrackingApp.ViewModels;
using System.Diagnostics;

namespace HealthTrackingApp.Controls;

/// <summary>The five main pages, in the order they appear in the bar.</summary>
public enum NavTab
{
    Home,
    Exercise,
    Progress,
    Sleep,
    Heart
}

/// <summary>The navigation bar at the bottom of the five main pages. Looks the same on every platform.</summary>
public partial class BottomNav : ContentView
{
    private bool isNavigating;

    public BottomNav()
    {
        InitializeComponent();
    }

    /// <summary>The page this bar is on. Set in XAML, and highlighted so the user knows where they are.</summary>
    public NavTab Selected
    {
        get;
        set
        {
            field = value;
            Highlight(HomeItem, HomeLabel, value == NavTab.Home);
            Highlight(ExerciseItem, ExerciseLabel, value == NavTab.Exercise);
            Highlight(ProgressItem, ProgressLabel, value == NavTab.Progress);
            Highlight(SleepItem, SleepLabel, value == NavTab.Sleep);
            Highlight(HeartItem, HeartLabel, value == NavTab.Heart);
        }
    }

    private static void Highlight(Border item, Label label, bool isSelected)
    {
        string state = isSelected ? "Selected" : "Unselected";
        VisualStateManager.GoToState(item, state);
        VisualStateManager.GoToState(label, state);
    }

    /// <summary>Each button carries its route as the CommandParameter.</summary>
    private async void OnItemClicked(object? sender, EventArgs e)
    {
        // Ignores a second tap while the first page is still opening.
        if (isNavigating || sender is not Button { CommandParameter: string route })
        {
            return;
        }

        isNavigating = true;

        try
        {
            await Shell.Current.GoToAsync(route);
        }
        catch (Exception exception)
        {
            // Nothing is lost if a page does not open, so let the user tap again.
            Debug.WriteLine(exception);
        }
        finally
        {
            isNavigating = false;
        }
    }
}