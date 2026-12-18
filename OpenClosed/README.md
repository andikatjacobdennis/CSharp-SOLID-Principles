# Open/Closed Principle

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Single Responsibility Principle](../SingleResponsibility) · [Liskov Substitution Principle →](../LiskovSubstitution)</sub>

<a href="https://www.youtube.com/watch?v=F5H1lK4vFCw&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/F5H1lK4vFCw/maxresdefault.jpg" width="560" alt="Watch the lesson: Open/Closed Principle in C#: Why Did Staff Lose Their Discount on Black Friday?"></a>

▶ **Watch the lesson:** [Open/Closed Principle in C#: Why Did Staff Lose Their Discount on Black Friday?](https://www.youtube.com/watch?v=F5H1lK4vFCw&list=PLZ1Ge2ttG5Uw)

A Black Friday discount went live, and the shop's own staff quietly lost their bigger discount. We run real code with that bug, see how adding one line to a working method broke an existing rule, and fix it in two steps: the policy (the biggest discount wins) written down in one place, and the Open/Closed Principle, so each discount is its own class, and a new one plugs in without editing the others. Then we add a student discount and retire Black Friday without touching the calculator. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Discounts`](before/Discounts) | The program with the bug, as the video starts: every rule in one method |
| [`after/Discounts`](after/Discounts) | The fix: each rule is a class that plugs in |
| [`extended/Discounts`](extended/Discounts) | The fix, with the new request added: students in, Black Friday out (one new class, no edits to the old ones) |
| [`OpenClosed.Tests`](OpenClosed.Tests) | MSTest tests: the principle's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Discounts
dotnet run
cd ../..

cd after/Discounts
dotnet run
cd ../..

cd extended/Discounts
dotnet run
cd ../..
```

## Test it

```
dotnet test OpenClosed.Tests
```

## Try it yourself

1. Reproduce the bug: add a rule at the top of the if statements, and watch the staff discount disappear.
2. Make IDiscountRule, one class for each rule, and a calculator that gives the best discount on offer.
3. Add a student discount with one new class, and take Black Friday out of the list.

> [!NOTE]
> **Setup:** a .NET 10 console project, with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Single Responsibility Principle](../SingleResponsibility) · [Liskov Substitution Principle →](../LiskovSubstitution)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
