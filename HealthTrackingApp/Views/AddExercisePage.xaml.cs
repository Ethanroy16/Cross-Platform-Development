using HealthTrackingApp.ViewModels;

namespace HealthTrackingApp.Views;

/// <summary>The exercise form. The logic is in <see cref="AddExerciseViewModel"/>.</summary>
public partial class AddExercisePage : BasePage, IQueryAttributable
{
    private readonly AddExerciseViewModel formViewModel;

    public AddExercisePage(AddExerciseViewModel viewModel)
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