// Student.cs: a new rule, in its own class
class StudentDiscount : IDiscountRule
{
    public decimal Discount(Customer customer, decimal total) =>
        customer.Group == "student" ? total * 0.15m : 0m;
}

