using Cse210.Common;

namespace Cse210.Prove.Develop04;

public class ReflectionActivity : Activity
{
    public const int SecondsPerQuestion = 10;

    private readonly List<string> _reflectionPrompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless.",
    };

    private readonly List<string> _reflectionQuestions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?",
    };

    private readonly Random _random;

    public ReflectionActivity(Random? random = null)
        : base("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        _random = random ?? Random.Shared;
    }

    public string GetRandomPrompt()
    {
        return _reflectionPrompts[_random.Next(_reflectionPrompts.Count)];
    }

    /// <summary>Questions in a random order with no repeats, as many as fit in the session.</summary>
    public IReadOnlyList<string> GetQuestionsForSession(int duration)
    {
        int count = Math.Clamp(duration / SecondsPerQuestion, 1, _reflectionQuestions.Count);
        return _reflectionQuestions.OrderBy(_ => _random.Next()).Take(count).ToList();
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {GetRandomPrompt()} ---");
        Console.WriteLine();
        ConsoleInput.ReadLine("When you have something in mind, press enter to continue.");

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");
        Console.Write("You may begin in: ");
        Animation.ShowCountdown(5);
        ConsoleInput.Clear();

        IReadOnlyList<string> questions = GetQuestionsForSession(Duration);
        int secondsEach = Math.Max(1, Duration / questions.Count);
        foreach (string question in questions)
        {
            Console.Write($"> {question} ");
            Animation.ShowSpinner(secondsEach);
            Console.WriteLine();
        }
    }
}
