// Program.cs: the banner tool makes every shape 5 by 4
Rectangle[] shapes = [new Rectangle(), new Square()];

foreach (Rectangle shape in shapes)
{
    shape.Width = 5;
    shape.Height = 4;
    string size = $"{shape.Width} x {shape.Height}";
    Console.WriteLine($"{shape.GetType().Name,-10} {size}, area {shape.Area}");
}

