using Cse210.Common;

namespace Cse210.Prep.Prep2;

internal static class Program
{
    private static void Main()
    {
        int grade = ConsoleInput.ReadInt("What is your grade percentage? (do not include the % sign) ", 0, 100);

        Console.WriteLine($"Your grade is {Grades.GetLetterGrade(grade)}!");
        Console.WriteLine(Grades.HasPassed(grade) ? "You passed!" : "Gotta try harder next time kid!");
    }
}
