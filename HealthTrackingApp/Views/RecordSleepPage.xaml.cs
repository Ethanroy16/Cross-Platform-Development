using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The sleep form. The logic is in <see cref="RecordSleepViewModel"/>.</summary>
public partial class RecordSleepPage : BasePage, IQueryAttributable
{
    private readonly RecordSleepViewModel formViewModel;

    public RecordSleepPage(RecordSleepViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
        formViewModel = viewModel;
    }

    /// <summary>Called by Shell. The route only has an id when the user is editing a record.</summary>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (AppRoutes.TryReadRecordId(query, out int id))
        {
            formViewModel.RecordId = id;
        }
    }
}