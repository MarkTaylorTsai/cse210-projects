namespace Cse210.Final.Foundation1;

/// <summary>A comment someone left on a video.</summary>
public class Comment
{
    public Comment(string commenterName, string text)
    {
        CommenterName = commenterName;
        Text = text;
    }

    public string CommenterName { get; }

    public string Text { get; }

    public override string ToString() => $"{CommenterName}: {Text}";
}
