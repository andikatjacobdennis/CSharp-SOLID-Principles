// InterfaceSegregationTests.cs: each machine implements only the jobs it can do, and every job it promises works
namespace InterfaceSegregation.Tests;

[TestClass]
public sealed class InterfaceSegregationTests
{
    [TestMethod]
    public void EachMachine_ImplementsOnlyTheJobsItCanDo()
    {
        CollectionAssert.AreEquivalent(new[] { typeof(IPrinter), typeof(IScanner), typeof(IFax) }, typeof(AllInOne).GetInterfaces());
        CollectionAssert.AreEquivalent(new[] { typeof(IPrinter) }, typeof(BasicPrinter).GetInterfaces());
        CollectionAssert.AreEquivalent(new[] { typeof(IScanner) }, typeof(DeskScanner).GetInterfaces());
    }

    [TestMethod]
    public void EveryJobAMachinePromises_Works()
    {
        // No machine has a method that throws: if it says it can do a job, it does it.
        object[] machines = [new AllInOne(), new BasicPrinter(), new DeskScanner()];
        string output = Lesson.Capture(() =>
        {
            foreach (var machine in machines)
            {
                if (machine is IPrinter printer) printer.Print("a.pdf");
                if (machine is IScanner scanner) scanner.Scan("a.pdf");
                if (machine is IFax fax) fax.Fax("a.pdf", "0123");
            }
        });
        Assert.AreEqual("""
            All-in-one: printed a.pdf
            All-in-one: scanned a.pdf
            All-in-one: faxed a.pdf to 0123
            Basic printer: printed a.pdf
            Desk scanner: scanned a.pdf
            """.Replace("\r", ""), output);
    }

    [TestMethod]
    public void EachRole_HasOnlyTheMethodsForThatJob()
    {
        Assert.HasCount(1, typeof(IPrinter).GetMethods());
        Assert.HasCount(1, typeof(IScanner).GetMethods());
        Assert.HasCount(1, typeof(IFax).GetMethods());
    }
}
