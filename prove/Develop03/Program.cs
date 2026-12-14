using Cse210.Common;

namespace Cse210.Prove.Develop03;

internal static class Program
{
    private static void Main()
    {
        Scripture scripture = new Scripture(
            "John",
            3,
            16,
            "For God so loved the world that He gave His one and only Son, that whoever believes in Him shall not perish but have eternal life.");

        while (true)
        {
            ConsoleInput.Clear();
            scripture.Display();
            Console.WriteLine();

            if (scripture.IsFullyHidden())
            {
                Console.WriteLine("All words are hidden. Memorization complete!");
                break;
            }

            string input = ConsoleInput.ReadLine("Press Enter to hide words or type 'quit' to exit. ");
            if (input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}
