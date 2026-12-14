namespace Cse210.Final.Foundation3;

public class Reception : Event
{
    private readonly string _rsvpEmail;

    public Reception(string title, string description, DateTime start, Address address, string rsvpEmail)
        : base(title, description, start, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    protected override string EventType => "Reception";

    protected override string GetTypeSpecificDetails() => $"RSVP to: {_rsvpEmail}";
}
