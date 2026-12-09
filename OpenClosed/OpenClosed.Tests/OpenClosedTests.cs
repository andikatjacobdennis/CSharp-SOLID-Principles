// OpenClosedTests.cs: each rule is its own class, and the calculator gives the best discount any rule offers
namespace OpenClosed.Tests;

[TestClass]
public sealed class OpenClosedTests
{
    private static readonly Customer Staff = new("Ana", "staff");
    private static readonly Customer Loyal = new("Ben", "loyal");
    private static readonly Customer New = new("Cal", "new");
    private static readonly Customer Student = new("Dee", "student");

    [TestMethod]
    public void EachRule_GivesItsDiscountOnlyToItsOwnGroup()
    {
        Assert.AreEqual(30m, new StaffDiscount().Discount(Staff, 100m));
        Assert.AreEqual(0m, new StaffDiscount().Discount(Loyal, 100m));
        Assert.AreEqual(10m, new LoyaltyDiscount().Discount(Loyal, 100m));
        Assert.AreEqual(0m, new LoyaltyDiscount().Discount(Student, 100m));
        Assert.AreEqual(15m, new StudentDiscount().Discount(Student, 100m));
        Assert.AreEqual(0m, new StudentDiscount().Discount(Staff, 100m));
    }

    [TestMethod]
    public void BlackFriday_GivesEveryoneTwentyPercent()
    {
        foreach (var customer in new[] { Staff, Loyal, New, Student })
            Assert.AreEqual(20m, new BlackFridayDiscount().Discount(customer, 100m));
    }

    [TestMethod]
    public void Calculator_GivesTheBestDiscount_SoBlackFridayCannotLowerTheStaffDiscount()
    {
        var calculator = new DiscountCalculator([new StaffDiscount(), new LoyaltyDiscount(), new BlackFridayDiscount()]);
        Assert.AreEqual(30m, calculator.Discount(Staff, 100m));
        Assert.AreEqual(20m, calculator.Discount(Loyal, 100m));
        Assert.AreEqual(20m, calculator.Discount(New, 100m));
    }

    [TestMethod]
    public void Calculator_GivesZero_WhenNoRuleApplies()
    {
        Assert.AreEqual(0m, new DiscountCalculator([new StaffDiscount()]).Discount(New, 100m));
        Assert.AreEqual(0m, new DiscountCalculator([]).Discount(New, 100m));
    }

    [TestMethod]
    public void ANewRule_PlugsInWithoutChangingTheOthers()
    {
        var before = new DiscountCalculator([new StaffDiscount(), new LoyaltyDiscount()]);
        var after = new DiscountCalculator([new StaffDiscount(), new LoyaltyDiscount(), new StudentDiscount()]);
        foreach (var customer in new[] { Staff, Loyal, New })
            Assert.AreEqual(before.Discount(customer, 100m), after.Discount(customer, 100m));
        Assert.AreEqual(15m, after.Discount(Student, 100m));
    }
}
