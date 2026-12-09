// Checkout.cs: places an order, and emails the customer
class Checkout
{
    private readonly EmailSender email = new EmailSender();

    public bool PlaceOrder(string customer, int items)
    {
        if (items <= 0) return false;
        email.Send(customer, $"Your order of {items} items is confirmed.");
        return true;
    }
}

