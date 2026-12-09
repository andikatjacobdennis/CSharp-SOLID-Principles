// DependencyInversionOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace DependencyInversion.Tests;

[TestClass]
public sealed class DependencyInversionOutputTests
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
        EMAIL to ana@example.com: Your order of 3 items is confirmed.
        Test passed
        """;

    private const string After = """
        Test passed
        Remembered, not sent: ana@example.com: Your order of 3 items is confirmed.
        """;

    private const string Extended = """
        Test passed
        Remembered, not sent: ana@example.com: Your order of 3 items is confirmed.
        TEXT to 07700 900123: Your order of 2 items is confirmed.
        """;
}
