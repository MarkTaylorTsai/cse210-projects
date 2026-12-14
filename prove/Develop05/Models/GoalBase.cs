using System.Text.Json.Serialization;

namespace Cse210.Prove.Develop05.Models;

/// <summary>A goal the user earns points for.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(SimpleGoal), "simple")]
[JsonDerivedType(typeof(EternalGoal), "eternal")]
[JsonDerivedType(typeof(ChecklistGoal), "checklist")]
public abstract class GoalBase
{
    protected GoalBase(string name, string description, int points)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A goal needs a name.", nameof(name));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(points);

        Name = name.Trim();
        Description = description.Trim();
        Points = points;
    }

    public string Name { get; }

    public string Description { get; }

    /// <summary>Points earned each time the goal is recorded.</summary>
    public int Points { get; }

    [JsonIgnore]
    public abstract bool IsComplete { get; }

    /// <summary>Records one accomplishment and returns the points earned (0 when already complete).</summary>
    public abstract int RecordEvent();

    public virtual string GetDetails()
    {
        string checkbox = IsComplete ? "[X]" : "[ ]";
        return $"{checkbox} {Name} ({Description})";
    }
}
