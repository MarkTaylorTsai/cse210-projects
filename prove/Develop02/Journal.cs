namespace Cse210.Prove.Develop02;

public class Journal
{
    private List<JournalEntry> _entries = new List<JournalEntry>();

    public IReadOnlyList<JournalEntry> GetEntries()
    {
        return _entries;
    }

    public void SetEntries(IEnumerable<JournalEntry> loadedEntries)
    {
        _entries = loadedEntries.ToList();
    }

    public void AddEntry(JournalEntry entry)
    {
        _entries.Add(entry);
    }

    public void DisplayAllEntries()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("The journal is empty.");
            return;
        }

        foreach (JournalEntry entry in _entries)
        {
            Console.WriteLine(entry);
        }
    }
}
