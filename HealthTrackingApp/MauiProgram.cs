using HealthTrackingApp.Data;
using HealthTrackingApp.MauiServices;
using HealthTrackingApp.Services;
using HealthTrackingApp.ViewModels;
using HealthTrackingApp.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HealthTrackingApp;

/// <summary>Configures the app and registers everything that dependency injection creates.</summary>
public static class MauiProgram
{
    private const string DatabaseFileName = "healthtrack-profile-2.db3";

    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        RegisterServices(builder.Services);
        RegisterPages(builder.Services);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    /// <summary>One shared copy of each service for the whole app.</summary>
    private static void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(Preferences.Default);
        services.AddSingleton(Share.Default);
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<INavigationService, ShellNavigationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IExportService, ExportService>();
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<IHealthDataService, DatabaseHealthDataService>();

#if ANDROID
        services.AddSingleton<IReminderService, AndroidReminderService>();
#elif WINDOWS
        services.AddSingleton<IReminderService, HealthTrackingApp.WinUI.WindowsReminderService>();
#else
        services.AddSingleton<IReminderService, UnsupportedReminderService>();
#endif

        Directory.CreateDirectory(FileSystem.AppDataDirectory);
        string databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
        services.AddDbContextFactory<HealthDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
    }

    /// <summary>A new page and ViewModel each time, so a form always opens empty.</summary>
    private static void RegisterPages(IServiceCollection services)
    {
        services.AddTransient<StartupPage>().AddTransient<StartupViewModel>();
        services.AddTransient<HomePage>().AddTransient<HomeViewModel>();
        services.AddTransient<ExercisePage>().AddTransient<ExerciseListViewModel>();
        services.AddTransient<AddExercisePage>().AddTransient<AddExerciseViewModel>();
        services.AddTransient<ProgressPage>().AddTransient<ProgressViewModel>();
        services.AddTransient<HistoryPage>().AddTransient<HistoryViewModel>();
        services.AddTransient<SleepPage>().AddTransient<SleepViewModel>();
        services.AddTransient<RecordSleepPage>().AddTransient<RecordSleepViewModel>();
        services.AddTransient<HeartPage>().AddTransient<HeartViewModel>();
        services.AddTransient<RecordMetricPage>().AddTransient<RecordMetricViewModel>();
        services.AddTransient<ProfilePage>().AddTransient<ProfileViewModel>();
        services.AddTransient<EditProfilePage>().AddTransient<EditProfileViewModel>();
        services.AddTransient<SettingsPage>().AddTransient<SettingsViewModel>();
        services.AddTransient<AboutPage>();
    }
}