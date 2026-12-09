// Program.cs: the test gives the checkout a fake notifier
var notifier = new FakeNotifier();
var checkout = new Checkout(notifier);
bool placed = checkout.PlaceOrder("ana@example.com", 3);

const string expected = "ana@example.com: Your order of 3 items is confirmed.";
bool passed = placed && notifier.Sent.SequenceEqual([expected]);

Console.WriteLine(passed ? "Test passed" : "Test failed");
foreach (string message in notifier.Sent)
    Console.WriteLine($"Remembered, not sent: {message}");

// The live shop: text messages (printed in this demo)
var shop = new Checkout(new SmsNotifier());
shop.PlaceOrder("07700 900123", 2);

