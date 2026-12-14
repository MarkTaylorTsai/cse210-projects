namespace Cse210.Prove.Develop03;

public class Reference
{
    public Reference(string book, int chapter, int startVerse)
    {
        Book = book;
        Chapter = chapter;
        StartVerse = startVerse;
        EndVerse = null;
    }

    public Reference(string book, int chapter, int startVerse, int endVerse)
        : this(book, chapter, startVerse)
    {
        if (endVerse < startVerse)
        {
            throw new ArgumentOutOfRangeException(nameof(endVerse), "The end verse cannot come before the start verse.");
        }

        EndVerse = endVerse == startVerse ? null : endVerse;
    }

    public string Book { get; }

    public int Chapter { get; }

    public int StartVerse { get; }

    public int? EndVerse { get; }

    public override string ToString()
    {
        return EndVerse.HasValue
            ? $"{Book} {Chapter}:{StartVerse}-{EndVerse}"
            : $"{Book} {Chapter}:{StartVerse}";
    }
}
