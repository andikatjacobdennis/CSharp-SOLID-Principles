// Program.cs: this month's discounts, on a 100.00 basket
Customer[] customers =
[
    new("Ana", "staff"), new("Ben", "loyal"), new("Cal", "new"),
    new("Dee", "student"),
];
var calculator = new DiscountCalculator(
    [new StaffDiscount(), new LoyaltyDiscount(), new StudentDiscount()]);

foreach (var customer in customers)
{
    string who = $"{customer.Name} ({customer.Group})";
    decimal off = calculator.Discount(customer, 100m);
    Console.WriteLine($"{who,-13} {off,6:0.00} off");
}

