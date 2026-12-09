// DiscountCalculator.cs: every discount rule, in one method
class DiscountCalculator
{
    public bool BlackFriday { get; set; }

    public decimal Discount(Customer customer, decimal total)
    {
        if (BlackFriday) return total * 0.20m;   // added this week
        if (customer.Group == "staff") return total * 0.30m;
        if (customer.Group == "loyal") return total * 0.10m;
        return 0m;
    }
}

