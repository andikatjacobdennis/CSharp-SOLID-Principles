# Interface Segregation Principle

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Liskov Substitution Principle](../LiskovSubstitution) · [Dependency Inversion Principle →](../DependencyInversion)</sub>

<a href="https://www.youtube.com/watch?v=M5bdnp1N0sc&list=PLZ1Ge2ttG5Uw"><img src="https://img.youtube.com/vi/M5bdnp1N0sc/maxresdefault.jpg" width="560" alt="Watch the lesson: Interface Segregation Principle in C#: Why Does the Scan Screen Offer a Printer That Can't Scan?"></a>

▶ **Watch the lesson:** [Interface Segregation Principle in C#: Why Does the Scan Screen Offer a Printer That Can't Scan?](https://www.youtube.com/watch?v=M5bdnp1N0sc&list=PLZ1Ge2ttG5Uw)

The office app's scan screen lists every machine, and one of them always fails. We run real code with that bug, see how one big interface forced a basic printer to promise it could scan, and fix it with the Interface Segregation Principle: small interfaces for each job, and each machine implements only the jobs it can really do. Then a scan-only machine that needs no fake methods, and how .NET's collection interfaces follow the same idea. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Office`](before/Office) | The program with the bug, as the video starts: one big interface for every machine |
| [`after/Office`](after/Office) | The fix: one small interface for each job |
| [`extended/Office`](extended/Office) | The fix, with the new request added: a scan-only machine (one class, one interface) |
| [`InterfaceSegregation.Tests`](InterfaceSegregation.Tests) | MSTest tests: the principle's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Office
dotnet run
cd ../..

cd after/Office
dotnet run
cd ../..

cd extended/Office
dotnet run
cd ../..
```

## Test it

```
dotnet test InterfaceSegregation.Tests
```

## Try it yourself

1. Reproduce the bug: a printer that implements Scan by throwing NotSupportedException.
2. Split the interface into IPrinter, IScanner and IFax, and let each screen ask for only the one it needs.
3. Try to put the basic printer in the list of scanners, and read the build error.

> [!NOTE]
> **Setup:** a .NET 10 console project, with implicit usings on. Build the before and after examples as separate projects.

---

<sub>[↑ All 5 principles](../README.md#the-lessons) · [← Liskov Substitution Principle](../LiskovSubstitution) · [Dependency Inversion Principle →](../DependencyInversion)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
