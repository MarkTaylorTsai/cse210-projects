namespace Cse210.Prepare.Learning02;

internal static class Program
{
    private static void Main()
    {
        Job teacher = new Job();

        teacher._company = "Apple";
        teacher._jobTitle = "Teacher";
        teacher._startYear = 2025;
        teacher._endYear = 2099;

        teacher.Display();
        Console.WriteLine();

        Resume person1 = new Resume("Mark Tsai");
        person1.AddJob(teacher);

        person1.Display();
    }
}
