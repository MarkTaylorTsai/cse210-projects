using Cse210.Prove.Develop05.Models;

namespace Cse210.Prove.Develop05.Services;

/// <summary>Keeps the goals and the player's score.</summary>
public class GoalService
{
    public const int PointsPerLevel = 1000;

    private readonly List<GoalBase> _goals = new List<GoalBase>();

    public GoalService()
    {
    }

    public GoalService(int score, IEnumerable<GoalBase> goals)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(score);
        Score = score;
        _goals.AddRange(goals);
    }

    public int Score { get; private set; }

    /// <summary>Level 1 starts at 0 points; every 1000 points is a new level.</summary>
    public int Level => (Score / PointsPerLevel) + 1;

    public IReadOnlyList<GoalBase> Goals => _goals;

    public void AddGoal(GoalBase goal)
    {
        _goals.Add(goal);
    }

    /// <summary>Records the goal at <paramref name="index"/> and returns the points earned.</summary>
    public int RecordEvent(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _goals.Count);

        int earned = _goals[index].RecordEvent();
        Score += earned;
        return earned;
    }

    public void Replace(GoalService other)
    {
        Score = other.Score;
        _goals.Clear();
        _goals.AddRange(other.Goals);
    }
}
