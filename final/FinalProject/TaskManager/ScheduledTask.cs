using System.Globalization;
using System.Text.Json.Serialization;

namespace PersonalAssistance.Tasks;

/// <summary>Something the user plans to do at a set time.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(AcademicTask), "academic")]
[JsonDerivedType(typeof(SpiritualTask), "spiritual")]
public abstract class ScheduledTask
{
    protected ScheduledTask(string title, string description, DateTime scheduledTime)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A task needs a title.", nameof(title));
        }

        Title = title.Trim();
        Description = description.Trim();
        ScheduledTime = scheduledTime;
    }

    public string Title { get; }

    public string Description { get; }

    public DateTime ScheduledTime { get; }

    public bool IsCompleted { get; set; }

    /// <summary>True once a reminder has been shown, so it is only shown once.</summary>
    [JsonIgnore]
    public bool ReminderSent { get; set; }

    [JsonIgnore]
    public abstract string Category { get; }

    public void MarkComplete()
    {
        IsCompleted = true;
    }

    public virtual string GetDetails()
    {
        string status = IsCompleted ? "[X]" : "[ ]";
        string when = ScheduledTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        string description = Description.Length > 0 ? $" - {Description}" : "";
        return $"{status} {Category}: {Title} at {when}{description}";
    }

    public void DisplayTaskDetails()
    {
        Console.WriteLine(GetDetails());
    }
}
