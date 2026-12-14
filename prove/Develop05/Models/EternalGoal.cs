using System.Text.Json.Serialization;

namespace Cse210.Prove.Develop05.Models;

/// <summary>A goal that is never finished, for example "Read scriptures".</summary>
public class EternalGoal : GoalBase
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    [JsonIgnore]
    public override bool IsComplete => false;

    public override int RecordEvent() => Points;
}
