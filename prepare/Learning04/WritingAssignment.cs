namespace Cse210.Prepare.Learning04;

public class WritingAssignment : Assignment
{
    private string title;

    public WritingAssignment(string studentName, string topic, string title)
        : base(studentName, topic)
    {
        this.title = title;
    }

    public string GetWritingInformation()
    {
        return $"{title} by {GetStudentName()}";
    }
}
