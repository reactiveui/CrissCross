# AGENTS.md

Rules for coding agents in `CrissCross`: view model navigation, themed controls and live charts for ReactiveUI apps on WPF, WinForms, WinUI, Avalonia and MAUI. Every rule is mandatory.

## Layout

| Path | Contents |
| --- | --- |
| `src/CrissCross.slnx` | The only solution. Run every `dotnet` command from `src/`. |
| `src/CrissCross.WithoutExamples.slnf`, `src/CrissCross.Examples.slnf` | Solution filters for CI. Every project is in exactly one of them. |
| `src/CrissCross` | Platform-neutral core: navigation, `RxObject`, shared state models. No UI framework types. |
| `src/CrissCross.WPF`, `.WinForms`, `.WinUI`, `.Avalonia`, `.Maui` | Navigation hosts and windows. |
| `src/CrissCross.WPF.UI`, `.WinUI.UI`, `.Avalonia.UI`, `.Maui.UI` | Themed controls. |
| `src/CrissCross.Plot.Core` | Plotting engine, namespace `CrissCross.Plot`. |
| `src/CrissCross.Plot.Shared` | Shared project for the WPF, WinUI, Avalonia and MAUI chart packages. `PLOT_WINUI`, `PLOT_AVALONIA` and `PLOT_MAUI` select the namespace. |
| `src/*.Reactive` | `System.Reactive` variants. They link their sibling's source and define `REACTIVE_SHIM` and `REACTIVELIST_REACTIVE`; every edit must compile in both modes. |
| `src/Shared` | Internal sources that several packages compile in with `Compile Include`. |
| `src/Polyfills` | Our own .NET Framework polyfills, guarded with `#if !NET` and compiled in by `Directory.Build.props`. No polyfill package. |
| `src/CrissCross.SourceGenerators`, `src/CrissCross.WPF.UI.SymbolGenerator` | Source generators: named color tables, settings accessors, symbol fonts. They build against the oldest compiler that can use them. |
| `src/WinUiMarkup.targets` | Merges `Controls/<Name>/<Name>.xaml` into each WinUI package's `Themes/Generic.xaml`. Never write a `Generic.xaml` by hand. |
| `src/tests` | `<Library>.Tests` (parallel) and `<Library>.Serial.Tests` (one test at a time). `src/tests/Shared` holds the tests of `src/Shared`. |
| `src/benchmarks`, `src/examples` | BenchmarkDotNet suites; sample apps and galleries (not shipped, not in coverage). |

Take target frameworks from the `CrissCross*Targets` properties in `src/Directory.Build.props`; never hard-code a list.

## Build and test

Needs the .NET 11 SDK, the .NET 10 runtime for `net10.0` tests, Android SDK platforms 36 and 37 (`ANDROID_HOME`), and a full clone for MinVer.

```bash
cd src
dotnet workload restore CrissCross.slnx
dotnet restore CrissCross.slnx -p:Configuration=Release
dotnet build CrissCross.slnx -c Release --no-restore
dotnet test --project tests/CrissCross.Tests/CrissCross.Tests.csproj -c Release -- --treenode-filter "/*/*/NavigationRegistryPropertyTests/*"
dotnet test --project <test project> -c Release --coverage --coverage-output-format cobertura
dotnet run -c Release --project benchmarks/<benchmark project> -f net11.0 -- --filter "*"
```

- Restore with `-p:Configuration=Release`: only Release leaves the iOS example out.
- Test one project at a time, never the solution, never with `--no-build`. Runner flags go after `--`.
- Every test project uses the `StalledTests.Mtp.Extensions` package. It reports each test that runs for over 60 seconds, with its source line and the other running tests. `--stalled-test-after <seconds>` changes the time, and 0 turns it off.
- Windows targets build on every OS. Tests that load WPF, WinForms or WinUI run only on Windows. Apple targets need Windows or macOS.

## Hard rules

- **Analyzers are the gate.** Only StyleSharp, PerformanceSharp, SecuritySharp and the .NET analyzers. No `NoWarn`, `#pragma warning disable`, `[SuppressMessage]`, `GlobalSuppressions` or weaker `.editorconfig` severity. Fix the code, and remove a suppression when you touch the code it covers.
- **No production friend assemblies.** `InternalsVisibleTo` names test and benchmark assemblies only. Share code with `Compile Include` or a public contract in `CrissCross`.
- **Guards and locks.** Use `ArgumentExceptionHelper`, `ArgumentOutOfRangeExceptionHelper` and `ObjectDisposedExceptionHelper`, and lock on a `private readonly Lock _gate = new();` field. Global aliases bind them per target; no `#if` at call sites.
- **Target-specific code.** `#if`/`#else` between targets goes in a small static class in a `Compat` folder: `src/Shared/Compat` when several packages need it, otherwise the package's own. Each method does one basic step on every target, such as `ListSpans.TryGetSpan` or `NumberLanes.Measure`. The operations built on it live in another class, and neither they nor their callers hold an `#if`. When .NET Framework needs more than a few lines of its own, they go in a separate class in `<Class>.NetFramework.cs`, wrapped whole in `#if NETFRAMEWORK` and marked `[ExcludeFromCodeCoverage]`, with a class of the same members under the opposite condition.
- **.NET Framework is built, never tested.** `net47` to `net481` must compile. No test targets them and their code never counts in coverage. Tests and coverage are `net10.0` and `net11.0` only.
- **XAML namespaces are a public contract.** Never change the `https://github.com/reactivemarbles/CrissCross*` addresses.
- **Cross-platform.** No platform-only packages or unguarded `[SupportedOSPlatform]` APIs outside the platform packages.
- **Async.** No `.Result`, `.Wait()`, `GetAwaiter().GetResult()` or `Thread.Sleep`. Pass `CancellationToken` explicitly.
- **Schedulers.** Use `RxSchedulers`.
- **Scripts.** Automation is a C# file-based app (`dotnet run --file file.cs`). Scratch output goes in `~/.cache`.
- **Files.** C# files hold ASCII only; write other characters as `\uXXXX` or `\UXXXXXXXX`. Delete a file instead of leaving it empty.

## Types and data

- **Records for data.** Data carriers and internal state are `record` or `readonly record struct`, changed with `with`. Classes are `sealed` unless a UI framework or a user needs to derive from them.
- **No inheritance between our own types.** Derive only from types another framework requires (a UI control, `ReactiveObject`, `EventArgs`, `Exception`, `Attribute`). The one exception: a generic WPF XAML root derives from its non-generic class, because compiled XAML needs it. Users may still derive from our public classes, so never seal one or drop a `virtual` member to enforce this.
- **Interfaces are the abstraction.** Contracts that callers program against are interfaces, with no default member bodies. Add one where it helps users.
- **Repeated members get their own file.** Members a class must repeat from its sibling classes, because it cannot inherit them, go in a partial file named `<Class>.Members.cs` (or the existing `.Appearance.cs`, `.Layered.cs`, `.Picker.cs` and `.TextInput.cs`). They hold declarations and one-line forwards only; the logic stays in the shared static rules. `sonarCpdExclusions` in `ci-build.yml` leaves exactly these suffixes out of copy-paste detection, so nothing else may go in them.
- **Shared logic is static.** An immutable state record plus `static` methods that take the state and inputs and return the result. Static classes hold no mutable state. Prefer one generic state record to copies that differ only in a type.
- **No tuples.** No tuple type, tuple expression, `ValueTuple` or `Tuple` anywhere, tests and examples included. Use a named `readonly record struct`; deconstructing a positional record is fine. A CsCheck `Gen.Select` always ends in a selector (`Drawn.Of` for a plain set of values), so it never returns a generator of tuples. The one exception is what Roslyn itself types as tuples: the value of `IncrementalValueProvider.Combine`, the only way to join two generator inputs, and `IncrementalGeneratorRunStep.Outputs`. The generators and their tests take each one apart where they read it.
- **No reflection.** Nothing from `System.Reflection`, no `Activator.CreateInstance`, `MakeGenericType` or `TypeDescriptor`. Use a source generator, generics, an interface or a typed registration. A `Type` as a key is fine. Keep `net10.0` and `net11.0` trim and AOT clean. The WPF and WinForms packages are the one exception to trim and AOT: WPF supports neither, and WinForms does not support them yet, so `Directory.Build.props` leaves both out of the AOT settings. Remove the WinForms condition there once WinForms supports AOT. Both still use no reflection of our own.
- **Native and COM calls are source generated.** `[LibraryImport]` in a `NativeMethods` class on every target; `[GeneratedComInterface]` and `[GeneratedComClass]` on modern .NET, and vtable function pointers in the same interop class on .NET Framework. No `[DllImport]`, `[ComImport]` or `Marshal` object marshalling. A new native boundary needs the owner's approval.
- **No third-party parsers or `Regex`.** Parse with our own code, over spans of the source in the form it is held: bytes for files, UTF-16 for text the editor already holds as a string. Never convert a whole source just to parse it.
- Hard-to-test logic moves into an `internal static` method that tests call directly.

## Performance

- Skip work first: argument and disposal checks, then early exits, then the work. Never allocate before an early exit.
- No LINQ, `yield return` or closures on hot paths. Lambdas are `static` where they can be.
- One dictionary lookup per operation, `StringComparer.Ordinal` for string keys, no frozen collections.
- Read runs of data as `ReadOnlySpan<T>` where the target can give one without a copy, and use vectors for long scans. Never vectorise a floating-point sum: its last digits would depend on the machine.
- Every allocation-sensitive path has a `[MemoryDiagnoser]` benchmark. Look at allocations first, then time.
- `src/benchmarks/allocations-explained.json` explains each allocation that must stay, by `type`, `frame` and `reason`. Remove an allocation if you can; add an entry only for what a trace shows. Update the file when you change what is allocated.
- Never claim a speed-up from reading code. Only clean BenchmarkDotNet runs count as evidence.

## Tests

- TUnit on Microsoft Testing Platform. Every test is `async Task`, awaits every assertion, and has XML docs.
- Classes are `<ClassUnderTest>Tests`, plus `<ClassUnderTest>PropertyTests` with CsCheck for public API. Name tests after behaviour.
- **Executors, never hooks.** No `[Before]`, `[After]`, `[BeforeEvery]` or `[AfterEvery]`. An `ITestExecutor`, attached with `[TestExecutor<T>]`, installs and restores ambient state: a UI thread, an application, a scheduler, a locator, a culture.
- **Cultures.** A culture-dependent test names its culture with an attribute. Never assign `CultureInfo.CurrentCulture` by hand or rely on the machine's culture.
- **Serial tests.** A test that shares process-wide state goes in `<Library>.Serial.Tests`, whose project file marks the whole assembly `NotInParallel`. No class or method carries that attribute.
- Wait on observable conditions with bounded timeouts; never `Task.Delay` and hope.
- The goal is 100% line and branch coverage of shipping code. Code that cannot run in a test process is kept as small as possible and marked `[ExcludeFromCodeCoverage]`. It is the runtime's own attribute on every target: never polyfill it, and never pass `Justification`, which .NET Framework does not have.

## Pull requests

One PR per piece of work, one commit unless asked otherwise, Conventional Commit messages, no AI attribution. When public behaviour changes, update the guide under `docs`, and `README.md` if the quick start changes. Guides describe only the current version; what users must change goes in `docs/migration`.
