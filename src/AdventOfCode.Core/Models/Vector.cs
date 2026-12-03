namespace AdventOfCode.Core.Models;

public readonly record struct Vector(int Dx, int Dy)
{
    public static Vector From(Point start, Point end)
    {
        return new Vector(end.X - start.X, end.Y - start.Y);
    }
    
    public Point ApplyTo(Point p)
    {
        return new Point(p.X + Dx, p.Y + Dy);
    }

    public Vector Rotate90Degrees(bool clockwise)
    {
        return clockwise
            ? new Vector(-Dy, Dx)
            : new Vector(Dy, -Dx);
    }
}