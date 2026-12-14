namespace Cse210.Final.Foundation4;

public class Cycling : Activity
{
    private readonly double _speed;

    public Cycling(DateTime date, int minutes, double speedMph)
        : base(date, minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speedMph);
        _speed = speedMph;
    }

    public override double GetDistance() => _speed * Minutes / 60;

    public override double GetSpeed() => _speed;

    public override double GetPace() => 60 / _speed;
}
