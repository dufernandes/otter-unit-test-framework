# Otter Unit Test Framework

> ⚠️ **Archived — for historical reference only.** This project was built for **.NET Framework 2.0–4.0** and **Windows Forms**. It does not run on .NET Core or modern .NET. It is preserved here as a portfolio piece and a record of a tool that filled a real gap in the .NET Express IDE ecosystem at the time it was written.

![Otter](docs/images/otter.jpg)

---

## What This Was

In 2007, Microsoft's full Visual Studio editions shipped with a built-in unit testing framework. The free **Express editions** — Web Developer Express, C# Developer Express — did not. For developers using those IDEs, there was no testing tooling available out of the box.

This project filled that gap. Otter Unit Test Framework is a complete unit testing framework for .NET, modelled after **JUnit** (Java), providing:

- A `TestCaseTemplate` base class to inherit from when writing test classes
- A naming convention for test methods (`TestCase*`) discovered automatically via reflection
- `StartUp()` and `TearDown()` lifecycle hooks called before and after each test method
- A full `Assert` class with value, reference, null, boolean, and comparison assertions
- An `[ExpectedException]` attribute for testing methods that should throw
- A Windows Forms GUI runner with pass/fail display, filtering by class, a log view, and per-test message drill-down
- A singleton `OtterUnitTestFrameworkApplication` factory to register test classes and launch the runner

Anyone familiar with JUnit adapted to it immediately by design.

## What Replaced It

NUnit existed at the time but was less accessible to beginners and Express users. Once Microsoft extended unit testing support to all Visual Studio editions and Express editions were eventually discontinued, the problem this tool solved ceased to exist. NUnit, xUnit, and MSTest are the modern choices for .NET testing.

If you are building something new, use one of those. Do not use this project.

---

## Architecture

The framework is split into three projects inside `src/`:

```
src/
├── OtterUnitTestFramework/          # The core library — produces OtterUnitTestFramework.dll
│   ├── Public/
│   │   ├── Assert.cs                # All assertion methods
│   │   ├── ExpectedExceptionAttribute.cs  # [ExpectedException] attribute
│   │   ├── OtterUnitTestFrameworkApplication.cs  # Singleton entry point / launcher
│   │   └── Test/
│   │       └── TestCaseTemplate.cs  # Abstract base class for all test classes
│   ├── Forms/
│   │   ├── OtterUnitTestFrameworkForm.cs  # Main GUI runner
│   │   ├── SimpleMessageForm.cs     # Generic message dialog
│   │   ├── SplashForm.cs            # Splash screen on launch
│   │   └── TestMessageForm.cs       # Per-test detail dialog
│   ├── DataStruct/
│   │   ├── TestCaseTemplateList.cs  # Registry of registered test classes
│   │   ├── TestCaseTemplateDisplayer.cs  # View model for the GUI grid
│   │   └── Reflection/
│   │       └── SimpleBinder.cs      # Reflection helper for test method discovery
│   ├── Event/
│   │   └── TestRegistration.cs      # API for registering TestCaseTemplate instances
│   └── Exceptions/
│       └── AssertionException.cs    # Thrown when any Assert call fails
│
├── OtterUnitTestFrameworkRunner/    # Sample Windows App runner (desktop)
│   └── Test/
│       ├── TestCase.cs              # Sample tests covering all Assert methods
│       ├── SecondTestCase.cs        # Second sample test class
│       └── ThirdTestCase.cs         # Third sample test class
│
└── ASPNETWebApplicationTester/      # Sample ASP.NET Web Application runner
    └── Test/
        ├── TestCase.cs
        ├── SecondTestCase.cs
        └── ThirdTestCase.cs
```

### How It Works

Test discovery and execution are driven entirely by **reflection**. When the runner launches, it inspects every registered `TestCaseTemplate` subclass for public, void, parameterless methods whose names start with `TestCase`. For each method found:

1. `StartUp()` is called on the test instance
2. The test method is invoked
3. If `[ExpectedException]` is present, the runner checks whether the thrown exception matches (including inherited types); a missing or wrong exception is a failure
4. If `Assert` methods throw `AssertionException`, the test fails with the exception message
5. `TearDown()` is called regardless of outcome

The GUI runner (`OtterUnitTestFrameworkForm`) displays results in a grid with class name, method name, and pass/fail status, with a running log and double-click drill-down into individual test messages.

### How to Write Tests (historical reference)

```csharp
using OtterUnitTestFramework.Public;
using OtterUnitTestFramework.Public.Test;

public class MyTests : TestCaseTemplate
{
    private MyService _service;

    public override void StartUp()
    {
        _service = new MyService();
    }

    public override void TearDown()
    {
        _service = null;
    }

    public void TestCaseAddsCorrectly()
    {
        Assert.AreEqual(4, _service.Add(2, 2));
    }

    public void TestCaseThrowsOnNullInput()
    {
        // expects exception — test passes if InvalidOperationException is thrown
    }

    [ExpectedException(typeof(InvalidOperationException))]
    public void TestCaseThrowsOnNullInputWithAttribute()
    {
        _service.Add(null, null);
    }
}
```

Register and launch in your Windows Application's `Main()`:

```csharp
OtterUnitTestFrameworkApplication app = OtterUnitTestFrameworkApplication.GetInstance();
app.TestRegistration.RegisterTest(new MyTests());
app.ExecuteApplication();
```

### Assert Methods

| Method | Passes when |
|---|---|
| `Assert.IsTrue(expr)` | `expr` is true |
| `Assert.IsFalse(expr)` | `expr` is false |
| `Assert.AreEqual(a, b)` | `a.Equals(b)` |
| `Assert.AreNotEqual(a, b)` | `!a.Equals(b)` |
| `Assert.AreReferencesEqual(a, b)` | `ReferenceEquals(a, b)` |
| `Assert.AreReferencesNotEqual(a, b)` | `!ReferenceEquals(a, b)` |
| `Assert.IsGreater(a, b)` | `a.CompareTo(b) > 0` |
| `Assert.IsLess(a, b)` | `a.CompareTo(b) < 0` |
| `Assert.IsNull(expr)` | `expr == null` |
| `Assert.IsNotNull(expr)` | `expr != null` |
| `Assert.Fail(message)` | Never — immediately fails the test |
| `Assert.Fail(exception)` | Never — fails with exception details |
| `Assert.ShowMessage(message)` | Always — shows a dialog, does not affect result |

All methods have an optional `errorMessage` overload shown in the failure output.

---

## Compiled Release

A pre-compiled `OtterUnitTestFramework.dll` targeting .NET Framework 4.0 is in `releases/`. Reference it directly if you want to use the framework without building from source.

**Requirements to run:** Windows, .NET Framework 4.0 (classic, not .NET Core/5+).

---

## Historical Context

This was written in 2007 during the early years of the author's career, at a time when unit testing in .NET was far from mainstream and entirely absent from the free Express IDEs. The goal was simple: give Express edition users the same testing workflow that JUnit had made familiar in Java. It went through six versions, was hosted on SourceForge, included versioned user guides, and was maintained across multiple IDE generations — from Visual Studio 2005 through Visual Studio Express 2010.

The design — reflection-based test discovery, a template method pattern for lifecycle hooks, exception-as-failure signalling in `Assert`, and an attribute for expected exceptions — mirrors the core ideas of every major xUnit-family framework. Building it from scratch, as a junior developer, required understanding those ideas deeply enough to implement them independently.

*This was written early in my career. I include it here because the problem it solved was real, the design holds up, and it reflects how I think about software — purposeful, user-focused, and built to be understood.*

---

## Author

**Eduardo Fernandes**
Software Engineer · Berlin
[github.com/dufernandes](https://github.com/dufernandes)

*Originally published on SourceForge: [otterunittest.sourceforge.net](https://otterunittest.sourceforge.net)*
