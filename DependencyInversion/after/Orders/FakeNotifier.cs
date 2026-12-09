// FakeNotifier.cs: for tests: remembers each message instead of sending it
class FakeNotifier : INotifier
{
    public List<string> Sent { get; } = [];

    public void Notify(string customer, string message) =>
        Sent.Add($"{customer}: {message}");
}

