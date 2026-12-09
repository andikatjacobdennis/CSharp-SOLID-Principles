// Program.cs: one customer's order
decimal[] prices = [9.99m, 14.61m];
var invoice = new Invoice("Ana", prices);

Console.WriteLine($"Items:    {string.Join(" + ", prices)} = {prices.Sum()}");
Console.WriteLine($"Receipt:  {invoice.ReceiptLine()}");
Console.WriteLine($"Charged:  {invoice.AmountToCharge():0.00}");

