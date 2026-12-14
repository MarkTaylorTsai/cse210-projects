using Cse210.Common;
using PersonalAssistance.Services;
using PersonalAssistance.Tasks;

namespace PersonalAssistance;

internal static class Program
{
    private const string DefaultFile = "tasks.json";

    private static void Main()
    {
        var taskManager = new TaskManager();
        using var notificationService = new NotificationService(taskManager);
        notificationService.Start();

        Console.WriteLine("Personal Assistant - plan your study and spiritual tasks and get reminders.");
        Console.WriteLine($"You get a reminder {NotificationService.DefaultReminderWindow.TotalMinutes} minutes before a task starts.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Add academic task");
            Console.WriteLine("2. Add spiritual task");
            Console.WriteLine("3. List tasks");
            Console.WriteLine("4. Mark task complete");
            Console.WriteLine("5. Remove task");
            Console.WriteLine("6. Save tasks");
            Console.WriteLine("7. Load tasks");
            Console.WriteLine("8. Quit");

            switch (ConsoleInput.ReadLine("Choose an option: ").Trim())
            {
                case "1":
                    taskManager.AddTask(new AcademicTask(
                        ReadRequired("Title: "),
                        ConsoleInput.ReadLine("Description: "),
                        ReadTime(),
                        ReadRequired("Course name: ")));
                    Console.WriteLine("Task added.");
                    notificationService.CheckForUpcomingTasks();
                    break;
                case "2":
                    taskManager.AddTask(new SpiritualTask(
                        ReadRequired("Title: "),
                        ConsoleInput.ReadLine("Description: "),
                        ReadTime()));
                    Console.WriteLine("Task added.");
                    notificationService.CheckForUpcomingTasks();
                    break;
                case "3":
                    ListTasks(taskManager);
                    break;
                case "4":
                    Console.WriteLine(taskManager.CompleteTask(ReadRequired("Title of the task to complete: "))
                        ? "Marked complete."
                        : "No task with that title.");
                    break;
                case "5":
                    Console.WriteLine(taskManager.RemoveTask(ReadRequired("Title of the task to remove: "))
                        ? "Task removed."
                        : "No task with that title.");
                    break;
                case "6":
                    Save(taskManager);
                    break;
                case "7":
                    Load(taskManager);
                    break;
                case "8":
                    notificationService.Stop();
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Please choose a number from 1 to 8.");
                    break;
            }
        }
    }

    private static void ListTasks(TaskManager taskManager)
    {
        IReadOnlyList<ScheduledTask> tasks = taskManager.GetAllTasks();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        foreach (ScheduledTask task in tasks)
        {
            task.DisplayTaskDetails();
        }
    }

    private static void Save(TaskManager taskManager)
    {
        string path = ReadPath();
        try
        {
            TaskStore.Save(path, taskManager.GetAllTasks());
            Console.WriteLine($"Saved to {path}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Console.WriteLine($"Could not save: {ex.Message}");
        }
    }

    private static void Load(TaskManager taskManager)
    {
        string path = ReadPath();
        if (!File.Exists(path))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            taskManager.ReplaceAll(TaskStore.Load(path));
            Console.WriteLine($"Loaded {taskManager.GetAllTasks().Count} tasks.");
        }
        catch (FormatException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static string ReadPath()
    {
        string path = ConsoleInput.ReadLine($"File name (Enter for {DefaultFile}): ").Trim();
        return path.Length == 0 ? DefaultFile : path;
    }

    private static DateTime ReadTime()
    {
        while (true)
        {
            string text = ConsoleInput.ReadLine("When? (minutes from now, HH:mm today, or yyyy-MM-dd HH:mm): ");
            if (TimeParser.TryParse(text, DateTime.Now, out DateTime time))
            {
                return time;
            }

            Console.WriteLine("Please enter a number of minutes or a time like 18:30 or 2026-12-20 18:30.");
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

            Console.WriteLine("This cannot be empty.");
        }
    }
}
