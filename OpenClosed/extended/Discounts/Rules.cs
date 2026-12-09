// Rules.cs: the rules we already had, one class each
class StaffDiscount : IDiscountRule
{
    public decimal Discount(Customer customer, decimal total) =>
        customer.Group == "staff" ? total * 0.30m : 0m;
}

class LoyaltyDiscount : IDiscountRule
{
    public decimal Discount(Customer customer, decimal total) =>
        customer.Group == "loyal" ? total * 0.10m : 0m;
}

