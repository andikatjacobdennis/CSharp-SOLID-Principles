// Invoice.cs: works out the charge, and the receipt line
class Invoice(string customer, decimal[] prices)
{
    // The amount taken from the customer's card: the finance team's rule.
    public decimal AmountToCharge() => Math.Round(Subtotal() * 1.2m, 2);

    // The line printed on the receipt: the design team's rule.
    public string ReceiptLine() => $"{customer}: {Subtotal()} + tax";

    // Shared by both. Last week: "whole pounds look tidier on the receipt".
    private decimal Subtotal() => Math.Round(prices.Sum());
}

