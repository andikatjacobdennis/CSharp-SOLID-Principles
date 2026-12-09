// InterfaceSegregationOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace InterfaceSegregation.Tests;

[TestClass]
public sealed class InterfaceSegregationOutputTests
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
        All-in-one: scanned receipt.pdf
        Error: Basic printer can't scan
        """;

    private const string After = """
        All-in-one: scanned receipt.pdf
        All-in-one: printed receipt.pdf
        Basic printer: printed receipt.pdf
        """;

    private const string Extended = """
        All-in-one: scanned receipt.pdf
        Desk scanner: scanned receipt.pdf
        All-in-one: printed receipt.pdf
        Basic printer: printed receipt.pdf
        """;
}
