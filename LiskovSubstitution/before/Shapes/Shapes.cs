// Shapes.cs: a square is a kind of rectangle... isn't it?
class Rectangle
{
    // Width and Height can be changed independently.
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area => Width * Height;
}

class Square : Rectangle
{
    // A square keeps its sides equal, so setting one side sets both.
    public override int Width { set { base.Width = value; base.Height = value; } }
    public override int Height { set { base.Width = value; base.Height = value; } }
}

