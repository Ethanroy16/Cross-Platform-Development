using System.Globalization;
using System.Net.Mail;

namespace HealthTrackingApp.Services;

/// <summary>Checks what the user typed before it is saved.</summary>
public static class InputValidator
{
    private const NumberStyles DecimalStyle =
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    private const NumberStyles WholeNumberStyle =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    /// <summary>Accepts digits only, so "10000asdas d" is rejected.</summary>
    public static bool TryParseWholeNumber(string? text, int min, int max, out int value) =>
        int.TryParse(text, WholeNumberStyle, CultureInfo.CurrentCulture, out value)
        && value >= min
        && value <= max;

    /// <summary>Accepts digits and one decimal separator.</summary>
    public static bool TryParseDecimal(string? text, double min, double max, out double value) =>
        double.TryParse(text, DecimalStyle, CultureInfo.CurrentCulture, out value)
        && value >= min
        && value <= max;

    /// <summary>Checks for the form name@domain.tld.</summary>
    public static bool IsValidEmail(string? text)
    {
        string email = text?.Trim() ?? string.Empty;

        return MailAddress.TryCreate(email, out MailAddress? address)
            && address.Address == email
            && address.Host.Contains('.');
    }

    /// <summary>Joins a date picker and a time picker into one value.</summary>
    public static DateTime? Combine(DateTime? date, TimeSpan? time) => date?.Date + time;

    /// <summary>Returns a message when the period is not possible, or null when it is fine.</summary>
    public static string? CheckPeriod(DateTime? start, DateTime? end, DateTime now, TimeSpan longest)
    {
        if (start is null || end is null)
        {
            return "Choose a start and an end.";
        }

        if (end <= start)
        {
            return "The end must be after the start. Check both dates.";
        }

        if (end > now)
        {
            return "The end cannot be in the future.";
        }

        return end - start > longest
            ? $"That is longer than {longest.TotalHours:0} hours. Check both dates."
            : null;
    }
}