namespace Cse210.Prove.Develop04;

public class BreathingActivity : Activity
{
    public const int BreathInSeconds = 4;
    public const int BreathOutSeconds = 6;

    public BreathingActivity()
        : base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    /// <summary>
    /// Splits the session into breathing steps of at most 4 seconds in and 6 out,
    /// shortening the last step so the total always equals <paramref name="duration"/>.
    /// </summary>
    public static IReadOnlyList<(string Text, int Seconds)> PlanBreaths(int duration)
    {
        var steps = new List<(string Text, int Seconds)>();
        int remaining = duration;
        bool breatheIn = true;

        while (remaining > 0)
        {
            int length = Math.Min(breatheIn ? BreathInSeconds : BreathOutSeconds, remaining);
            steps.Add((breatheIn ? "Breathe in..." : "Now breathe out...", length));
            remaining -= length;
            breatheIn = !breatheIn;
        }

        return steps;
    }

    protected override void PerformActivity()
    {
        foreach ((string text, int seconds) in PlanBreaths(Duration))
        {
            Console.Write($"{text} ");
            Animation.ShowCountdown(seconds);
            Console.WriteLine();
        }
    }
}
