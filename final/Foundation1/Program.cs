namespace Cse210.Final.Foundation1;

internal static class Program
{
    private static void Main()
    {
        var videos = new List<Video>();

        var csharp = new Video("C# Classes in 10 Minutes", "Code With Mark", 605);
        csharp.AddComment(new Comment("Amy", "Finally understood constructors!"));
        csharp.AddComment(new Comment("Ben", "Could you cover interfaces next?"));
        csharp.AddComment(new Comment("Chloe", "Clear and to the point."));
        videos.Add(csharp);

        var cooking = new Video("Beef Noodle Soup at Home", "Taipei Kitchen", 842);
        cooking.AddComment(new Comment("David", "Tastes just like the night market."));
        cooking.AddComment(new Comment("Erin", "How long should it simmer?"));
        cooking.AddComment(new Comment("Frank", "Made it tonight, family loved it."));
        cooking.AddComment(new Comment("Grace", "Great tip about the star anise."));
        videos.Add(cooking);

        var hiking = new Video("Hiking Elephant Mountain", "Trail Days", 371);
        hiking.AddComment(new Comment("Hank", "That view at sunset!"));
        hiking.AddComment(new Comment("Ivy", "How busy is it on weekends?"));
        hiking.AddComment(new Comment("Jay", "Adding this to my list."));
        videos.Add(hiking);

        foreach (Video video in videos)
        {
            Console.WriteLine(video.GetDisplayText());
            Console.WriteLine();
        }
    }
}
