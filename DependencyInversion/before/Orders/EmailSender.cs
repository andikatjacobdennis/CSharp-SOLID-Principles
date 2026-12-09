// EmailSender.cs: sends real emails (here, it prints what it sends)
class EmailSender
{
    public void Send(string to, string message) =>
        Console.WriteLine($"EMAIL to {to}: {message}");
}

