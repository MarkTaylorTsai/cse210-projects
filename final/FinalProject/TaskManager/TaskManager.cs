namespace PersonalAssistance.Tasks;

/// <summary>
/// Keeps the user's tasks. Safe to use from the reminder timer and the menu at the same time.
/// </summary>
public class TaskManager
{
    private readonly List<ScheduledTask> _tasks = new List<ScheduledTask>();
    private readonly object _lock = new object();

    public void AddTask(ScheduledTask task)
    {
        lock (_lock)
        {
            _tasks.Add(task);
        }
    }

    /// <summary>Removes the first task with this title (case-insensitive). Returns false when none matches.</summary>
    public bool RemoveTask(string title)
    {
        lock (_lock)
        {
            ScheduledTask? task = Find(title);
            return task is not null && _tasks.Remove(task);
        }
    }

    /// <summary>Marks the first task with this title as done. Returns false when none matches.</summary>
    public bool CompleteTask(string title)
    {
        lock (_lock)
        {
            ScheduledTask? task = Find(title);
            task?.MarkComplete();
            return task is not null;
        }
    }

    /// <summary>All tasks, soonest first.</summary>
    public IReadOnlyList<ScheduledTask> GetAllTasks()
    {
        lock (_lock)
        {
            return _tasks.OrderBy(t => t.ScheduledTime).ToList();
        }
    }

    /// <summary>
    /// Open tasks starting within <paramref name="window"/> of <paramref name="now"/> that
    /// have not been reminded yet. Each returned task is marked as reminded.
    /// </summary>
    public IReadOnlyList<ScheduledTask> TakeDueReminders(DateTime now, TimeSpan window)
    {
        lock (_lock)
        {
            var due = _tasks
                .Where(t => !t.IsCompleted && !t.ReminderSent)
                .Where(t => t.ScheduledTime > now && t.ScheduledTime - now <= window)
                .OrderBy(t => t.ScheduledTime)
                .ToList();

            foreach (ScheduledTask task in due)
            {
                task.ReminderSent = true;
            }

            return due;
        }
    }

    public void ReplaceAll(IEnumerable<ScheduledTask> tasks)
    {
        lock (_lock)
        {
            _tasks.Clear();
            _tasks.AddRange(tasks);
        }
    }

    private ScheduledTask? Find(string title) =>
        _tasks.FirstOrDefault(t => t.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase));
}
