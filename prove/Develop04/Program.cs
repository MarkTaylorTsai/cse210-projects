using Cse210.Common;

namespace Cse210.Prove.Develop04;

internal static class Program
{
    private static void Main()
    {
        while (true)
        {
            ConsoleInput.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine("Choose an activity to perform:");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Exit");

            string choice = ConsoleInput.ReadLine("Enter your choice: ").Trim();
            if (choice == "4")
            {
                Console.WriteLine("Exiting program. Thank you for participating in the mindfulness exercises!");
                return;
            }

            Activity? selectedActivity = choice switch
            {
                "1" => new BreathingActivity(),
                "2" => new ReflectionActivity(),
                "3" => new ListingActivity(),
                _ => null,
            };

            if (selectedActivity is null)
            {
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
                Thread.Sleep(1500);
                continue;
            }

            selectedActivity.ExecuteActivity();
        }
    }
}
