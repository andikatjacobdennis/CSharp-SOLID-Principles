// Billing.cs: what to charge, the finance team's rules
class Billing
{
    public decimal AmountToCharge(Invoice invoice) =>
        Math.Round(invoice.Subtotal * 1.2m, 2);
}

