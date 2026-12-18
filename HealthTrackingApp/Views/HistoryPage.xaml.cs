using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The trend and past records of one metric. The logic is in <see cref="HistoryViewModel"/>.</summary>
public partial class HistoryPage : BasePage, IQueryAttributable
{
    private readonly HistoryViewModel historyViewModel;

    public HistoryPage(HistoryViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
        historyViewModel = viewModel;
    }

    /// <summary>Called by Shell with the parameters from the route.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (AppRoutes.TryReadMetric(query, out HealthMetric metric))
        {
            historyViewModel.Metric = metric;
        }
    }
}