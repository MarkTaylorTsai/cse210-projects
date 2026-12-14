namespace Cse210.Final.Foundation3;

public class OutdoorGathering : Event
{
    private readonly string _weatherForecast;

    public OutdoorGathering(string title, string description, DateTime start, Address address, string weatherForecast)
        : base(title, description, start, address)
    {
        _weatherForecast = weatherForecast;
    }

    protected override string EventType => "Outdoor Gathering";

    protected override string GetTypeSpecificDetails() => $"Weather forecast: {_weatherForecast}";
}
