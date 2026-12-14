namespace Cse210.Prep.Prep1;

public static class NameFormatter
{
    /// <summary>Formats the name James Bond style: "Your name is Bond, James Bond."</summary>
    public static string Format(string firstName, string lastName) =>
        $"Your name is {lastName}, {firstName} {lastName}.";
}
