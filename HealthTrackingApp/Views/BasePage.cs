using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>Connects a page to its ViewModel and reloads the data each time the page appears.</summary>
public abstract class BasePage : ContentPage
{
    private readonly BaseViewModel viewModel;

    protected BasePage(BaseViewModel viewModel)
    {
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.LoadCommand.Execute(null);
    }
}
