namespace Cse210.Prep.Prep2;

public static class Grades
{
    public const int PassingGrade = 70;

    public static string GetLetter(int percentage) => percentage switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F",
    };

    /// <summary>"+" for a last digit of 7 or more, "-" below 3; no A+ and no F+/F-.</summary>
    public static string GetSign(int percentage)
    {
        string letter = GetLetter(percentage);
        if (letter == "F" || percentage >= 100)
        {
            return "";
        }

        int lastDigit = percentage % 10;
        if (lastDigit >= 7)
        {
            return letter == "A" ? "" : "+";
        }

        return lastDigit < 3 ? "-" : "";
    }

    public static string GetLetterGrade(int percentage) => GetLetter(percentage) + GetSign(percentage);

    public static bool HasPassed(int percentage) => percentage >= PassingGrade;
}
