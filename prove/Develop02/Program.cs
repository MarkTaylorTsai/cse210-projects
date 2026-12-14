using Cse210.Common;

namespace Cse210.Prove.Develop02;

internal static class Program
{
    private static readonly Journal Journal = new Journal();
    private static readonly FileManager FileManager = new FileManager();
    private static readonly PromptManager PromptManager = new PromptManager();

    private static void Main()
    {
        Console.WriteLine("Welcome to the journal program!");

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");

            switch (ConsoleInput.ReadLine("What would you like to do? ").Trim())
            {
                case "1":
                    WriteNewEntry();
                    break;
                case "2":
                    DisplayJournal();
                    break;
                case "3":
                    LoadJournal();
                    break;
                case "4":
                    SaveJournal();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid number, please try again.");
                    break;
            }
        }
    }

    private static void WriteNewEntry()
    {
        string prompt = PromptManager.GetRandomPrompt();
        Console.WriteLine($"Today's prompt: {prompt}");
        string response = ConsoleInput.ReadLine("Your response: ");
        string date = DateTime.Now.ToShortDateString();
        Journal.AddEntry(new JournalEntry(prompt, date, response));
    }

    private static void DisplayJournal()
    {
        Console.WriteLine("Journal Entries:");
        Journal.DisplayAllEntries();
    }

    private static void SaveJournal()
    {
        string filename = ConsoleInput.ReadLine("Enter filename to save: ").Trim();
        try
        {
            FileManager.SaveJournal(filename, Journal.GetEntries());
            Console.WriteLine("Journal saved successfully.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"Could not save the journal: {ex.Message}");
        }
    }

    private static void LoadJournal()
    {
        string filename = ConsoleInput.ReadLine("Enter filename to load: ").Trim();
        if (!File.Exists(filename))
        {
            Console.WriteLine($"Could not find the file \"{filename}\".");
            return;
        }

        Journal.SetEntries(FileManager.LoadJournal(filename));
        Console.WriteLine($"Loaded {Journal.GetEntries().Count} entries.");
    }
}
