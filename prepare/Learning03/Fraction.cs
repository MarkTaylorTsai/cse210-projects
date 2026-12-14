namespace Cse210.Prepare.Learning03;

public class Fraction
{
    private int _topNumber;
    private int _bottomNumber;

    public Fraction()
    {
        _topNumber = 1;
        _bottomNumber = 1;
    }

    public Fraction(int top)
    {
        _topNumber = top;
        _bottomNumber = 1;
    }

    public Fraction(int top, int bottom)
    {
        _topNumber = top;
        SetBottom(bottom);
    }

    public void SetTop(int top)
    {
        _topNumber = top;
    }

    public int GetTop()
    {
        return _topNumber;
    }

    public void SetBottom(int bottom)
    {
        if (bottom == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bottom), "The bottom number cannot be zero.");
        }

        _bottomNumber = bottom;
    }

    public int GetBottom()
    {
        return _bottomNumber;
    }

    public string GetFractionString()
    {
        return $"{_topNumber}/{_bottomNumber}";
    }

    public double GetDecimalValue()
    {
        return (double)_topNumber / _bottomNumber;
    }
}
