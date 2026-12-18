# Liskov Substitution Principle

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Open/Closed Principle](../OpenClosed) · [Interface Segregation Principle →](../InterfaceSegregation)</sub>

<a href="https://www.youtube.com/watch?v=-aRkbetHxw4&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/-aRkbetHxw4/maxresdefault.jpg" width="560" alt="Watch the lesson: Liskov Substitution Principle in C#: When a Square Isn't a Rectangle"></a>

▶ **Watch the lesson:** [Liskov Substitution Principle in C#: When a Square Isn't a Rectangle](https://www.youtube.com/watch?v=-aRkbetHxw4&list=PLZ1Ge2ttG5Uw)

Our banner tool sets every shape to five by four, and the square comes back four by four. We run real code with that bug, see how a Square that inherits from a Rectangle breaks a promise the Rectangle makes, and fix it with the Liskov Substitution Principle: one small shape interface, and records that can't be changed after they're made. Then circles that work everywhere at once, and an array in .NET that shows why you need to know a type's whole contract. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Shapes`](before/Shapes) | The program with the bug, as the video starts: a square inherits from a rectangle |
| [`after/Shapes`](after/Shapes) | The fix: separate shapes that keep their promises |
| [`extended/Shapes`](extended/Shapes) | The fix, with the new request added: circles (one new record; the shapes and PrintArea don't change) |
| [`LiskovSubstitution.Tests`](LiskovSubstitution.Tests) | MSTest tests: the principle's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Shapes
dotnet run
cd ../..

cd after/Shapes
dotnet run
cd ../..

cd extended/Shapes
dotnet run
cd ../..
```

## Test it

```
dotnet test LiskovSubstitution.Tests
```

## Try it yourself

1. Reproduce the bug: a Square that inherits from Rectangle, set to 5 by 4.
2. Make an IShape interface, and Rectangle and Square records that both implement it.
3. Try to use a Square where a Rectangle is expected, and read the build error.

> [!NOTE]
> **Setup:** a .NET 10 console project, with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Open/Closed Principle](../OpenClosed) · [Interface Segregation Principle →](../InterfaceSegregation)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
