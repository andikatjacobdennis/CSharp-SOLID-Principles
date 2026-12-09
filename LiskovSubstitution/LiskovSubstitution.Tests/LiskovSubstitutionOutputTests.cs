// LiskovSubstitutionOutputTests.cs: runs each version of the program, as the video does, and checks what it prints
namespace LiskovSubstitution.Tests;

[TestClass]
public sealed class LiskovSubstitutionOutputTests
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
        Rectangle  5 x 4, area 20
        Square     4 x 4, area 16
        """;

    private const string After = """
        Banner: 5 x 4
        Rectangle  area 20
        Square     area 16
        """;

    private const string Extended = """
        Banner: 5 x 4
        Rectangle  area 20
        Square     area 16
        Circle     area 12.57
        Total area: 48.57
        """;
}
