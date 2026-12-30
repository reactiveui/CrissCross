# Limits

CrissCross limits what it loads and keeps, so that a long-running app or a bad file cannot use up the memory. Every limit has a default, and you can change them all.

| Setting | Default | Where to change it |
| --- | --- | --- |
| Navigation history, all hosts | 100 entries | `RoutedNavigationEngine.DefaultMaximumHistoryDepth`. Zero or less keeps every entry. |
| Navigation history, one host | Follows the row above | `MaximumHistoryDepth` on the WPF, WinForms, WinUI and Avalonia `ViewModelRoutedViewHost` and the MAUI `NavigationShell`. Null follows the default; zero or less keeps every entry. |
| Chart binding options, all charts | As the rows below | `ReactivePlotBindingOptions.Default`, set before the charts are created. |
| Series drawn by one binding | 1024 | `ReactivePlotBindingOptions.MaxSeriesCount`. Zero or less draws none; `int.MaxValue` removes the limit. |
| Binding errors kept for later subscribers | 100 | `ReactivePlotBindingOptions.MaximumRetainedErrors`. Zero or less keeps none. |
| Points kept per series by a binding | All | `ReactivePlotBindingOptions.MaxVisiblePoints`. |
| Points kept by one series | All | `ReactivePlotSeriesSettings.MaxPoints`. |
| Updates joined into one batch | 1 | `ReactivePlotBindingOptions.MaxBatchSize`. |
| Batch time window | None | `ReactivePlotBindingOptions.BatchWindow`. |
| Y axes that updates may target | 16 | `ReactivePlotBindingOptions.MaxAxisCount`. A `LiveChart` uses the number of axes it has. |
| Points shown by a `LiveChart` with a fixed window | 600, window off | `LiveChart.UseFixedNumberOfPoints` and `NumberPointsPlotted`. |
| Points kept by a data logger series | Set by each update | `NMaxPoints` in the data logger source, held to the maximum below. |
| Most points any data logger series keeps | 100,000,000 | `ReactivePlotBindingOptions.MaximumLoggedPoints` on `Default`, or `DataLoggerUI.MaximumLoggedPoints` for one series. Less than 1 counts as 1. |
| Largest count typed into MAUI chart settings | 1,000,000 | `LiveChart.MaximumTypedCount` (MAUI). Less than 1 counts as 1. |
| Longest batch window typed into MAUI chart settings | 60,000 ms | `LiveChart.MaximumTypedBatchWindowMilliseconds` (MAUI). Less than 0 counts as 0. |
| What the controls load and keep | See [Control limits](#control-limits) | `ControlResourceLimits.Default`, or `ResourceLimits` on one control. |
| The size of charts, histograms and images | See [Plot limits](#plot-limits) | `PlotResourceLimits.Default`, or `ResourceLimits` on one plot. |

To share one set of binding options between charts, set the app-wide default once at start-up:

```csharp
ReactivePlotBindingOptions.Default = ReactivePlotBindingOptions.Default with
{
    MaxSeriesCount = 4096,
    MaxVisiblePoints = 100_000,
};
```

`Bind` uses `Default` when you give it no options, and so do the bindings a `LiveChart` makes for its `ReactivePlotSources`. You can also pass one options object to each `Bind` call. Each chart package (WPF, Avalonia, MAUI and their `.Reactive` versions) has its own `ReactivePlotBindingOptions`, so set the one you use.

### Control limits

The WPF, WinUI and Avalonia control packages each have a `ControlResourceLimits` record. Replace `Default` once at start-up, or set `ResourceLimits` on one control. A control whose `ResourceLimits` is null follows `Default`.

```csharp
// Every control in the app.
ControlResourceLimits.Default = new() { MaximumImagePixels = 80_000_000 };

// One Avalonia editor.
editor.ResourceLimits = new() { MaximumUndoSteps = 500 };
```

A limit must be positive. Use `int.MaxValue` or `long.MaxValue` to lift one. On an `Image` that uses the attached GIF properties of WPF or WinUI, set `AnimationBehavior.ResourceLimits`.

| WPF and WinUI limit | Default | Over the limit |
| --- | --- | --- |
| `MaximumAnimationPixels` | 16,777,216 | The animation raises its error event. |
| `MaximumImagePixels` | 16,777,216 | The picture is not shown. |
| `MaximumImageBytes` | 32 MB | The BBCode web picture is not shown. |
| `MaximumDownloadBytes` | 32 MB | The download stops and raises the error event. |
| `MaximumFrameCacheBytes` | 256 MB | Frames are decoded as they are shown. |
| `MaximumDownloadCacheBytes` | 256 MB | The oldest downloads are deleted. |
| `MaximumTagLength` | 2,048 characters | The BBCode tag is shown as text. |
| `MaximumNestingDepth` | 32 | Deeper BBCode tags are shown as text. A much higher value can overflow the stack in WPF. |
| `MaximumQueuedMessages` | 50 | The oldest waiting snackbar is dropped. |
| `MaximumNavigationHistory` | 32 | The oldest `NavigationView` entry is dropped. |
| `MaximumGaugeTicks` | 10,000 | The gauge draws no more ticks. |
| `MaximumSettingsFileBytes` | 4 MB | The file is not read, and saving one throws `IOException`. |

| Avalonia limit | Default |
| --- | --- |
| `MaximumPackageBytes`, `MaximumXmlPartBytes` | 64 MB, 16 MB |
| `MaximumXmlElements`, `MaximumXmlNestingDepth` | 500,000, 256 |
| `MaximumInlineNestingDepth`, `MaximumStyleChainLength` | 128, 64 |
| `MaximumDrawings`, `MaximumDocumentCharacters` | 1,000, 67,108,864 |
| `MaximumImageBytes`, `MaximumImagePixels` | 10 MB, 40,000,000 |
| `MaximumPastedImages`, `MaximumPastedImageBytes` | 200, 64 MB |
| `MaximumUndoSteps`, `MaximumUndoBytes` | 100, 64 MB |
| `MaximumTableCells`, `MaximumTableColumns`, `MaximumDocumentTableCells` | 100,000, 1,000, 1,000,000 |
| `MaximumHtmlNestingDepth` | 256 |
| `MaximumStylesheetCharacters`, `MaximumStylesheetRules`, `MaximumInlinedStyleCharacters` | 262,144, 4,096, 8,388,608 |
| `MaximumRtfNestingDepth`, `MaximumRtfTableDepth` | 128, 64 |
| `MaximumFontNameLength`, `MaximumFonts` | 256, 4,096 |
| `MaximumNestingDepth`, `MaximumTagLength` (BBCode) | 64, 2,048 |
| `MaximumQueuedMessages` | 50 |
| `MaximumSettingsFileBytes` | 4 MB |

`JsonFileStore` does not read a settings file over its limit, and saving one throws `IOException`. Set `ResourceLimits` on a store to give it a limit of its own.

The Avalonia `RichTextBox` keeps the open document when it refuses a new one. Loading a document in code throws `InvalidDataException` or `FormatException`.

Two related settings protect an app from content it did not write:

- The WPF `BBCodeBlock` loads `[img]` pictures from the web only when `AllowRemoteImages` is true.
- `JsonFileStore` creates only simple values, tracked types and types that you pass to `AllowType`. Other entries are read as plain JSON values.

### Plot limits

Replace `PlotResourceLimits.Default` once at start-up, or set `ResourceLimits` on a `Plot`. Methods that make a histogram, a range or an image also take the limits as an argument.

| Limit | Default | Over the limit |
| --- | --- | --- |
| `MaximumHistogramBins` | 1,000,000 | Throws `ArgumentOutOfRangeException`. |
| `MaximumContourLevels` | 10,000 | Throws `ArgumentOutOfRangeException`. |
| `MaximumRangeValues` | 10,000,000 | Throws `ArgumentOutOfRangeException`. |
| `MaximumImagePixels` | 100,000,000 | Throws `ArgumentOutOfRangeException`. |
| `MaximumMinorTicks` | 100,000 | The axis gets no minor ticks. |
| `MaximumCachedTypefaces` | 1,000 | The typeface is made again each time. Only `Default` applies. |
