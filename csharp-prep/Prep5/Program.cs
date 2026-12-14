using Cse210.Common;

namespace Cse210.Prep.Prep5;

internal static class Program
{
    private static void Main()
    {
        DisplayWelcome();
        string name = PromptUserName();
        int number = PromptUserNumber();
        long square = Squares.SquareNumber(number);
        DisplayResult(name, square);
    }

    private static void DisplayWelcome() => Console.WriteLine("Welcome to the program!");

    private static string PromptUserName() => ConsoleInput.ReadLine("Please enter your name: ").Trim();

    private static int PromptUserNumber() => ConsoleInput.ReadInt("Please enter your favorite number: ");

    private static void DisplayResult(string name, long square) =>
        Console.WriteLine($"Brother {name}, the square of your number is {square}");
}
