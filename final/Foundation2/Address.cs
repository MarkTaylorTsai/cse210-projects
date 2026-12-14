namespace Cse210.Final.Foundation2;

public class Address
{
    private readonly string _street;
    private readonly string _city;
    private readonly string _stateOrProvince;
    private readonly string _country;

    public Address(string street, string city, string stateOrProvince, string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = country;
    }

    public bool IsInUsa()
    {
        string country = _country.Trim();
        return country.Equals("USA", StringComparison.OrdinalIgnoreCase)
            || country.Equals("United States", StringComparison.OrdinalIgnoreCase);
    }

    public string GetFullAddress() => $"{_street}\n{_city}, {_stateOrProvince}\n{_country}";
}
