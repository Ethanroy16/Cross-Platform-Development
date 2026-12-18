using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>App preferences, opened from the profile. The logic is in <see cref="SettingsViewModel"/>.</summary>
public partial class SettingsPage : BasePage
{
    public SettingsPage(SettingsViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}