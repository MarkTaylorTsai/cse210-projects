using System.Globalization;

namespace Cse210.Final.Foundation3;

/// <summary>Shared details for every kind of event.</summary>
public abstract class Event
{
    private readonly string _title;
    private readonly string _description;
    private readonly DateTime _start;
    private readonly Address _address;

    protected Event(string title, string description, DateTime start, Address address)
    {
        _title = title;
        _description = description;
        _start = start;
        _address = address;
    }

    /// <summary>The event type shown in the short description, for example "Lecture".</summary>
    protected abstract string EventType { get; }

    public string GetStandardDetails()
    {
        return string.Join(
            "\n",
            _title,
            _description,
            $"Date: {FormatDate()}",
            $"Time: {_start.ToString("h:mm tt", CultureInfo.InvariantCulture)}",
            $"Address: {_address}");
    }

    public string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nType: {EventType}\n{GetTypeSpecificDetails()}";
    }

    public string GetShortDescription()
    {
        return $"{EventType}: {_title} on {FormatDate()}";
    }

    protected abstract string GetTypeSpecificDetails();

    private string FormatDate() => _start.ToString("dddd, MMMM d, yyyy", CultureInfo.InvariantCulture);
}
