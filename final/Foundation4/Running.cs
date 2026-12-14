namespace Cse210.Final.Foundation4;

public class Running : Activity
{
    private readonly double _distance;

    public Running(DateTime date, int minutes, double distanceMiles)
        : base(date, minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(distanceMiles);
        _distance = distanceMiles;
    }

    public override double GetDistance() => _distance;
}
