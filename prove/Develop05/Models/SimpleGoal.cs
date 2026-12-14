using System.Text.Json.Serialization;

namespace Cse210.Prove.Develop05.Models;

/// <summary>A one-time goal, for example "Run a marathon".</summary>
public class SimpleGoal : GoalBase
{
    [JsonConstructor]
    public SimpleGoal(string name, string description, int points, bool completed = false)
        : base(name, description, points)
    {
        Completed = completed;
    }

    public bool Completed { get; private set; }

    [JsonIgnore]
    public override bool IsComplete => Completed;

    public override int RecordEvent()
    {
        if (Completed)
        {
            return 0;
        }

        Completed = true;
        return Points;
    }
}
