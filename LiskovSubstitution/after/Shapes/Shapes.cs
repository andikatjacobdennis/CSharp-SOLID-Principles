// Shapes.cs: two separate shapes; neither can be changed after it's made
record Rectangle(int Width, int Height) : IShape
{
    public double Area => (double)Width * Height;
}

record Square(int Side) : IShape
{
    public double Area => (double)Side * Side;
}

