using HealthTrackingApp.Services;

namespace HealthTrackingApp.Tests;

public class InputValidatorTests
{
    private static readonly DateTime Evening = new(2026, 12, 15, 21, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan OneDay = TimeSpan.FromHours(24);

    [Theory]
    [InlineData("10000", true)]
    [InlineData(" 10000 ", true)]
    [InlineData("10000asdas d", false)]
    [InlineData("-5", false)]
    [InlineData("12.5", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("100001", false)]
    public void TryParseWholeNumber_AcceptsOnlyDigitsInRange(string? text, bool expected)
    {
        bool isValid = InputValidator.TryParseWholeNumber(text, 1, 100_000, out _);

        Assert.Equal(expected, isValid);
    }

    [Theory]
    [InlineData("72", true)]
    [InlineData("72kg", false)]
    [InlineData("19", false)]
    [InlineData("401", false)]
    public void TryParseDecimal_AcceptsOnlyNumbersInRange(string text, bool expected)
    {
        bool isValid = InputValidator.TryParseDecimal(text, 20, 400, out _);

        Assert.Equal(expected, isValid);
    }

    [Theory]
    [InlineData("alex@example.com", true)]
    [InlineData("alex@example", false)]
    [InlineData("alex", false)]
    [InlineData("Alex <alex@example.com>", false)]
    [InlineData(null, false)]
    public void IsValidEmail_ChecksTheFormat(string? text, bool expected)
    {
        Assert.Equal(expected, InputValidator.IsValidEmail(text));
    }

    [Fact]
    public void CheckPeriod_AcceptsSleepPastMidnight()
    {
        Assert.Null(InputValidator.CheckPeriod(Evening, Evening.AddHours(8), FixedClock.Now, OneDay));
    }

    [Fact]
    public void CheckPeriod_RejectsMoreThanTheLongestPeriod()
    {
        DateTime start = Evening.AddDays(-2);

        Assert.NotNull(InputValidator.CheckPeriod(start, start.AddHours(24.5), FixedClock.Now, OneDay));
    }

    [Fact]
    public void CheckPeriod_RejectsAnEndBeforeTheStart()
    {
        Assert.NotNull(InputValidator.CheckPeriod(Evening, Evening.AddHours(-1), FixedClock.Now, OneDay));
    }

    [Fact]
    public void CheckPeriod_RejectsTheFuture()
    {
        DateTime end = FixedClock.Now.AddMinutes(1);

        Assert.NotNull(InputValidator.CheckPeriod(end.AddHours(-1), end, FixedClock.Now, OneDay));
    }

    [Fact]
    public void CheckPeriod_RejectsMissingValues()
    {
        Assert.NotNull(InputValidator.CheckPeriod(null, Evening, FixedClock.Now, OneDay));
    }
}