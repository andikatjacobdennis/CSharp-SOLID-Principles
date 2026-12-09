// LiskovSubstitutionTests.cs: every shape keeps the one promise IShape makes, and a square is no longer a rectangle
namespace LiskovSubstitution.Tests;

[TestClass]
public sealed class LiskovSubstitutionTests
{
    private static readonly IShape[] Shapes = [new Rectangle(5, 4), new Square(4), new Circle(2)];

    [TestMethod]
    public void EachShape_WorksOutItsOwnArea()
    {
        Assert.AreEqual(20d, new Rectangle(5, 4).Area);
        Assert.AreEqual(16d, new Square(4).Area);
        Assert.AreEqual(Math.PI * 4, new Circle(2).Area, 1e-9);
    }

    [TestMethod]
    public void AnyShape_CanBeUsedWhereAShapeIsExpected()
    {
        // Reading the area twice gives the same answer, and changes nothing: no shape surprises the caller.
        foreach (IShape shape in Shapes)
        {
            double first = shape.Area;
            Assert.AreEqual(first, shape.Area);
            Assert.IsGreaterThan(0d, first);
        }
        Assert.AreEqual(36 + Math.PI * 4, Shapes.Sum(shape => shape.Area), 1e-9);
    }

    [TestMethod]
    public void ASquare_IsNotARectangle()
    {
        Assert.IsFalse(typeof(Rectangle).IsAssignableFrom(typeof(Square)));
        Assert.IsTrue(typeof(IShape).IsAssignableFrom(typeof(Square)));
    }

    [TestMethod]
    public void Shapes_CannotBeChangedAfterTheyAreMade()
    {
        // A different size is a new shape; the banner itself stays 5 by 4.
        var banner = new Rectangle(5, 4);
        var wider = banner with { Width = 6 };
        Assert.AreEqual(5, banner.Width);
        Assert.AreEqual(6, wider.Width);

        // Width and Height can only be set while the shape is being made (init), never afterwards.
        foreach (var property in typeof(Rectangle).GetProperties().Where(p => p.Name is "Width" or "Height"))
            CollectionAssert.Contains(property.SetMethod!.ReturnParameter.GetRequiredCustomModifiers(), typeof(System.Runtime.CompilerServices.IsExternalInit));
    }
}
