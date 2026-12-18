using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Today's health overview. The logic is in <see cref="HomeViewModel"/>.</summary>
public partial class HomePage : BasePage
{
    public HomePage(HomeViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}