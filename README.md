# HealthTrack

Cross Platform Development project by Ethan Curran (L00181476@atu.ie).

HealthTrack is a .NET MAUI app for recording steps, water, exercise, sleep, heart rate and weight, and for seeing how they change over time. It is a personal wellbeing tracker. It does not give medical advice or a diagnosis.

## Run it

1. Install the .NET 10 SDK and the .NET MAUI workload.
2. Open `HealthTrackingApp/HealthTrackingApp.slnx` in Visual Studio.
3. Choose Windows or an Android emulator and press F5.
4. Fill in your profile. To see the charts with data in them, open Profile > Settings and choose **Add sample data**.

Run the unit tests from Test Explorer, or with:

```
dotnet test HealthTrackingApp.Tests
```

GitHub Actions also runs the tests and builds the app for Android and Windows on every push to a branch and every pull request into `main`. The steps are in `.github/workflows/main.yml`.

## How the code is organised

The app uses MVVM. A page binds to a ViewModel, and the ViewModel uses services through interfaces.

| Folder | Contents |
| --- | --- |
| `Models` | Plain classes (POCOs) for the data |
| `Data` | The SQLite database, through Entity Framework Core |
| `Services` | Interfaces, calculations, export and input checks. No .NET MAUI code |
| `MauiServices` | Navigation, alerts, preferences and sharing, built on .NET MAUI |
| `Platforms` | The daily reminder, written separately for Android and Windows |
| `ViewModels` | The logic behind each page |
| `Views` | The XAML pages |
| `Controls` | The trend chart and the bottom navigation bar |
| `Resources/Styles` | The colour scheme and the control styles |
| `HealthTrackingApp.Tests` | xUnit tests for the database, validation, calculations, ViewModels and colour contrast |

## Data model

| Table | Columns |
| --- | --- |
| UserProfile | Id, FullName, Email, DateOfBirth, HeightCm, ActivityLevel |
| HealthGoals | Id, UserId, DailySteps, DailyWaterMl, SleepHours, WeeklyExerciseMinutes, TargetWeightKg |
| ExerciseType | Id, Name, ImageFile |
| ExerciseSession | Id, UserId, ExerciseTypeId, StartedAt, EndedAt, Intensity, CaloriesBurned, Notes |
| SleepSession | Id, UserId, SleepDateTime, WakeDateTime, Quality, NightAwakenings, HadNap, CaffeineDrinks, Notes |
| HeartRateReading | Id, UserId, RecordedAt, BeatsPerMinute, Notes |
| StepRecord | Id, UserId, RecordedAt, StepCount, Notes |
| WaterRecord | Id, UserId, RecordedAt, AmountMl, Notes |
| WeightRecord | Id, UserId, RecordedAt, WeightKg, Notes |

Age and durations are calculated when needed, so they are not stored.

The database is created the first time the app runs, as `healthtrack-profile-2.db3` in the app's own data folder. It is created with `EnsureCreated`, which does not change an existing file. After changing a model, delete the file or uninstall the app so that it is created again.

## Current limits

- Data is stored only on this device. The database file is not encrypted.
- There is one profile per device. Accounts and login are outside the scope of the project.
- On Windows the daily reminder only appears while the app is open, because the Windows App SDK cannot schedule notifications. On Android it stops after the phone restarts, until the app is opened again.
- Reminders are not built for iOS and Mac.
