<p align="center">
  <a href="https://www.youtube.com/playlist?list=PLZ1Ge2ttG5Uw"><img src="docs/banner.svg" width="100%" alt="SOLID Principles in C#: The five SOLID principles, one short lesson each, made for revising before a technical interview."></a>
</p>

<p align="center">
  <a href="https://www.youtube.com/playlist?list=PLZ1Ge2ttG5Uw"><img alt="Watch the series on YouTube" src="https://img.shields.io/badge/Watch_the_series-YouTube-FF0000?style=for-the-badge&logo=youtube&logoColor=white"></a>
  <a href="#quick-start"><img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="#quick-start"><img alt="Tested with MSTest" src="https://img.shields.io/badge/Tests-MSTest-1a7f37?style=for-the-badge"></a>
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/License-MIT-24292f?style=for-the-badge"></a>
</p>

<p align="center">
  <b>The five SOLID principles, one short lesson each, made for revising before a technical interview.<br>
  Every lesson starts with real code that has a real bug, and fixes it step by step.</b>
</p>

<p align="center">
  <a href="https://www.youtube.com/watch?v=Ab4CWEE7f7k&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/Ab4CWEE7f7k/maxresdefault.jpg" width="560" alt="Start here: SOLID Principles in C#: What They Are, and How to Revise Them Before an Interview"></a><br>
  <sub>▶ <b>Start here:</b> <a href="https://www.youtube.com/watch?v=Ab4CWEE7f7k&list=PLZ1Ge2ttG5Uw">SOLID Principles in C#: What They Are, and How to Revise Them Before an Interview</a> · <a href="https://www.youtube.com/playlist?list=PLZ1Ge2ttG5Uw">the whole playlist</a></sub>
</p>

> [!TIP]
> **Revising Git as well?** Watch the [Git Tutorial: Beginner to Advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ): every command on Windows Command Prompt, from your first commit to senior topics. The written tutorial and all the answers are in [Git-Tutorial-Interview-Questions](https://github.com/andikatjacobdennis/Git-Tutorial-Interview-Questions).

## SOLID at a glance

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/solid-at-a-glance-dark.svg">
  <img src="docs/solid-at-a-glance-light.svg" width="100%" alt="S, Single Responsibility: a class has one reason to change. O, Open/Closed: add new behaviour without editing code that works. L, Liskov Substitution: a subtype must work wherever its base type works. I, Interface Segregation: depend only on the methods you use. D, Dependency Inversion: depend on abstractions, not on details.">
</picture>

## The lessons

Click a principle's name for its code and exercises, or a picture to watch its video.

| | Principle | The bug it fixes | Video |
| :---: | --- | --- | :---: |
| **S** | **[Single Responsibility Principle](SingleResponsibility)** | The design team asked for tidier receipts, and customers started being charged the wrong amount. | <a href="https://www.youtube.com/watch?v=7OYDh6IbmHo&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/7OYDh6IbmHo/mqdefault.jpg" width="160" alt="Watch: Single Responsibility Principle in C#: Why Did a Tidier Receipt Change the Price?"></a> |
| **O** | **[Open/Closed Principle](OpenClosed)** | A Black Friday discount went live, and the shop's own staff quietly lost their bigger discount. | <a href="https://www.youtube.com/watch?v=F5H1lK4vFCw&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/F5H1lK4vFCw/mqdefault.jpg" width="160" alt="Watch: Open/Closed Principle in C#: Why Did Staff Lose Their Discount on Black Friday?"></a> |
| **L** | **[Liskov Substitution Principle](LiskovSubstitution)** | Our banner tool sets every shape to five by four, and the square comes back four by four. | <a href="https://www.youtube.com/watch?v=-aRkbetHxw4&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/-aRkbetHxw4/mqdefault.jpg" width="160" alt="Watch: Liskov Substitution Principle in C#: When a Square Isn't a Rectangle"></a> |
| **I** | **[Interface Segregation Principle](InterfaceSegregation)** | The office app's scan screen lists every machine, and one of them always fails. | <a href="https://www.youtube.com/watch?v=M5bdnp1N0sc&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/M5bdnp1N0sc/mqdefault.jpg" width="160" alt="Watch: Interface Segregation Principle in C#: Why Does the Scan Screen Offer a Printer That Can't Scan?"></a> |
| **D** | **[Dependency Inversion Principle](DependencyInversion)** | A quick test of the checkout passes, but it calls the real email sender: in the live shop, a real customer would get a confirmation for an order they never placed. | <a href="https://www.youtube.com/watch?v=LUJiah-XfdM&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/LUJiah-XfdM/mqdefault.jpg" width="160" alt="Watch: Dependency Inversion Principle in C#: The Test That Emails Customers"></a> |

## How every lesson works

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/lesson-path-dark.svg">
  <img src="docs/lesson-path-light.svg" width="100%" alt="1. A real bug. 2. The fix, step by step. 3. Output: before, after. 4. A new request. 5. The UML. 6. The trade-off. 7. Where .NET does it. 8. Interview questions.">
</picture>

A small real program with a real bug, the fix step by step, the console output before and after, a new request the fix makes easy, the UML, the trade-off, where .NET follows the principle, and interview questions, with time to think.

## What is in each folder

```text
SingleResponsibility/
├── README.md                    the lesson: the bug, how to run it, and exercises
├── before/Billing/              the program with the bug, as the video starts
├── after/Billing/               the fix, following the principle
├── extended/Billing/            the fix, with the video's new request added
└── SingleResponsibility.Tests/  unit tests for the principle's rules, and output tests
```

> [!TIP]
> Every file in `before/`, `after/` and `extended/` is exactly the code shown in the video. The output tests run
> each version and check that it prints exactly what the video shows.

## Quick start

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer.

```
git clone https://github.com/andikatjacobdennis/CSharp-SOLID-Principles.git
cd CSharp-SOLID-Principles
cd SingleResponsibility/before/Billing
dotnet run
```

Run every test, for every lesson:

```
dotnet test SolidPrinciples.sln
```

> [!NOTE]
> Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal
> point. The tests always use one format, so they pass on any computer.

## More from Ajdcode

| Video series | Code |
| --- | --- |
| ▶ [Design Patterns in C#: Interview Revision (all 23 patterns)](https://www.youtube.com/playlist?list=PLOjjg95H4i1g) | [CSharp-Design-Patterns](https://github.com/andikatjacobdennis/CSharp-Design-Patterns) |
| ▶ [Git Tutorial: Beginner to Advanced (100 interview questions)](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) | [Git-Tutorial-Interview-Questions](https://github.com/andikatjacobdennis/Git-Tutorial-Interview-Questions) |

<p align="center"><sub>YouTube: <a href="https://www.youtube.com/@Ajdcode">@Ajdcode</a> · <a href="LICENSE">MIT License</a></sub></p>