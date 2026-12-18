using HealthTrackingApp.Models;

namespace HealthTrackingApp.Services;

/// <summary>Made-up records for trying out the dashboard and charts. Only added when the user asks for them.</summary>
public static class SampleData
{
    private const int DaysOfHistory = 30;

    // Index 0 is today, index 1 is yesterday, and so on. The week repeats further back.
    private static readonly int[] Steps = [8450, 10200, 7930, 9200, 7350, 8100, 6200];
    private static readonly int[] WaterMl = [1700, 2000, 1500, 2100, 1800, 1900, 1600];
    private static readonly int[] HeartRates = [72, 61, 60, 64, 66, 62, 63];
    private static readonly int[] SleepMinutes = [444, 462, 485, 450, 430, 470, 455];
    private static readonly double[] WeeklyWeights = [72.4, 72.8, 73.1, 73.5];

    /// <summary>Creates 30 days of records up to today. They have no owner until they are saved.</summary>
    public static IReadOnlyList<HealthRecord> CreateRecords(DateTime now)
    {
        // Midnight, so anything the user records today is always newer than the sample.
        DateTime today = now.Date;
        List<HealthRecord> records = [];

        for (int day = 0; day < DaysOfHistory; day++)
        {
            AddDailyRecords(records, today.AddDays(-day), day);
        }

        for (int week = 0; week < WeeklyWeights.Length; week++)
        {
            records.Add(new WeightRecord { RecordedAt = today.AddDays(-7 * week), WeightKg = WeeklyWeights[week] });
        }

        records.Add(CreateExercise(today, 1, 1, 45, 180, ExerciseIntensity.Low, "Morning walk around the local area."));
        records.Add(CreateExercise(today, 3, 2, 30, 320, ExerciseIntensity.High, "Morning run around the park."));
        records.Add(CreateExercise(today, 5, 3, 60, 450, ExerciseIntensity.Medium, "Cycling around the countryside."));
        records.Add(CreateExercise(today, 8, 4, 40, 350, ExerciseIntensity.Medium, "Swimming session at the local pool."));
        records.Add(CreateExercise(today, 10, 5, 75, 520, ExerciseIntensity.High, "Upper body and strength training session."));
        records.Add(CreateExercise(today, 12, 6, 90, 680, ExerciseIntensity.High, "Competitive five-a-side football match."));

        return records;
    }

    private static void AddDailyRecords(List<HealthRecord> records, DateTime date, int day)
    {
        int index = day % Steps.Length;
        DateTime bedtime = date.AddHours(-1);

        records.Add(new StepRecord { RecordedAt = date, StepCount = Steps[index] });
        records.Add(new WaterRecord { RecordedAt = date, AmountMl = WaterMl[index] });
        records.Add(new HeartRateReading { RecordedAt = date, BeatsPerMinute = HeartRates[index] });
        records.Add(new SleepSession
        {
            SleepDateTime = bedtime,
            WakeDateTime = bedtime.AddMinutes(SleepMinutes[index]),
            Quality = SleepQuality.Good
        });
    }

    private static ExerciseSession CreateExercise(
        DateTime today, int daysAgo, int typeId, int minutes, int calories, ExerciseIntensity intensity, string notes)
    {
        DateTime start = today.AddDays(-daysAgo).AddHours(9);

        return new ExerciseSession
        {
            ExerciseTypeId = typeId,
            StartedAt = start,
            EndedAt = start.AddMinutes(minutes),
            CaloriesBurned = calories,
            Intensity = intensity,
            Notes = notes
        };
    }
}