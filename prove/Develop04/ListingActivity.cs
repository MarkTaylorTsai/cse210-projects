using Cse210.Common;

namespace Cse210.Prove.Develop04;

public class ListingActivity : Activity
{
    private readonly List<string> _listingPrompts = new List<string>
    {
        "List things you're grateful for today.",
        "What are personal strengths that you're proud of?",
        "Who are people that have positively influenced your life?",
        "What are some achievements you've accomplished this year?",
        "Name happy moments you've experienced this past week.",
        "What are some skills or talents that you possess?",
        "List some acts of kindness you've witnessed or done recently.",
        "What are some goals you've set for yourself and achieved?",
        "Who are friends or family members that you appreciate, and why?",
        "What are some lessons you've learned that have shaped who you are?",
    };

    private readonly Random _random;

    public ListingActivity(Random? random = null)
        : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _random = random ?? Random.Shared;
    }

    public string GetRandomPrompt()
    {
        return _listingPrompts[_random.Next(_listingPrompts.Count)];
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($" --- {GetRandomPrompt()} ---");
        Console.Write("You may begin in: ");
        Animation.ShowCountdown(5);
        Console.WriteLine();

        var items = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        while (DateTime.Now < endTime)
        {
            string item = ConsoleInput.ReadLine("> ").Trim();
            if (item.Equals("done", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (item.Length > 0)
            {
                items.Add(item);
            }
        }

        Console.WriteLine($"You listed {items.Count} items!");
    }
}
