// OpenClosedOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace OpenClosed.Tests;

[TestClass]
public sealed class OpenClosedOutputTests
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
        Ana (staff)    20.00 off
        Ben (loyal)    20.00 off
        Cal (new)      20.00 off
        """;

    private const string After = """
        Ana (staff)    30.00 off
        Ben (loyal)    20.00 off
        Cal (new)      20.00 off
        """;

    private const string Extended = """
        Ana (staff)    30.00 off
        Ben (loyal)    10.00 off
        Cal (new)       0.00 off
        Dee (student)  15.00 off
        """;
}
