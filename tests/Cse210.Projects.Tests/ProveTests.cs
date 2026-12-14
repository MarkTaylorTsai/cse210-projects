using Cse210.Prove.Develop02;
using Cse210.Prove.Develop03;
using Cse210.Prove.Develop04;
using Cse210.Prove.Develop05.Models;
using Cse210.Prove.Develop05.Services;
using Cse210.Prove.Develop05.Utilities;

namespace Cse210.Projects.Tests;

public class ProveTests
{
    [Fact]
    public void Develop02_FileManager_RoundTripsWithoutSwappingFields()
    {
        string path = Path.GetTempFileName();
        try
        {
            var manager = new FileManager();
            manager.SaveJournal(path, new[] { new JournalEntry("Best part of my day?", "12/14/2026", "Lunch | with friends") });

            JournalEntry loaded = Assert.Single(manager.LoadJournal(path));
            Assert.Equal("Best part of my day?", loaded.Prompt);
            Assert.Equal("12/14/2026", loaded.Date);
            Assert.Equal("Lunch | with friends", loaded.Response);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Develop02_PromptManager_ReturnsKnownPrompt()
    {
        var prompts = new PromptManager(new Random(3));
        Assert.Contains(prompts.GetRandomPrompt(), prompts.Prompts);
    }

    [Fact]
    public void Develop03_HidesAllWordsWithoutRepeats()
    {
        var scripture = new Scripture("John", 3, 16, "For God so loved the world", new Random(7));

        scripture.HideRandomWords(4);
        Assert.False(scripture.IsFullyHidden());
        scripture.HideRandomWords(4);
        Assert.True(scripture.IsFullyHidden());
        Assert.Equal("John 3:16 ___ ___ __ _____ ___ _____", scripture.GetDisplayText());
    }

    [Theory]
    [InlineData(16, 16, "Proverbs 3:16")]
    [InlineData(5, 6, "Proverbs 3:5-6")]
    public void Develop03_ReferenceFormatting(int start, int end, string expected)
    {
        Assert.Equal(expected, new Reference("Proverbs", 3, start, end).ToString());
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(33)]
    public void Develop04_BreathingPlanFillsTheWholeSession(int duration)
    {
        var plan = BreathingActivity.PlanBreaths(duration);

        Assert.Equal(duration, plan.Sum(step => step.Seconds));
        Assert.StartsWith("Breathe in", plan[0].Text);
    }

    [Fact]
    public void Develop04_ReflectionQuestionsDoNotRepeat()
    {
        var activity = new ReflectionActivity(new Random(1));
        var questions = activity.GetQuestionsForSession(600);

        Assert.Equal(9, questions.Count);
        Assert.Equal(questions.Count, questions.Distinct().Count());
        Assert.Single(activity.GetQuestionsForSession(5));
    }

    [Fact]
    public void Develop04_DurationMustBeInRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ListingActivity().SetDuration(0));
    }

    [Fact]
    public void Develop05_ScoresSimpleEternalAndChecklistGoals()
    {
        var service = new GoalService();
        service.AddGoal(new SimpleGoal("Marathon", "Run one", 1000));
        service.AddGoal(new EternalGoal("Scriptures", "Read daily", 100));
        service.AddGoal(new ChecklistGoal("Temple", "Attend", 50, targetCount: 2, bonusPoints: 500));

        Assert.Equal(1000, service.RecordEvent(0));
        Assert.Equal(0, service.RecordEvent(0));
        Assert.Equal(100, service.RecordEvent(1));
        Assert.Equal(50, service.RecordEvent(2));
        Assert.Equal(550, service.RecordEvent(2));
        Assert.Equal(0, service.RecordEvent(2));
        Assert.Equal(1700, service.Score);
        Assert.Equal(2, service.Level);
    }

    [Fact]
    public void Develop05_SerializerRoundTripsAllGoalTypes()
    {
        var service = new GoalService();
        service.AddGoal(new SimpleGoal("Marathon", "Run | one", 1000));
        service.AddGoal(new EternalGoal("Scriptures", "Read daily", 100));
        service.AddGoal(new ChecklistGoal("Temple", "Attend", 50, 3, 500));
        service.RecordEvent(0);
        service.RecordEvent(2);

        GoalService loaded = Serializer.FromJson(Serializer.ToJson(service));

        Assert.Equal(1050, loaded.Score);
        var simple = Assert.IsType<SimpleGoal>(loaded.Goals[0]);
        Assert.True(simple.IsComplete);
        Assert.Equal("Run | one", simple.Description);
        Assert.IsType<EternalGoal>(loaded.Goals[1]);
        var checklist = Assert.IsType<ChecklistGoal>(loaded.Goals[2]);
        Assert.Equal(1, checklist.CurrentCount);
        Assert.Equal(3, checklist.TargetCount);
        Assert.Equal(500, checklist.BonusPoints);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"score\": 5, \"goals\": [{\"type\": \"unknown\"}]}")]
    [InlineData("{\"score\": -1, \"goals\": []}")]
    public void Develop05_SerializerRejectsBadFiles(string json)
    {
        Assert.Throws<FormatException>(() => Serializer.FromJson(json));
    }
}
