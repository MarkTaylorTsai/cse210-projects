using System.Text.Json.Serialization;

namespace Cse210.Prove.Develop05.Models;

/// <summary>A goal done a set number of times, with a bonus on the last one.</summary>
public class ChecklistGoal : GoalBase
{
    [JsonConstructor]
    public ChecklistGoal(string name, string description, int points, int targetCount, int bonusPoints, int currentCount = 0)
        : base(name, description, points)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(targetCount, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(bonusPoints);
        ArgumentOutOfRangeException.ThrowIfNegative(currentCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(currentCount, targetCount);

        TargetCount = targetCount;
        BonusPoints = bonusPoints;
        CurrentCount = currentCount;
    }

    public int TargetCount { get; }

    public int BonusPoints { get; }

    public int CurrentCount { get; private set; }

    [JsonIgnore]
    public override bool IsComplete => CurrentCount >= TargetCount;

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        CurrentCount++;
        return IsComplete ? Points + BonusPoints : Points;
    }

    public override string GetDetails() => $"{base.GetDetails()} -- Currently completed: {CurrentCount}/{TargetCount}";
}
