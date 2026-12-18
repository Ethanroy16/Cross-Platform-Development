using HealthTrackingApp.Views;

namespace HealthTrackingApp;

/// <summary>The start pages and the five main pages, plus the routes for the pages that open on top of them.</summary>
public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(AppRoutes.AddExercise, typeof(AddExercisePage));
        Routing.RegisterRoute(AppRoutes.RecordSleep, typeof(RecordSleepPage));
        Routing.RegisterRoute(AppRoutes.RecordMetric, typeof(RecordMetricPage));
        Routing.RegisterRoute(AppRoutes.History, typeof(HistoryPage));
        Routing.RegisterRoute(AppRoutes.Profile, typeof(ProfilePage));
        Routing.RegisterRoute(AppRoutes.EditProfile, typeof(EditProfilePage));
        Routing.RegisterRoute(AppRoutes.Settings, typeof(SettingsPage));
        Routing.RegisterRoute(AppRoutes.About, typeof(AboutPage));
    }
}