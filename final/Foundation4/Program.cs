namespace Cse210.Final.Foundation4;

internal static class Program
{
    private static void Main()
    {
        var activities = new List<Activity>
        {
            new Running(new DateTime(2026, 11, 3), 30, 3.0),
            new Cycling(new DateTime(2026, 11, 4), 45, 12.0),
            new Swimming(new DateTime(2026, 11, 5), 40, 30),
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
