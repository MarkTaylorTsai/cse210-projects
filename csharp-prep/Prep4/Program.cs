using Cse210.Common;

namespace Cse210.Prep.Prep4;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Enter a list of numbers, type 0 when finished.");

        var numbers = new List<int>();
        while (true)
        {
            int number = ConsoleInput.ReadInt("Enter number: ");
            if (number == 0)
            {
                break;
            }

            numbers.Add(number);
        }

        if (numbers.Count == 0)
        {
            Console.WriteLine("No numbers were entered.");
            return;
        }

        Console.WriteLine($"The sum is: {ListMath.Sum(numbers)}");
        Console.WriteLine($"The average is: {ListMath.Average(numbers):0.###}");
        Console.WriteLine($"The largest number is: {ListMath.Largest(numbers)}");

        int? smallestPositive = ListMath.SmallestPositive(numbers);
        if (smallestPositive.HasValue)
        {
            Console.WriteLine($"The smallest positive number is: {smallestPositive}");
        }

        Console.WriteLine("The sorted list is:");
        foreach (int value in numbers.Order())
        {
            Console.WriteLine(value);
        }
    }
}
