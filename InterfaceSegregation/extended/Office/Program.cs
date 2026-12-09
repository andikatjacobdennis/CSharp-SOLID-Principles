// Program.cs: each screen asks only for the job it needs
IScanner[] scanners = [new AllInOne(), new DeskScanner()];
IPrinter[] printers = [new AllInOne(), new BasicPrinter()];

foreach (IScanner scanner in scanners) scanner.Scan("receipt.pdf");
foreach (IPrinter printer in printers) printer.Print("receipt.pdf");

