// IDiscountRule.cs: one discount rule
interface IDiscountRule
{
    decimal Discount(Customer customer, decimal total);
}

