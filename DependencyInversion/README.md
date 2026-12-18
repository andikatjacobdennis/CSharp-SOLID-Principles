# Dependency Inversion Principle

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Interface Segregation Principle](../InterfaceSegregation)</sub>

<a href="https://www.youtube.com/watch?v=LUJiah-XfdM&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/LUJiah-XfdM/maxresdefault.jpg" width="560" alt="Watch the lesson: Dependency Inversion Principle in C#: The Test That Emails Customers"></a>

▶ **Watch the lesson:** [Dependency Inversion Principle in C#: The Test That Emails Customers](https://www.youtube.com/watch?v=LUJiah-XfdM&list=PLZ1Ge2ttG5Uw)

A quick test of the checkout passes, but it calls the real email sender: in the live shop, a real customer would get a confirmation for an order they never placed. We run real code with that bug (in the demo, the email is printed, not sent), see how a checkout that creates its own email sender can't be run without it, and fix it with the Dependency Inversion Principle: the checkout owns an interface, and email, text messages and a test fake all plug into it. Then dependency inversion versus dependency injection, and how .NET wires it all up for you. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Orders`](before/Orders) | The program with the bug, as the video starts: the checkout creates its own email sender |
| [`after/Orders`](after/Orders) | The fix: the checkout owns an interface, and is given what it needs |
| [`extended/Orders`](extended/Orders) | The fix, with the new request added: text messages for the live shop (one new class; the checkout isn't edited) |
| [`DependencyInversion.Tests`](DependencyInversion.Tests) | MSTest tests: the principle's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Orders
dotnet run
cd ../..

cd after/Orders
dotnet run
cd ../..

cd extended/Orders
dotnet run
cd ../..
```

## Test it

```
dotnet test DependencyInversion.Tests
```

## Try it yourself

1. Reproduce the bug: a Checkout that creates its own EmailSender with new.
2. Make an INotifier interface, pass it to the Checkout's constructor, and test with a FakeNotifier.
3. Add an SmsNotifier for the live shop, without editing the Checkout.

> [!NOTE]
> **Setup:** a .NET 10 console project, with implicit usings on. Build the before and after examples as separate projects.

---

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Interface Segregation Principle](../InterfaceSegregation)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
