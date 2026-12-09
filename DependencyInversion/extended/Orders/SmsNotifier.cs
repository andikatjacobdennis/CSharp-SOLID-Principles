// SmsNotifier.cs: text messages, another detail that plugs in
class SmsNotifier : INotifier
{
    public void Notify(string customer, string message) =>
        Console.WriteLine($"TEXT to {customer}: {message}");
}

