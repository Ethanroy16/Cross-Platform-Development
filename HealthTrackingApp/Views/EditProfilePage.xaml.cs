// AI-assisted: drafted with Claude (Anthropic), December 2026.
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The profile and goals form. The logic is in <see cref="EditProfileViewModel"/>.</summary>
public partial class EditProfilePage : BasePage
{
    public EditProfilePage(EditProfileViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}