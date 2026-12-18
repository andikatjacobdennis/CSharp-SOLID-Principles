# Single Responsibility Principle

<sub>[↑ All 5 principles](../README.md#the-lessons) · [Open/Closed Principle →](../OpenClosed)</sub>

<a href="https://www.youtube.com/watch?v=7OYDh6IbmHo&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/7OYDh6IbmHo/maxresdefault.jpg" width="560" alt="Watch the lesson: Single Responsibility Principle in C#: Why Did a Tidier Receipt Change the Price?"></a>

▶ **Watch the lesson:** [Single Responsibility Principle in C#: Why Did a Tidier Receipt Change the Price?](https://www.youtube.com/watch?v=7OYDh6IbmHo&list=PLZ1Ge2ttG5Uw)

The design team asked for tidier receipts, and customers started being charged the wrong amount. We run real code with that bug, see how one private helper shared by two jobs carried a receipt change into the price, and fix it with the Single Responsibility Principle: one class for each reason to change. Then what the principle doesn't mean, how far to split, and how .NET separates its own jobs. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Billing`](before/Billing) | The program with the bug, as the video starts: one class, two jobs |
| [`after/Billing`](after/Billing) | The fix: one class for each reason to change |
| [`extended/Billing`](extended/Billing) | The fix, with the new request added: the design team asks again (one line, in one class) |
| [`SingleResponsibility.Tests`](SingleResponsibility.Tests) | MSTest tests: the principle's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Billing
dotnet run
cd ../..

cd after/Billing
dotnet run
cd ../..

cd extended/Billing
dotnet run
cd ../..
```

## Test it

```
dotnet test SingleResponsibility.Tests
```

## Try it yourself

1. Reproduce the bug: round the shared subtotal, and watch the charge change.
2. Split the class: an Invoice record for the facts, Billing for the charge, Receipt for the display.
3. Change the receipt again, and check that the charge stays the same.

> [!NOTE]
> **Setup:** a .NET 10 console project, with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 5 principles](../README.md#the-lessons) · [Open/Closed Principle →](../OpenClosed)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
