namespace Cse210.Final.Foundation4;

public class Swimming : Activity
{
    /// <summary>One lap is 50 meters; one kilometer is 0.62 miles.</summary>
    private const double MilesPerLap = 50.0 / 1000 * 0.62;

    private readonly int _laps;

    public Swimming(DateTime date, int minutes, int laps)
        : base(date, minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(laps);
        _laps = laps;
    }

    public override double GetDistance() => _laps * MilesPerLap;
}
