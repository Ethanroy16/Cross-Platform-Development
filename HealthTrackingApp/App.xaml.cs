using HealthTrackingApp.Services;

namespace HealthTrackingApp;

/// <summary>Starts the app with the saved theme and the Shell.</summary>
public partial class App : Application
{
    private readonly ISettingsService settings;

    public App(ISettingsService settings)
    {
        InitializeComponent();
        this.settings = settings;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        settings.ApplyTheme();
        return new Window(new AppShell());
    }
}