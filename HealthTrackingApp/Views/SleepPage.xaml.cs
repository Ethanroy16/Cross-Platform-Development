using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Latest and recent sleep. The logic is in <see cref="SleepViewModel"/>.</summary>
public partial class SleepPage : BasePage
{
    public SleepPage(SleepViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}