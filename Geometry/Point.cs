namespace Geometry;

using static Math;

public interface IMoveable
{
    void Move(double x, double y);
}

public class Point : IMoveable
{
    private double _x;
    private double _y;

    public double X => _x;
    public double Y => _y;

    public Point() { }

    public Point(double a) : this(a, a) { }
    
    public Point(double x, double y) => (_x, _y) = (x, y);

    public void Move(double x, double y)
    {
        _x += x;
        _y += y;
    }

    public virtual double Distance() => Sqrt(_x * _x + _y * _y);

    public override string ToString() => $"({_x},{_y})";
}

public class Segment
{
    protected Point _start;
    protected Point _end;

    public Segment(Point start, Point end) => (_start, _end) = (start, end);

    public virtual double Length => 
        Sqrt(Pow(_start.X - _end.X, 2) + Pow(_start.Y - _end.Y, 2));
}

public class PolygonalChain : Segment, IMoveable
{
    private List<Point> _midpoints = [];

    public PolygonalChain(Point start, Point end) : base(start, end) { }

    public void AddMidpoint(Point midpoint) => _midpoints.Add(midpoint);

    public override double Length
    {
        get 
        {
            List<Point> allPoints = [_start, .._midpoints, _end];

            var totalLength = 0.0;

            for (int i = 0; i < allPoints.Count - 1; i++)
                totalLength += new Segment(allPoints[i], allPoints[i + 1]).Length;

            return totalLength;
        }
    }

    public void Move(double x, double y)
    {
        _start.Move(x, y);
        _end.Move(x, y);
        foreach (var midpoint in _midpoints)
            midpoint.Move(x, y);
    }

    public override string ToString()
    {
        List<Point> allPoints = [_start, .. _midpoints, _end];

        return string.Join(",", allPoints);
    }
}