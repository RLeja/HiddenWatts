namespace HiddenWatts.Scripts.Gameplay.Data;

public sealed class LoadProfile
{
    public double DayWatts { get; init; }
    public double NightWatts { get; init; }
    public double EfficientDayWatts { get; init; }
    public double EfficientNightWatts { get; init; }
    public double TestWatts { get; init; }
    public double LoggedHours { get; init; }
    public double NecessaryHours { get; init; }
    public string Routine { get; init; } = "";

    public double AvoidableKwh => TestWatts * (LoggedHours - NecessaryHours) / 1000;
}
