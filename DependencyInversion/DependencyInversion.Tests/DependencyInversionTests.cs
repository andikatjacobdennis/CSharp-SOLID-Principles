// DependencyInversionTests.cs: the checkout depends only on INotifier, so a test can give it a fake and send nothing
namespace DependencyInversion.Tests;

[TestClass]
public sealed class DependencyInversionTests
{
    [TestMethod]
    public void PlacingAnOrder_NotifiesTheCustomerOnce()
    {
        var notifier = new FakeNotifier();
        Assert.IsTrue(new Checkout(notifier).PlaceOrder("ana@example.com", 3));
        Assert.HasCount(1, notifier.Sent);
        Assert.AreEqual("ana@example.com: Your order of 3 items is confirmed.", notifier.Sent[0]);
    }

    [TestMethod]
    public void AnEmptyOrder_IsRefused_AndNobodyIsNotified()
    {
        var notifier = new FakeNotifier();
        Assert.IsFalse(new Checkout(notifier).PlaceOrder("ana@example.com", 0));
        Assert.IsEmpty(notifier.Sent);
    }

    [TestMethod]
    public void WithTheFake_NothingIsSent() =>
        Assert.AreEqual("", Lesson.Capture(() => new Checkout(new FakeNotifier()).PlaceOrder("ana@example.com", 3)));

    [TestMethod]
    public void TheCheckout_IsGivenItsNotifier_AndCannotCreateOne()
    {
        var constructor = typeof(Checkout).GetConstructors().Single();
        Assert.AreEqual(typeof(INotifier), constructor.GetParameters().Single().ParameterType);
    }

    [TestMethod]
    public void EveryDetail_PlugsIntoTheSameInterface()
    {
        string output = Lesson.Capture(() =>
        {
            foreach (INotifier notifier in new INotifier[] { new EmailNotifier(), new SmsNotifier() })
                new Checkout(notifier).PlaceOrder("ana", 2);
        });
        Assert.AreEqual("EMAIL to ana: Your order of 2 items is confirmed.\nTEXT to ana: Your order of 2 items is confirmed.", output);
    }
}
