// DiscountCalculator.cs: gives the best discount any rule offers
class DiscountCalculator(IEnumerable<IDiscountRule> rules)
{
    public decimal Discount(Customer customer, decimal total) =>
        rules.Select(rule => rule.Discount(customer, total)).Append(0m).Max();
}

