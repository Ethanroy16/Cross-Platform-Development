using HealthTrackingApp.Models;
using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The form for steps, water, heart rate and weight. The logic is in <see cref="RecordMetricViewModel"/>.</summary>
public partial class RecordMetricPage : BasePage, IQueryAttributable
{
    private readonly RecordMetricViewModel recordViewModel;

    public RecordMetricPage(RecordMetricViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
        recordViewModel = viewModel;
    }

    /// <summary>Called by Shell with the parameters from the route.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (AppRoutes.TryReadMetric(query, out HealthMetric metric))
        {
            recordViewModel.Metric = metric;
        }

        // After the metric, because the id is looked up in that metric's table.
        if (AppRoutes.TryReadRecordId(query, out int id))
        {
            recordViewModel.RecordId = id;
        }
    }
}