// Program.cs: the scan screen offers every office machine
IOfficeMachine[] machines = [new AllInOne(), new BasicPrinter()];

foreach (IOfficeMachine machine in machines)
{
    try { machine.Scan("receipt.pdf"); }
    catch (NotSupportedException error)
    {
        Console.WriteLine($"Error: {error.Message}");
    }
}

