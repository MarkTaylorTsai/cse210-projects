namespace Cse210.Prove.Develop03;

public class Scripture
{
    private readonly List<Word> _words;
    private readonly Random _random;

    public Scripture(string book, int chapter, int startVerse, string text, Random? random = null)
        : this(new Reference(book, chapter, startVerse), text, random)
    {
    }

    public Scripture(string book, int chapter, int startVerse, int endVerse, string text, Random? random = null)
        : this(new Reference(book, chapter, startVerse, endVerse), text, random)
    {
    }

    public Scripture(Reference reference, string text, Random? random = null)
    {
        Reference = reference;
        _random = random ?? Random.Shared;
        _words = text
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(w => new Word(w))
            .ToList();
    }

    public Reference Reference { get; }

    public string GetDisplayText()
    {
        return $"{Reference} {string.Join(" ", _words.Select(w => w.ToString()))}";
    }

    public void Display()
    {
        Console.WriteLine(GetDisplayText());
    }

    public bool IsFullyHidden()
    {
        return _words.All(word => word.IsHidden);
    }

    /// <summary>Hides up to <paramref name="numberOfWordsToHide"/> words that are still visible.</summary>
    public void HideRandomWords(int numberOfWordsToHide)
    {
        var visibleWords = _words.Where(w => !w.IsHidden).ToList();
        int count = Math.Min(numberOfWordsToHide, visibleWords.Count);

        for (int i = 0; i < count; i++)
        {
            int indexToHide = _random.Next(visibleWords.Count);
            visibleWords[indexToHide].Hide();
            visibleWords.RemoveAt(indexToHide);
        }
    }
}
