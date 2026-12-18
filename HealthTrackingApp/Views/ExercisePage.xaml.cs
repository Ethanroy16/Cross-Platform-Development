using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The list of exercise sessions. The logic is in <see cref="ExerciseListViewModel"/>.</summary>
public partial class ExercisePage : BasePage
{
    public ExercisePage(ExerciseListViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}