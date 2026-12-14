namespace Cse210.Prove.Develop03;

public class Word
{
    public Word(string text)
    {
        Text = text;
        IsHidden = false;
    }

    public string Text { get; }

    public bool IsHidden { get; private set; }

    public void Hide()
    {
        IsHidden = true;
    }

    public void Show()
    {
        IsHidden = false;
    }

    /// <summary>Hidden words show one underscore per letter; punctuation stays.</summary>
    public override string ToString()
    {
        return IsHidden
            ? new string(Text.Select(c => char.IsLetterOrDigit(c) ? '_' : c).ToArray())
            : Text;
    }
}
