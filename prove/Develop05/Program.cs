using Cse210.Common;
using Cse210.Prove.Develop05.Models;
using Cse210.Prove.Develop05.Services;

namespace Cse210.Prove.Develop05;

internal static class Program
{
    private static readonly GoalService Goals = new GoalService();
    private static readonly FileService Files = new FileService();

    private static void Main()
    {
        Console.WriteLine("Welcome to Eternal Quest!");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {Goals.Score} points (level {Goals.Level}).");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            switch (ConsoleInput.ReadLine("Select a choice from the menu: ").Trim())
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    private static void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int type = ConsoleInput.ReadInt("Which type of goal would you like to create? ", 1, 3);

        string name = ReadRequired("What is the name of your goal? ");
        string description = ConsoleInput.ReadLine("What is a short description of it? ");
        int points = ConsoleInput.ReadInt("What is the amount of points associated with this goal? ", 0, 1_000_000);

        GoalBase goal = type switch
        {
            1 => new SimpleGoal(name, description, points),
            2 => new EternalGoal(name, description, points),
            _ => new ChecklistGoal(
                name,
                description,
                points,
                ConsoleInput.ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1, 10_000),
                ConsoleInput.ReadInt("What is the bonus for accomplishing it that many times? ", 0, 1_000_000)),
        };

        Goals.AddGoal(goal);
        Console.WriteLine($"Added \"{goal.Name}\".");
    }

    private static void ListGoals()
    {
        if (Goals.Goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < Goals.Goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Goals.Goals[i].GetDetails()}");
        }
    }

    private static void RecordEvent()
    {
        if (Goals.Goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        for (int i = 0; i < Goals.Goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Goals.Goals[i].Name}");
        }

        int choice = ConsoleInput.ReadInt("Which goal did you accomplish? ", 1, Goals.Goals.Count) - 1;
        if (Goals.Goals[choice].IsComplete)
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        int levelBefore = Goals.Level;
        int earned = Goals.RecordEvent(choice);
        Console.WriteLine($"Congratulations! You have earned {earned} points!");
        if (Goals.Level > levelBefore)
        {
            Console.WriteLine($"Level up! You are now level {Goals.Level}.");
        }
    }

    private static void SaveGoals()
    {
        string path = ConsoleInput.ReadLine("What is the filename for the goal file? ").Trim();
        try
        {
            Files.Save(path, Goals);
            Console.WriteLine("Goals saved.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"Could not save: {ex.Message}");
        }
    }

    private static void LoadGoals()
    {
        string path = ConsoleInput.ReadLine("What is the filename for the goal file? ").Trim();
        if (!File.Exists(path))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            Goals.Replace(Files.Load(path));
            Console.WriteLine($"Loaded {Goals.Goals.Count} goals.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            string text = ConsoleInput.ReadLine(prompt).Trim();
            if (text.Length > 0)
            {
                return text;
            }

            Console.WriteLine("Please enter some text.");
        }
    }
}
