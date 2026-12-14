namespace Cse210.Prep.Prep4;

public static class ListMath
{
    public static long Sum(IReadOnlyCollection<int> numbers) => numbers.Sum(n => (long)n);

    /// <summary>Average as a decimal number (the original used integer division).</summary>
    public static double Average(IReadOnlyCollection<int> numbers)
    {
        if (numbers.Count == 0)
        {
            throw new ArgumentException("At least one number is required.", nameof(numbers));
        }

        return (double)Sum(numbers) / numbers.Count;
    }

    /// <summary>Largest number, which may be negative (the original started at 0).</summary>
    public static int Largest(IReadOnlyCollection<int> numbers) => numbers.Max();

    public static int? SmallestPositive(IEnumerable<int> numbers) =>
        numbers.Where(n => n > 0).Select(n => (int?)n).Min();
}
