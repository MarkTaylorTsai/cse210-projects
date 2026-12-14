using System.Globalization;

namespace Cse210.Final.Foundation4;

/// <summary>One exercise session. Distance is in miles, speed in mph, pace in minutes per mile.</summary>
public abstract class Activity
{
    private readonly DateTime _date;
    private readonly int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutes);
        _date = date;
        _minutes = minutes;
    }

    protected int Minutes => _minutes;

    public abstract double GetDistance();

    public virtual double GetSpeed() => GetDistance() / _minutes * 60;

    public virtual double GetPace() => _minutes / GetDistance();

    public string GetSummary()
    {
        string date = _date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{date} {GetType().Name} ({_minutes} min): Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace {GetPace():0.00} min per mile");
    }
}
