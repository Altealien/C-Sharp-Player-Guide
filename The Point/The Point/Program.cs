class Program
{
    static void Main(string[] args)
    {
        Point pointA = new(2,3);
        Point pointB = new(-4,0);
        Point pointC = new();
        Console.WriteLine($"({pointA.PositionX},{pointA.PositionY})");
        Console.WriteLine($"({pointB.PositionX},{pointB.PositionY})");
        Console.WriteLine($"({pointC.PositionX},{pointC.PositionY})");
        Console.ReadKey();
    }
}

class Point
{
    public float PositionX { get; }
    public float PositionY { get; }

    public Point(float x, float y)
    {
        PositionX = x;
        PositionY = y;
    }

    public Point(){PositionX =0; PositionY = 0;}
}