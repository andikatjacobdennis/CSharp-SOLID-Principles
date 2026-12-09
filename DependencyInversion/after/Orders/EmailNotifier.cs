// EmailNotifier.cs: email (printed in this demo), now a detail that plugs in
class EmailNotifier : INotifier
{
    public void Notify(string customer, string message) =>
        Console.WriteLine($"EMAIL to {customer}: {message}");
}

