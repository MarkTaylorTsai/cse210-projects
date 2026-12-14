using Cse210.Common;

namespace Cse210.Prove.Develop04;

public abstract class Activity
{
    public const int MinDuration = 5;
    public const int MaxDuration = 600;

    protected Activity(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }

    public string Description { get; }

    /// <summary>Length of the activity in seconds.</summary>
    public int Duration { get; private set; }

    /// <summary>Runs the whole activity: welcome, duration, the activity itself and the closing message.</summary>
    public void ExecuteActivity()
    {
        DisplayStartMessage();
        SetDuration(ConsoleInput.ReadInt(
            $"How long, in seconds, would you like for your session? ({MinDuration}-{MaxDuration}) ",
            MinDuration,
            MaxDuration));

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        Animation.ShowSpinner(3);
        Console.WriteLine();

        PerformActivity();
        DisplayEndMessage();
    }

    public void SetDuration(int seconds)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(seconds, MinDuration);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(seconds, MaxDuration);
        Duration = seconds;
    }

    protected virtual void DisplayStartMessage()
    {
        ConsoleInput.Clear();
        Console.WriteLine($"Welcome to the {Name}.");
        Console.WriteLine();
        Console.WriteLine(Description);
        Console.WriteLine();
    }

    protected abstract void PerformActivity();

    protected virtual void DisplayEndMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!");
        Animation.ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {Duration} seconds of the {Name}.");
        Animation.ShowSpinner(3);
        Console.WriteLine();
    }
}
