// Program.cs: the banner is a rectangle; code for any shape uses IShape
Rectangle banner = new(Width: 5, Height: 4);
Console.WriteLine($"Banner: {banner.Width} x {banner.Height}");

IShape[] shapes = [banner, new Square(Side: 4), new Circle(Radius: 2)];
foreach (IShape shape in shapes)
    PrintArea(shape);

Console.WriteLine($"Total area: {shapes.Sum(shape => shape.Area):0.##}");

// Works for any shape: it only uses what IShape promises
static void PrintArea(IShape shape) =>
    Console.WriteLine($"{shape.GetType().Name,-10} area {shape.Area:0.##}");

