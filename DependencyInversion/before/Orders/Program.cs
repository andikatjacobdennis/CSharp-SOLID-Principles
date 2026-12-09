// Program.cs: a quick test, with a customer copied from the live shop
var checkout = new Checkout();
bool placed = checkout.PlaceOrder("ana@example.com", 3);

Console.WriteLine(placed ? "Test passed" : "Test failed");

