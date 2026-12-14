namespace Cse210.Prepare.Learning05;

internal static class Program
{
    private static void Main()
    {
        List<Shape> shapes = new List<Shape>
        {
            new Square("Red", 2.5),
            new Rectangle("Blue", 4.0, 3.0),
            new Circle("Green", 1.5)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Shape color: {shape.GetColor()}, Area: {shape.GetArea():0.##}");
        }
    }
}
