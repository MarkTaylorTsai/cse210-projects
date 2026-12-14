namespace Cse210.Final.Foundation3;

internal static class Program
{
    private static void Main()
    {
        var events = new List<Event>
        {
            new Lecture(
                "Intro to Machine Learning",
                "A beginner-friendly talk on how computers learn from data.",
                new DateTime(2026, 3, 12, 19, 0, 0),
                new Address("525 S Center St", "Rexburg", "ID", "USA"),
                "Dr. Sarah Kim",
                120),
            new Reception(
                "Graduation Reception",
                "Celebrate the class of 2026 with light refreshments.",
                new DateTime(2026, 4, 10, 18, 30, 0),
                new Address("1 Grand Hotel Rd", "Taipei", "Taipei City", "Taiwan"),
                "rsvp@example.com"),
            new OutdoorGathering(
                "Spring Picnic in the Park",
                "Bring a blanket; games and food provided.",
                new DateTime(2026, 5, 2, 11, 0, 0),
                new Address("200 Park Ave", "Provo", "UT", "USA"),
                "Sunny, high of 72°F"),
        };

        foreach (Event item in events)
        {
            Console.WriteLine("--- Standard details ---");
            Console.WriteLine(item.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("--- Full details ---");
            Console.WriteLine(item.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("--- Short description ---");
            Console.WriteLine(item.GetShortDescription());
            Console.WriteLine();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine();
        }
    }
}
