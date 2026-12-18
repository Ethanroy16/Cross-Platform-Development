using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Tests;

public class EditRecordTests : ProfileTest
{
    [Theory]
    [InlineData(HealthMetric.Steps, "recordmetric?metric=Steps&id=")]
    [InlineData(HealthMetric.Sleep, "recordsleep?id=")]
    [InlineData(HealthMetric.Exercise, "addexercise?id=")]
    public async Task History_Edit_OpensTheRightForm(HealthMetric metric, string expectedStart)
    {
        HealthRecord record = await GetLatestAsync(metric);

        Assert.Equal($"{expectedStart}{record.Id}", AppRoutes.EditFor(record));
    }

    [Fact]
    public async Task Metric_Edit_ChangesTheRecordWithoutAddingOne()
    {
        HealthRecord original = await GetLatestAsync(HealthMetric.HeartRate);
        int countBefore = await CountAsync(HealthMetric.HeartRate);
        RecordMetricViewModel viewModel = new(Data, Navigation, Dialogs, Clock)
        {
            Metric = HealthMetric.HeartRate,
            RecordId = original.Id
        };
        await viewModel.LoadCommand.ExecuteAsync(null);
        Assert.Equal("72", viewModel.ValueText);
        viewModel.ValueText = "75";

        await viewModel.SaveCommand.ExecuteAsync(null);

        HealthRecord? changed = await Data.GetRecordAsync(HealthMetric.HeartRate, original.Id);
        Assert.Equal(75, changed?.Value ?? 0, 3);
        Assert.Equal(original.OccurredAt, changed?.OccurredAt);
        Assert.Equal(countBefore, await CountAsync(HealthMetric.HeartRate));
    }

    [Fact]
    public async Task Sleep_Edit_FillsTheFormAndSaves()
    {
        HealthRecord original = await GetLatestAsync(HealthMetric.Sleep);
        RecordSleepViewModel viewModel = new(Data, Navigation, Dialogs, Clock) { RecordId = original.Id };
        await viewModel.LoadCommand.ExecuteAsync(null);
        Assert.Equal(SleepQuality.Good, viewModel.SelectedQuality?.Value);
        viewModel.Awakenings = 3;

        await viewModel.SaveCommand.ExecuteAsync(null);

        SleepSession changed = Assert.IsType<SleepSession>(
            await Data.GetRecordAsync(HealthMetric.Sleep, original.Id));
        Assert.Equal(3, changed.NightAwakenings);
        Assert.Equal(original.OccurredAt, changed.WakeDateTime);
    }

    [Fact]
    public async Task Exercise_Edit_FillsTheFormAndSaves()
    {
        HealthRecord original = await GetLatestAsync(HealthMetric.Exercise);
        AddExerciseViewModel viewModel = new(Data, Navigation, Dialogs, Clock) { RecordId = original.Id };
        await viewModel.LoadCommand.ExecuteAsync(null);
        Assert.Equal("Walking", viewModel.SelectedType?.Name);
        viewModel.CaloriesText = "200";

        await viewModel.SaveCommand.ExecuteAsync(null);

        ExerciseSession changed = Assert.IsType<ExerciseSession>(
            await Data.GetRecordAsync(HealthMetric.Exercise, original.Id));
        Assert.Equal(200, changed.CaloriesBurned);
        Assert.Equal(original.Value, changed.Value, 3);
    }

    [Fact]
    public async Task Edit_OfADeletedRecord_GoesBack()
    {
        HealthRecord record = await GetLatestAsync(HealthMetric.Water);
        await Data.DeleteRecordAsync(record);
        RecordMetricViewModel viewModel = new(Data, Navigation, Dialogs, Clock)
        {
            Metric = HealthMetric.Water,
            RecordId = record.Id
        };

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(AppRoutes.Back, Assert.Single(Navigation.Routes));
    }

    private async Task<HealthRecord> GetLatestAsync(HealthMetric metric)
    {
        HealthRecord? record = await Data.GetLatestRecordAsync(metric);
        Assert.NotNull(record);
        return record;
    }

    private async Task<int> CountAsync(HealthMetric metric)
    {
        IReadOnlyList<HealthRecord> records =
            await Data.GetRecordsAsync(metric, DateTime.MinValue, DateTime.MaxValue);
        return records.Count;
    }
}