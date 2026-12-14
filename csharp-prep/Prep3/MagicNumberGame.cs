namespace Cse210.Prep.Prep3;

public class MagicNumberGame
{
    public const int Min = 1;
    public const int Max = 100;

    private readonly int _magicNumber;

    public MagicNumberGame(int magicNumber)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(magicNumber, Min);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(magicNumber, Max);
        _magicNumber = magicNumber;
    }

    public int Guesses { get; private set; }

    public bool IsWon { get; private set; }

    /// <summary>Returns "Higher", "Lower" or "You guessed it!".</summary>
    public string Guess(int guess)
    {
        Guesses++;
        if (guess < _magicNumber)
        {
            return "Higher";
        }

        if (guess > _magicNumber)
        {
            return "Lower";
        }

        IsWon = true;
        return "You guessed it!";
    }
}
