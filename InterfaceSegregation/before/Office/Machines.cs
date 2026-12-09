// Machines.cs: the two machines in the office
class AllInOne : IOfficeMachine
{
    public void Print(string document) =>
        Console.WriteLine($"All-in-one: printed {document}");
    public void Scan(string document) =>
        Console.WriteLine($"All-in-one: scanned {document}");
    public void Fax(string document, string number) =>
        Console.WriteLine($"All-in-one: faxed {document} to {number}");
}

class BasicPrinter : IOfficeMachine
{
    public void Print(string document) =>
        Console.WriteLine($"Basic printer: printed {document}");

    // It can't scan or fax, but the interface makes it write these.
    public void Scan(string document) =>
        throw new NotSupportedException("Basic printer can't scan");
    public void Fax(string document, string number) =>
        throw new NotSupportedException("Basic printer can't fax");
}

