using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Weekly goals and links to each history. The logic is in <see cref="ProgressViewModel"/>.</summary>
public partial class ProgressPage : BasePage
{
    public ProgressPage(ProgressViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}