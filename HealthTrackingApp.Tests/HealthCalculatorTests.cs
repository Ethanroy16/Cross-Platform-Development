using HealthTrackingApp.Models;
using HealthTrackingApp.Services;

namespace HealthTrackingApp.Tests;

public class HealthCalculatorTests
{
    private static readonly DateTime Today = FixedClock.Now.Date;

    [Theory]
    [InlineData(5000, 10000, 0.5)]
    [InlineData(12000, 10000, 1)]
    [InlineData(100, 0, 0)]
    public void GoalProgress_StaysBetweenZeroAndOne(double actual, double goal, double expected)
    {
        Assert.Equal(expected, HealthCalculator.GoalProgress(actual, goal), 3);
    }

    [Theory]
    [InlineData(2005, 12, 16, 21)]
    [InlineData(2005, 12, 17, 20)]
    public void CalculateAge_ChecksWhetherTheBirthdayHasPassed(int year, int month, int day, int expected)
    {
        DateTime dateOfBirth = new(year, month, day, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal(expected, HealthCalculator.CalculateAge(dateOfBirth, Today));
    }

    [Fact]
    public void SleepSession_From2100To2130_IsThirtyMinutes()
    {
        DateTime asleep = new(2026, 12, 15, 21, 0, 0, DateTimeKind.Utc);
        SleepSession session = new() { SleepDateTime = asleep, WakeDateTime = asleep.AddMinutes(30) };

        Assert.Equal("0h 30m", HealthCalculator.FormatDuration(session.Duration));
    }

    [Fact]
    public void BuildDailySeries_AddsUpStepsAndKeepsEmptyDays()
    {
        StepRecord[] records =
        [
            new() { RecordedAt = Today, StepCount = 3000 },
            new() { RecordedAt = Today.AddHours(9), StepCount = 2000 }
        ];

        IReadOnlyList<ChartPoint> points =
            HealthCalculator.BuildDailySeries(records, MetricInfo.For(HealthMetric.Steps), Today, 7);

        Assert.Equal(7, points.Count);
        Assert.Equal(5000, points[6].Value, 3);
        Assert.Equal(0, points[0].Value, 3);
    }

    [Fact]
    public void BuildDailySeries_AveragesHeartRateAndSkipsEmptyDays()
    {
        HeartRateReading[] records =
        [
            new() { RecordedAt = Today, BeatsPerMinute = 60 },
            new() { RecordedAt = Today.AddHours(9), BeatsPerMinute = 70 }
        ];

        IReadOnlyList<ChartPoint> points =
            HealthCalculator.BuildDailySeries(records, MetricInfo.For(HealthMetric.HeartRate), Today, 7);

        ChartPoint point = Assert.Single(points);
        Assert.Equal(65, point.Value, 3);
    }
}