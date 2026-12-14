namespace Cse210.Prove.Develop02;

public class JournalEntry
{
    public JournalEntry(string prompt, string date, string response)
    {
        Prompt = prompt;
        Date = date;
        Response = response;
    }

    public string Prompt { get; }

    public string Date { get; }

    public string Response { get; }

    public override string ToString()
    {
        return $"{Date} - {Prompt}: {Response}";
    }
}
