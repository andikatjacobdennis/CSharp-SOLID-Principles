# SOLID Principles in C#

The code from the **SOLID Principles in C#** video series: the five SOLID principles, one short lesson each, made for
revising before a technical interview.

▶ **Watch the series:** [the playlist](https://www.youtube.com/playlist?list=PLZ1Ge2ttG5Uw), starting with [SOLID Principles in C#: What They Are, and How to Revise Them Before an Interview](https://www.youtube.com/watch?v=Ab4CWEE7f7k).

Every lesson follows the same path: a small real program with a real bug, the fix step by step, the console output
before and after, a new request the fix makes easy, the UML, the trade-off, where .NET follows the principle, and
interview questions.

## What's in each folder

- `before/`: the program with the bug, as the video starts.
- `after/`: the fix, following the principle.
- `extended/`: the fix with the video's new request added, to show what the principle makes easy.
- `<Principle>.Tests/`: MSTest tests. The unit tests check the principle's rules on the final code; the output tests
  run each version and check it prints exactly what the video shows.

Every code file is exactly the code shown in the video.

| | Principle | The bug it fixes | Lesson |
|---|---|---|---|
| **S** | [Single Responsibility Principle](SingleResponsibility) | The design team asked for tidier receipts, and customers started being charged the wrong amount. | [Watch](https://www.youtube.com/watch?v=7OYDh6IbmHo) |
| **O** | [Open/Closed Principle](OpenClosed) | A Black Friday discount went live, and the shop's own staff quietly lost their bigger discount. | [Watch](https://www.youtube.com/watch?v=F5H1lK4vFCw) |
| **L** | [Liskov Substitution Principle](LiskovSubstitution) | Our banner tool sets every shape to five by four, and the square comes back four by four. | [Watch](https://www.youtube.com/watch?v=-aRkbetHxw4) |
| **I** | [Interface Segregation Principle](InterfaceSegregation) | The office app's scan screen lists every machine, and one of them always fails. | [Watch](https://www.youtube.com/watch?v=M5bdnp1N0sc) |
| **D** | [Dependency Inversion Principle](DependencyInversion) | A quick test of the checkout passes, but it calls the real email sender: in the live shop, a real customer would get a confirmation for an order they never placed. | [Watch](https://www.youtube.com/watch?v=LUJiah-XfdM) |

## Run a lesson

You need the .NET 10 SDK or newer (the projects target .NET 10).

```
cd SingleResponsibility/before/Billing
dotnet run
```

## Run the tests

```
dotnet test SolidPrinciples.sln
```

Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.
The tests always use one format, so they pass on any computer.

## License

MIT; see [LICENSE](LICENSE).
