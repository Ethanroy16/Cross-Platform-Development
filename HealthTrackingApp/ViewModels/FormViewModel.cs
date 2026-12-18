using HealthTrackingApp.Services;

namespace HealthTrackingApp.ViewModels;

/// <summary>Adds an on-page error message to ViewModels that check user input.</summary>
public abstract class FormViewModel(IDialogService dialogs) : BaseViewModel(dialogs)
{
    /// <summary>Every problem with the form, one per line. Empty when the form is fine.</summary>
    public string ErrorMessage
    {
        get;
        private set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(HasErrors));
            }
        }
    } = string.Empty;

    public bool HasErrors => ErrorMessage.Length > 0;

    /// <summary>Shows the problems. Returns true when there are none and the form can be saved.</summary>
    protected bool ShowErrors(params IEnumerable<string?> errors)
    {
        ErrorMessage = string.Join(Environment.NewLine, errors.Where(error => !string.IsNullOrEmpty(error)));
        return !HasErrors;
    }
}