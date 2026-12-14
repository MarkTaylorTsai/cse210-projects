using Cse210.Prep.Prep1;
using Cse210.Prep.Prep2;
using Cse210.Prep.Prep3;
using Cse210.Prep.Prep4;
using Cse210.Prep.Prep5;

namespace Cse210.Projects.Tests;

public class PrepTests
{
    [Fact]
    public void Prep1_FormatsNameBondStyle()
    {
        Assert.Equal("Your name is Tsai, Mark Tsai.", NameFormatter.Format("Mark", "Tsai"));
    }

    [Theory]
    [InlineData(93, "A")]
    [InlineData(90, "A-")]
    [InlineData(87, "B+")]
    [InlineData(72, "C-")]
    [InlineData(65, "D")]
    [InlineData(40, "F")]
    public void Prep2_LetterGradeWithSign(int percentage, string expected)
    {
        Assert.Equal(expected, Grades.GetLetterGrade(percentage));
    }

    [Theory]
    [InlineData(70, true)]
    [InlineData(65, false)]
    public void Prep2_PassesAtSeventy(int percentage, bool expected)
    {
        Assert.Equal(expected, Grades.HasPassed(percentage));
    }

    [Fact]
    public void Prep3_GuessFeedbackAndWin()
    {
        var game = new MagicNumberGame(42);

        Assert.Equal("Higher", game.Guess(10));
        Assert.Equal("Lower", game.Guess(90));
        Assert.False(game.IsWon);
        Assert.Equal("You guessed it!", game.Guess(42));
        Assert.True(game.IsWon);
        Assert.Equal(3, game.Guesses);
    }

    [Fact]
    public void Prep4_AverageIsNotTruncated_AndLargestCanBeNegative()
    {
        int[] numbers = { 1, 2 };
        Assert.Equal(1.5, ListMath.Average(numbers));
        Assert.Equal(-3, ListMath.Largest(new[] { -7, -3, -10 }));
        Assert.Null(ListMath.SmallestPositive(new[] { -1, -2 }));
        Assert.Equal(2, ListMath.SmallestPositive(new[] { 5, 2, -1 }));
    }

    [Fact]
    public void Prep5_SquareNumber()
    {
        Assert.Equal(81, Squares.SquareNumber(9));
    }
}
