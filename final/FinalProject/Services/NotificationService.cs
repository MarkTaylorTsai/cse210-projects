using PersonalAssistance.Tasks;
using Timer = System.Timers.Timer;

namespace PersonalAssistance.Services;

/// <summary>Checks every so often for tasks that start soon and prints a reminder once per task.</summary>
public sealed class NotificationService : IDisposable
{
    public static readonly TimeSpan DefaultReminderWindow = TimeSpan.FromMinutes(15);

    private readonly TaskManager _taskManager;
    private readonly Func<DateTime> _clock;
    private readonly Action<string> _notify;
    private readonly Timer _timer;

    public NotificationService(
        TaskManager taskManager,
        TimeSpan? checkInterval = null,
        Func<DateTime>? clock = null,
        Action<string>? notify = null)
    {
        _taskManager = taskManager;
        _clock = clock ?? (() => DateTime.Now);
        _notify = notify ?? Console.WriteLine;
        ReminderWindow = DefaultReminderWindow;

        _timer = new Timer((checkInterval ?? TimeSpan.FromSeconds(30)).TotalMilliseconds)
        {
            AutoReset = true,
            Enabled = false,
        };
        _timer.Elapsed += (_, _) => CheckForUpcomingTasks();
    }

    public TimeSpan ReminderWindow { get; set; }

    /// <summary>Sends a reminder for each task that starts soon and returns how many were sent.</summary>
    public int CheckForUpcomingTasks()
    {
        DateTime now = _clock();
        IReadOnlyList<ScheduledTask> due = _taskManager.TakeDueReminders(now, ReminderWindow);
        foreach (ScheduledTask task in due)
        {
            int minutes = (int)Math.Ceiling((task.ScheduledTime - now).TotalMinutes);
            _notify($"Reminder: '{task.Title}' starts in {minutes} minute{(minutes == 1 ? "" : "s")}.");
        }

        return due.Count;
    }

    public void Start()
    {
        CheckForUpcomingTasks();
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    public void Dispose()
    {
        _timer.Dispose();
    }
}
