using System.Drawing;

namespace GeometryExam;

public class Vector : IReflectable
{
    public double X { get; private set; }
    public double Y { get; private set; }

    public Vector() => X = 1;

    public Vector(double x, double y) => (X, Y) = (x, y);

    public void Reflect() => (X, Y) = (-X, -Y);

    public virtual double Length => Math.Sqrt(X * X + Y * Y);

    public void Scale(int factor) => (X, Y) = (X * factor, Y * factor);

    public bool IsPerpendicular(Vector vector) =>
        (X * vector.X + Y * vector.Y) == 0;
}

public class ColorfulVector : Vector
{
    private Color _color;
    public Color Color => _color;

    public ColorfulVector(Color color) => _color = color;

    public ColorfulVector(double x, double y, Color color) : base(x, y) => 
        _color = color;

    public override double Length => 
        _color == Color.White ? 0 : base.Length;
}

public interface IReflectable
{
    void Reflect();
}
