namespace Cse210.Final.Foundation3;

public class Lecture : Event
{
    private readonly string _speaker;
    private readonly int _capacity;

    public Lecture(string title, string description, DateTime start, Address address, string speaker, int capacity)
        : base(title, description, start, address)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _speaker = speaker;
        _capacity = capacity;
    }

    protected override string EventType => "Lecture";

    protected override string GetTypeSpecificDetails() => $"Speaker: {_speaker}\nCapacity: {_capacity}";
}
