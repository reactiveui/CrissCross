# Benchmarks

These projects measure how much memory and time CrissCross uses.
They use [BenchmarkDotNet](https://benchmarkdotnet.org/), and they are not shipped.

Look at memory first, then time.
The memory figure hardly changes from run to run. The time depends on the machine and on what else it is doing.

## Projects

| Project | What it measures | Runs on |
| --- | --- | --- |
| `CrissCross.Core.Benchmarks` | Navigation, state models, `RxObject` and the source generators | Windows, Linux, macOS |
| `CrissCross.Plot.Benchmarks` | Drawing charts, scanning their data, ticks and dates | Windows, Linux, macOS |
| `CrissCross.Avalonia.Benchmarks` | Navigation hosts and controls | Windows, Linux, macOS |
| `CrissCross.Avalonia.Plot.Benchmarks` | Live charts | Windows, Linux, macOS |
| `CrissCross.Avalonia.UI.Benchmarks` | Controls, and reading and editing rich text, HTML and RTF | Windows, Linux, macOS |
| `CrissCross.Maui.Benchmarks` | The navigation shell, controls and live charts | Windows, Linux, macOS |
| `CrissCross.WPF.Benchmarks` | Navigation hosts, controls, live charts, GIF images and settings | Windows |
| `CrissCross.WinForms.Benchmarks` | Navigation forms and hosts | Windows |
| `CrissCross.WinUI.Benchmarks` | Navigation hosts, windows and the shell | Windows |
| `CrissCross.WinUI.UI.Benchmarks` | Controls, live charts and GIF images | Windows |

The `.Reactive` packages have no projects of their own, because they compile the same source.

## Run them

Run every command from the `src` folder, in Release.

```bash
# List the benchmarks of a project
dotnet run -c Release --project benchmarks/CrissCross.Core.Benchmarks -f net11.0 -- --list flat

# Run one class
dotnet run -c Release --project benchmarks/CrissCross.Core.Benchmarks -f net11.0 -- --filter "*StateModelBenchmark*"

# Run all of them
dotnet run -c Release --project benchmarks/CrissCross.Core.Benchmarks -f net11.0 -- --filter "*"
```

For the WPF, WinForms and WinUI projects, use `-f net11.0-windows10.0.19041.0`.

To see only the memory, add `--iterationCount 1 --warmupCount 1`. That is much faster, but do not use its times.

BenchmarkDotNet writes its reports to a `BenchmarkDotNet.Artifacts` folder. Git ignores that folder. Put the results that matter in the pull request.

## Read the results

| Column | Meaning |
| --- | --- |
| `Mean` | The average time of one operation |
| `Error` | How far off that average may be. Two results whose ranges overlap are not different. |
| `Gen0`, `Gen1`, `Gen2` | Garbage collections for each 1,000 operations. `Gen2` costs the most. |
| `Allocated` | The .NET memory that one operation creates. A dash means none. |

`Allocated` does not count memory that native code uses, such as SkiaSharp or the WinUI runtime.

## How the UI benchmarks work

- **WPF and WinUI use one UI thread:** controls belong to the thread that made them. The benchmark sends its work to that thread and waits.
- **Some WPF and WinUI benchmarks repeat the work:** they set `OperationsPerInvoke`, so the cost of reaching the UI thread is shared out.
- **WinUI runs in one process:** a process can start only one WinUI application, so BenchmarkDotNet does not start a new process for each benchmark.
- **WinUI needs no window:** only `NavigationWindowLifetime` opens one. It fails on a machine that cannot show WinUI windows.

## Explained allocations

[`allocations-explained.json`](allocations-explained.json) lists the allocations that have to stay, and says why.
It tells the next person which ones were already looked at.
It is a record for people. No build or test reads it.

Each entry has three values:

```json
{
  "type": "System.String",
  "frame": "CrissCross.StepperState.",
  "reason": "The progress text for a control to show. Made when the control reads it."
}
```

| Value | Meaning |
| --- | --- |
| `type` | The start of the name of the type that is created. Empty means every type in that place. |
| `frame` | The start of the name of the CrissCross method that asked for it. A name that ends with a dot covers everything below it. |
| `reason` | What the memory is for, how often it is created, and why it cannot be removed. |

`frame` is the nearest CrissCross method in the call stack, even when WPF, MAUI or .NET creates the object.
The compiler can put a small method inside its caller. The caller is then the one that the trace shows.

### What is in the file

- Results that the caller gets and may keep, such as text or a list.
- Objects that a UI framework makes when a control changes, such as WPF text records or Windows Runtime wrappers.
- Work that is done once for each control or chart.

### What is not in the file

- **Sizes:** they change with the .NET version and the test data. Run the benchmark to see them.
- **Allocations that could be removed:** remove those instead.
- **Every allocation in CrissCross:** the file covers what the traced benchmarks reach.

### Add or change an entry

1. Run the benchmark, and look at `Allocated`.
2. Trace it to find out who creates the memory.
3. Remove the allocation if you can. Reuse a buffer, or leave early when there is nothing to do.
4. If it has to stay, add an entry with the type and the method that the trace shows.
5. When you remove an allocation, remove its entry too.

To trace one benchmark, build the project, and start the program itself with these settings:

```bash
DOTNET_EnableEventPipe=1 \
DOTNET_EventPipeConfig=Microsoft-Windows-DotNETRuntime:0x1:5 \
DOTNET_EventPipeOutputPath=trace.nettrace \
benchmarks/CrissCross.Core.Benchmarks/bin/Release/net11.0/CrissCross.Core.Benchmarks \
  --filter "*StateModelBenchmark.Pagination*" --iterationCount 1 --warmupCount 1 --inProcess
```

In PowerShell, set the three values with `$env:` first.
Open the file in [PerfView](https://github.com/microsoft/perfview) or Visual Studio, and look at the allocation stacks.

- Trace one benchmark at a time, and delete the file afterwards. A file can be hundreds of megabytes.
- .NET records about one allocation in every 100 KB. A type that shows up only a few times proves nothing, so run more operations.
- Leave out the frames of BenchmarkDotNet and of the benchmark itself.
