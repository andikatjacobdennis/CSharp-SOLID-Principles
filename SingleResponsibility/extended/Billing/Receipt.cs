// Receipt.cs: what the receipt shows, the design team's rules
class Receipt
{
    public string Line(Invoice invoice)
    {
        decimal pounds = Math.Round(invoice.Subtotal);
        return $"{invoice.Customer}, {invoice.Prices.Length} items: {pounds} + tax";
    }
}

