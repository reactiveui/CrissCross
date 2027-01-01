# Building and testing

Run every command from the `src` folder.
The .NET SDK then picks up `src/global.json` and Microsoft.Testing.Platform.

## Set up

1. Install the .NET 11 SDK. Add the .NET 10 runtime to run the `net10.0` tests.
2. Make a full clone. The version number comes from the git history.
3. For Android builds, install SDK platforms 36 and 37, and set `ANDROID_HOME`.
4. Restore the workloads and packages:

```bash
cd src
dotnet workload restore CrissCross.slnx
dotnet restore CrissCross.slnx -p:Configuration=Release
```

## Build

```bash
dotnet build CrissCross.slnx -c Release --no-restore
```

The solution builds on Windows and Linux, including the Windows projects.
Apple targets need Windows or macOS.
The iOS example is a separate build that needs the iOS workload.

### What CI builds

CI splits the solution with two solution filters, so each job needs less memory:

| Filter | Holds | CI does |
| --- | --- | --- |
| `CrissCross.WithoutExamples.slnf` | Every project except the examples | Builds, tests and analyzes it. |
| `CrissCross.Examples.slnf` | The projects under `examples` | Builds them with their full Release packaging, in separate jobs. |

An example that a test project references also builds with that test project.

When you add a project to `CrissCross.slnx`, add it to one of the filters too.
A test in `CrissCross.Tests` fails until you do.

## Test

Test one project at a time. The solution also holds example apps for devices, so `dotnet test` on the solution does not work.

```bash
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release
```

Put runner options after `--`. This runs one test class:

```bash
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release -- --treenode-filter "/*/*/NavigationRegistryPropertyTests/*"
```

This measures coverage:

```bash
dotnet test --project <test project> -c Release --coverage --coverage-output-format cobertura
```

Do not use `--no-build`, because it can run old code.

### Where tests go

- Each library has one test project, named after it, such as `CrissCross.WPF.UI.Tests`. Its `.Reactive.Tests` sibling runs the same tests on the `.Reactive` package.
- `tests/CrissCross.Plot.Shared.Tests` holds tests that the WPF, Avalonia and MAUI chart projects share.
- Tests that load WPF, WinForms or WinUI build everywhere and run only on Windows.

### How to write tests

- Use TUnit. Make every test `async Task`, and await every assertion.
- Name a test class `<Class>Tests`, and name each test after the behavior it checks.
- Give every public member a [CsCheck](https://github.com/AnthonyLloyd/CsCheck) property test in `<Class>PropertyTests`. Compare the result with something outside the code, such as a simple model or a published standard.
- For a bug, write a test that fails first, then fix the bug.
- Wait for something you can observe, with a time limit. Do not wait for a fixed time.
- Check that a view, chart or handler can be collected after it is removed.

The goal is full line and branch coverage of the libraries.
Generated code does not count.

## Benchmarks

```bash
dotnet run -c Release --project benchmarks/<benchmark project> -f net11.0 -- --filter "*"
```

Run the WPF, WinForms and WinUI suites on Windows, with `-f net11.0-windows10.0.19041.0`.

Look at allocations first, then time.
Put the results in the pull request, and do not commit the output files.
The [benchmarks guide](../../src/benchmarks/README.md) explains the projects, the results and the list of explained allocations.

## Run a gallery

The galleries show every control, with switches for the theme:

| Gallery | Command | Runs on |
| --- | --- | --- |
| Avalonia | `dotnet run --project examples/CrissCross.Avalonia.UI.Gallery -f net11.0` | Windows, Linux, macOS |
| WPF | `dotnet run --project examples/CrissCross.WPF.UI.Gallery -f net11.0-windows10.0.19041.0` | Windows |
| MAUI | `dotnet run --project examples/CrissCross.Maui.UI.Gallery -f net11.0-windows10.0.19041.0` | Windows |

After you change a control, open its gallery page in the light, dark and high contrast themes.
Go to another page and back to check that nothing runs twice.
