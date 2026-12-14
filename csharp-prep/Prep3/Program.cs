using Cse210.Common;

namespace Cse210.Prep.Prep3;

internal static class Program
{
    private static void Main()
    {
        bool playAgain = true;
        while (playAgain)
        {
            var game = new MagicNumberGame(Random.Shared.Next(MagicNumberGame.Min, MagicNumberGame.Max + 1));

            while (!game.IsWon)
            {
                int guess = ConsoleInput.ReadInt("What is the magic number? ", MagicNumberGame.Min, MagicNumberGame.Max);
                Console.WriteLine(game.Guess(guess));
            }

            Console.WriteLine($"You took {game.Guesses} {(game.Guesses == 1 ? "guess" : "guesses")}.");
            playAgain = ConsoleInput.ReadLine("Play again? (yes/no) ").Trim().StartsWith('y');
        }
    }
}
