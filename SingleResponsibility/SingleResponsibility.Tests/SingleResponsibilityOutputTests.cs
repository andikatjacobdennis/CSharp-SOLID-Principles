// SingleResponsibilityOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace SingleResponsibility.Tests;

[TestClass]
public sealed class SingleResponsibilityOutputTests
{
    [TestMethod]
    public void Before_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Before, Lesson.Run("before")); // the bug

    [TestMethod]
    public void After_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(After, Lesson.Run("after")); // the fix

    [TestMethod]
    public void Extended_PrintsWhatTheVideoShows() =>
        Lesson.AssertPrints(Extended, Lesson.Run("extended")); // the new request

    private const string Before = """
        Items:    9.99 + 14.61 = 24.60
        Receipt:  Ana: 25 + tax
        Charged:  30.00
        """;

    private const string After = """
        Items:    9.99 + 14.61 = 24.60
        Receipt:  Ana: 25 + tax
        Charged:  29.52
        """;

    private const string Extended = """
        Items:    9.99 + 14.61 = 24.60
        Receipt:  Ana, 2 items: 25 + tax
        Charged:  29.52
        """;
}
