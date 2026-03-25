public class Circle
{
    private readonly double _pi = 3.14159265359;
    public double Radius;
    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea()
    {
        return Math.Round(_pi * Radius * Radius, 3);
    }
    public double GetPerimeter()
    {
        return Math.Round(2 * _pi * Radius, 3);
    }
}