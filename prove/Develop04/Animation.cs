namespace Cse210.Prove.Develop04;

/// <summary>Console animations used while the user pauses.</summary>
public static class Animation
{
    private static readonly string[] SpinnerFrames = { "|", "/", "-", "\\" };

    /// <summary>Shows a spinning line for <paramref name="seconds"/> seconds.</summary>
    public static void ShowSpinner(int seconds)
    {
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int frame = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(SpinnerFrames[frame]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            frame = (frame + 1) % SpinnerFrames.Length;
        }
    }

    /// <summary>Counts down from <paramref name="seconds"/> to 1 in place.</summary>
    public static void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            string text = i.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Console.Write(text);
            Thread.Sleep(1000);
            Console.Write(new string('\b', text.Length) + new string(' ', text.Length) + new string('\b', text.Length));
        }
    }
}
