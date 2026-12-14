namespace PersonalAssistance.Tasks;

public class SpiritualTask : ScheduledTask
{
    public SpiritualTask(string title, string description, DateTime scheduledTime)
        : base(title, description, scheduledTime)
    {
    }

    public override string Category => "Spiritual";
}
