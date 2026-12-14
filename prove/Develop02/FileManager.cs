namespace Cse210.Prove.Develop02;

public class FileManager
{
    private const char Separator = '|';

    public void SaveJournal(string filename, IEnumerable<JournalEntry> entries)
    {
        File.WriteAllLines(filename, entries.Select(ToLine));
    }

    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    public List<JournalEntry> LoadJournal(string filename)
    {
        return File.ReadLines(filename)
            .Select(FromLine)
            .OfType<JournalEntry>()
            .ToList();
    }

    public static string ToLine(JournalEntry entry)
    {
        // Date and prompt never contain the separator; the response may, so it goes last.
        string response = entry.Response.ReplaceLineEndings(" ");
        return $"{entry.Date}{Separator}{entry.Prompt}{Separator}{response}";
    }

    public static JournalEntry? FromLine(string line)
    {
        string[] parts = line.Split(Separator, 3);
        return parts.Length == 3
            ? new JournalEntry(prompt: parts[1], date: parts[0], response: parts[2])
            : null;
    }
}
