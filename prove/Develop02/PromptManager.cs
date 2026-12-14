namespace Cse210.Prove.Develop02;

public class PromptManager
{
    private readonly List<string> _prompts;
    private readonly Random _random;

    public PromptManager(Random? random = null)
    {
        _random = random ?? Random.Shared;
        _prompts = new List<string>
        {
            "Who was the most interesting person I interacted with today?",
            "What was the best part of my day?",
            "How did I see the hand of the Lord in my life today?",
            "What was the strongest emotion I felt today?",
            "If I had one thing I could do over today, what would it be?",
        };
    }

    public IReadOnlyList<string> Prompts => _prompts;

    public string GetRandomPrompt()
    {
        return _prompts[_random.Next(_prompts.Count)];
    }
}
