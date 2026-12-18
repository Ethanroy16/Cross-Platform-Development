using HealthTrackingApp.Models;
using HealthTrackingApp.Services;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Tests;

public class SettingsTests : EmptyDatabaseTest
{
    private readonly FakeSettings settings = new();
    private readonly FakeReminders reminders = new();
    private readonly FakeExporter exporter = new();

    [Fact]
    public async Task SampleData_IsAddedOnce()
    {
        DateTime today = FixedClock.Now.Date;
        await SaveTestProfileAsync();
        SettingsViewModel viewModel = CreateViewModel();

        await viewModel.AddSampleDataCommand.ExecuteAsync(null);
        await viewModel.AddSampleDataCommand.ExecuteAsync(null);

        IReadOnlyList<HealthRecord> steps =
            await Data.GetRecordsAsync(HealthMetric.Steps, today.AddDays(-60), today.AddDays(1));
        Assert.Equal(30, steps.Count);
    }

    [Fact]
    public void Reminders_FollowTheSwitchAndTheTime()
    {
        SettingsViewModel viewModel = CreateViewModel();

        viewModel.RemindersEnabled = true;
        viewModel.ReminderTime = new TimeSpan(9, 30, 0);
        Assert.Equal(new TimeSpan(9, 30, 0), reminders.ActiveTime);

        viewModel.RemindersEnabled = false;
        Assert.Null(reminders.ActiveTime);
    }

    [Fact]
    public void Reminders_WithoutPermission_TurnTheSwitchBackOff()
    {
        reminders.IsAllowed = false;
        SettingsViewModel viewModel = CreateViewModel();

        viewModel.RemindersEnabled = true;

        Assert.False(viewModel.RemindersEnabled);
        Assert.Equal("Reminders are off", Assert.Single(Dialogs.Titles));
    }

    [Theory]
    [InlineData(9, 17)]
    [InlineData(10, 17)]
    [InlineData(20, 16)]
    public void NextTime_IsTodayOrTomorrow(int hour, int expectedDay)
    {
        // The test clock says 10:00 on 16 December.
        DateTime next = Reminder.NextTime(FixedClock.Now, TimeSpan.FromHours(hour));

        Assert.Equal(new DateTime(2026, 12, expectedDay, hour, 0, 0, DateTimeKind.Utc), next);
    }

    [Fact]
    public async Task Export_WithNoRecords_ExplainsWhy()
    {
        await SaveTestProfileAsync();

        await CreateViewModel().ExportCommand.ExecuteAsync(null);

        Assert.Null(exporter.Content);
        Assert.Equal("Nothing to export", Assert.Single(Dialogs.Titles));
    }

    [Fact]
    public void Csv_HasOneLinePerRecord_AndEscapesNotes()
    {
        HealthRecord[] records =
        [
            new WaterRecord { RecordedAt = FixedClock.Now, AmountMl = 500, Notes = "Cold, \"fizzy\"" },
            new StepRecord { RecordedAt = FixedClock.Now, StepCount = 1000, Notes = "=1+1" }
        ];

        string[] lines = CsvExporter.Create(records).Split(Environment.NewLine);

        Assert.Equal("Date,Type,Value,Unit,Notes", lines[0]);
        Assert.Equal("2026-12-16 10:00,Water,500,ml,\"Cold, \"\"fizzy\"\"\"", lines[1]);
        Assert.Equal("2026-12-16 10:00,Steps,1000,steps,\"'=1+1\"", lines[2]);
    }

    private SettingsViewModel CreateViewModel() =>
        new(settings, reminders, Data, exporter, Navigation, Dialogs, Clock);

    private sealed class FakeExporter : IExportService
    {
        public string? Content { get; private set; }

        public Task<string?> ExportAsync(string fileName, string content)
        {
            Content = content;
            return Task.FromResult<string?>(null);
        }
    }
}