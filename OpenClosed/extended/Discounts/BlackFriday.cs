// BlackFriday.cs: the new rule, in its own class
class BlackFridayDiscount : IDiscountRule
{
    public decimal Discount(Customer customer, decimal total) => total * 0.20m;
}

