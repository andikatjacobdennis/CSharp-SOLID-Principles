// Circle.cs: a new shape that keeps the same promise
record Circle(int Radius) : IShape
{
    public double Area => Math.PI * Radius * Radius;
}

