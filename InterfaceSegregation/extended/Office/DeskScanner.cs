// DeskScanner.cs: a new machine that only scans
class DeskScanner : IScanner
{
    public void Scan(string document) =>
        Console.WriteLine($"Desk scanner: scanned {document}");
}

