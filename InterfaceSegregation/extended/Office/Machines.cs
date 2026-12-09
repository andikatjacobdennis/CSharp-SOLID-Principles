// Machines.cs: each machine says which jobs it can do
class AllInOne : IPrinter, IScanner, IFax
{
    public void Print(string document) =>
        Console.WriteLine($"All-in-one: printed {document}");
    public void Scan(string document) =>
        Console.WriteLine($"All-in-one: scanned {document}");
    public void Fax(string document, string number) =>
        Console.WriteLine($"All-in-one: faxed {document} to {number}");
}

class BasicPrinter : IPrinter
{
    public void Print(string document) =>
        Console.WriteLine($"Basic printer: printed {document}");
}

