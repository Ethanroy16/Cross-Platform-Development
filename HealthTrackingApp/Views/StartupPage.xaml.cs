using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Shown while the app starts. The logic is in <see cref="StartupViewModel"/>.</summary>
public partial class StartupPage : BasePage
{
    public StartupPage(StartupViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}