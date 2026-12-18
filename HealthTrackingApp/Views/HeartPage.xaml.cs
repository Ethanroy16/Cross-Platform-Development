using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Latest and recent heart rate. The logic is in <see cref="HeartViewModel"/>.</summary>
public partial class HeartPage : BasePage
{
    public HeartPage(HeartViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}