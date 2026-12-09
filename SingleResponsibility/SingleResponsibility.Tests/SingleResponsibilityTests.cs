// SingleResponsibilityTests.cs: each team's rule lives in its own class, so a change to one can't change the other
namespace SingleResponsibility.Tests;

[TestClass]
public sealed class SingleResponsibilityTests
{
    private static readonly Invoice Order = new("Ana", [9.99m, 14.61m]);

    [TestMethod]
    public void Invoice_KeepsTheExactSubtotal() =>
        Assert.AreEqual(24.60m, Order.Subtotal);

    [TestMethod]
    public void Billing_ChargesTheExactSubtotalPlusTwentyPercent() =>
        Assert.AreEqual(29.52m, new Billing().AmountToCharge(Order));

    [TestMethod]
    public void Billing_RoundsToThePenny() =>
        Assert.AreEqual(12.01m, new Billing().AmountToCharge(new Invoice("Ben", [10.005m])));

    [TestMethod]
    public void Receipt_ShowsWholePoundsAndTheNumberOfItems() =>
        Assert.AreEqual("Ana, 2 items: 25 + tax", new Receipt().Line(Order));

    [TestMethod]
    public void Receipt_RoundingDoesNotReachTheCharge()
    {
        // The receipt rounds 24.60 up to 25; the charge still uses 24.60, not 25 (which would be 30.00).
        Assert.EndsWith(": 25 + tax", new Receipt().Line(Order));
        Assert.AreNotEqual(30.00m, new Billing().AmountToCharge(Order));
    }
}
