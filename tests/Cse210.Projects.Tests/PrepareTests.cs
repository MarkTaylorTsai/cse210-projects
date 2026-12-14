using Cse210.Prepare.Learning02;
using Cse210.Prepare.Learning03;
using Cse210.Prepare.Learning04;
using Cse210.Prepare.Learning05;

namespace Cse210.Projects.Tests;

public class PrepareTests
{
    [Fact]
    public void Learning02_JobDisplayText()
    {
        var job = new Job { _jobTitle = "Teacher", _company = "Apple", _startYear = 2025, _endYear = 2030 };
        var resume = new Resume("Mark Tsai");
        resume.AddJob(job);

        Assert.Equal("Teacher (Apple) 2025-2030", job.GetDisplayText());
        Assert.Single(resume._jobs);
    }

    [Fact]
    public void Learning03_FractionStringAndDecimal()
    {
        Assert.Equal("3/4", new Fraction(3, 4).GetFractionString());
        Assert.Equal(0.75, new Fraction(3, 4).GetDecimalValue());
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fraction(1, 0));
    }

    [Fact]
    public void Learning04_WritingInformationUsesStudentNameOnly()
    {
        var writing = new WritingAssignment("Mary Waters", "European History", "The Causes of World War II");

        Assert.Equal("Mary Waters - European History", writing.GetSummary());
        Assert.Equal("The Causes of World War II by Mary Waters", writing.GetWritingInformation());
    }

    [Fact]
    public void Learning04_MathHomeworkList()
    {
        Assert.Equal("Section 7.3 Problems 8-19", new MathAssignment("Roberto Rodriguez", "Fractions", "7.3", "8-19").GetHomeworkList());
    }

    [Fact]
    public void Learning05_ShapeAreas()
    {
        var shapes = new List<Shape> { new Square("Red", 2.5), new Rectangle("Blue", 4, 3), new Circle("Green", 1) };

        Assert.Equal(new[] { 6.25, 12, Math.PI }, shapes.Select(s => s.GetArea()));
    }
}
