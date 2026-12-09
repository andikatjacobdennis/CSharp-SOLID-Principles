// Program.cs: one customer's order
decimal[] prices = [9.99m, 14.61m];
var invoice = new Invoice("Ana", prices);

Console.WriteLine($"Items:    {string.Join(" + ", prices)} = {invoice.Subtotal}");
Console.WriteLine($"Receipt:  {new Receipt().Line(invoice)}");
Console.WriteLine($"Charged:  {new Billing().AmountToCharge(invoice):0.00}");

