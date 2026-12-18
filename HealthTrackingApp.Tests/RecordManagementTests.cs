using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HealthTrackingApp.Tests;

public class RecordManagementTests : ProfileTest
{
    [Theory]
    [InlineData(true, 6)]
    [InlineData(false, 7)]
    public async Task History_Delete_OnlyRemovesTheRecordAfterAYes(bool answer, int expectedCount)
    {
        Dialogs.Answer = answer;
        HistoryViewModel viewModel = new(Data, Navigation, Dialogs, Clock) { Metric = HealthMetric.Steps };
        await viewModel.LoadCommand.ExecuteAsync(null);

        await DeleteAsync(viewModel.Items[0].DeleteCommand);

        Assert.Equal(expectedCount, viewModel.Items.Count);
    }

    [Fact]
    public async Task Exercise_Delete_RemovesTheSession()
    {
        ExerciseListViewModel viewModel = new(Data, Navigation, Dialogs, Clock);
        await viewModel.LoadCommand.ExecuteAsync(null);
        int countBefore = viewModel.Sessions.Count;

        await DeleteAsync(viewModel.Sessions[0].DeleteCommand);

        Assert.Equal(countBefore - 1, viewModel.Sessions.Count);
    }

    private static Task DeleteAsync(System.Windows.Input.ICommand? command) =>
        Assert.IsAssignableFrom<CommunityToolkit.Mvvm.Input.IAsyncRelayCommand>(command).ExecuteAsync(null);
}