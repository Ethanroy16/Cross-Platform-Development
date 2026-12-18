using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Tests;

public class QuickAddTests : ProfileTest
{
    [Fact]
    public async Task AddWater_RecordsOneGlassAndUpdatesTheTile()
    {
        HomeViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        string tileBefore = viewModel.WaterTile.Value;

        await viewModel.AddWaterCommand.ExecuteAsync(null);

        HealthRecord? latest = await Data.GetLatestRecordAsync(HealthMetric.Water);
        Assert.Equal(250, latest?.Value ?? 0, 3);
        Assert.NotEqual(tileBefore, viewModel.WaterTile.Value);
        Assert.True(viewModel.CanUndoWater);
    }

    [Fact]
    public async Task UndoWater_RemovesOnlyTheGlassJustAdded()
    {
        HomeViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        string tileBefore = viewModel.WaterTile.Value;

        await viewModel.AddWaterCommand.ExecuteAsync(null);
        await viewModel.UndoWaterCommand.ExecuteAsync(null);

        Assert.Equal(tileBefore, viewModel.WaterTile.Value);
        Assert.False(viewModel.CanUndoWater);
    }

    [Fact]
    public async Task UndoWater_IsNotOfferedAfterLeavingThePage()
    {
        HomeViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.AddWaterCommand.ExecuteAsync(null);

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.False(viewModel.CanUndoWater);
    }
}