using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The user's details and goals. The logic is in <see cref="ProfileViewModel"/>.</summary>
public partial class ProfilePage : BasePage
{
    public ProfilePage(ProfileViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}