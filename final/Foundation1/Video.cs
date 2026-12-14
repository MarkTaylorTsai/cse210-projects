namespace Cse210.Final.Foundation1;

/// <summary>A YouTube video and the comments on it.</summary>
public class Video
{
    private readonly List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int lengthSeconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(lengthSeconds);
        Title = title;
        Author = author;
        LengthSeconds = lengthSeconds;
    }

    public string Title { get; }

    public string Author { get; }

    public int LengthSeconds { get; }

    public IReadOnlyList<Comment> Comments => _comments;

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetNumberOfComments() => _comments.Count;

    /// <summary>Length as m:ss, for example 7:05.</summary>
    public string GetFormattedLength() => $"{LengthSeconds / 60}:{LengthSeconds % 60:00}";

    public string GetDisplayText()
    {
        var lines = new List<string>
        {
            $"Title: {Title}",
            $"Author: {Author}",
            $"Length: {GetFormattedLength()} ({LengthSeconds} seconds)",
            $"Comments ({GetNumberOfComments()}):",
        };
        lines.AddRange(_comments.Select(comment => $"  - {comment}"));
        return string.Join(Environment.NewLine, lines);
    }
}
