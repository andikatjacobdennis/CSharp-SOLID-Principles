// Invoice.cs: just the facts of the order
record Invoice(string Customer, decimal[] Prices)
{
    public decimal Subtotal => Prices.Sum();
}

