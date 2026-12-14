using System.Text.Json.Serialization;

namespace PersonalAssistance.Tasks;

public class AcademicTask : ScheduledTask
{
    [JsonConstructor]
    public AcademicTask(string title, string description, DateTime scheduledTime, string courseName)
        : base(title, description, scheduledTime)
    {
        CourseName = courseName.Trim();
    }

    public string CourseName { get; }

    public override string Category => "Academic";

    public override string GetDetails() => $"{base.GetDetails()} (Course: {CourseName})";
}
