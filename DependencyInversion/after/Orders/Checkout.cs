// Checkout.cs: places an order; the notifier it's given tells the customer
class Checkout(INotifier notifier)
{
    public bool PlaceOrder(string customer, int items)
    {
        if (items <= 0) return false;
        notifier.Notify(customer, $"Your order of {items} items is confirmed.");
        return true;
    }
}

