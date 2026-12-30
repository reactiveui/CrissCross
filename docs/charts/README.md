# Live charts

A `LiveChart` draws data from observables as it arrives.
The WPF, WinUI, Avalonia and MAUI packages have the same sources, options and chart types, so a chart set-up moves between them with few changes.

| Package | Namespace |
| --- | --- |
| `CrissCross.WPF.Plot` | `CrissCross.WPF.Plot` |
| `CrissCross.WinUI.Plot` | `CrissCross.WinUI.Plot` |
| `CrissCross.Avalonia.Plot` | `CrissCross.Avalonia.Plot` |
| `CrissCross.Maui.Plot` | `CrissCross.Maui.Plot` |

## Add a chart

### WPF

Load the [WPF control resources](../controls/wpf.md#app-resources), then add the chart:

```xml
<plot:LiveChart xmlns:plot="https://github.com/reactivemarbles/CrissCross.ui"
                TitleContent="Live measurements"
                ReactivePlotSources="{Binding Sources}" />
```

### WinUI

Load the [WinUI control resources](../controls/winui.md), then add the chart. The chart builds its content in code, so it needs no XAML of its own:

```xml
<plot:LiveChart xmlns:plot="using:CrissCross.WinUI.Plot"
                TitleContent="Live measurements"
                ReactivePlotSources="{x:Bind ViewModel.Sources}" />
```

`WinUiPlot` is the plot control on its own, for a plot you fill in code:

```csharp
var plot = new WinUiPlot();
plot.Plot.Add.Signal(Generate.Sin(100));
plot.Refresh();
```

### Avalonia

Load `FluentTheme` and the [Avalonia control styles](../controls/avalonia.md#app-styles), then add the chart:

```xml
<plot:LiveChart xmlns:plot="clr-namespace:CrissCross.Avalonia.Plot;assembly=CrissCross.Avalonia.Plot"
                TitleContent="Live measurements"
                ReactivePlotSources="{Binding Sources}" />
```

### MAUI

Register the drawing handlers in `MauiProgram`:

```csharp
builder
    .UseMauiApp<App>()
    .UseCrissCrossMauiUi()
    .UseCrissCrossPlot();
```

Then add the chart:

```xml
<plot:LiveChart xmlns:plot="clr-namespace:CrissCross.Maui.Plot;assembly=CrissCross.Maui.Plot"
                TitleContent="Live measurements"
                ReactivePlotSources="{Binding Sources}" />
```

### Chart settings

| Property | Use |
| --- | --- |
| `ReactivePlotSources` | The data to draw. |
| `TitleContent` | The title above the chart. |
| `UseFixedNumberOfPoints` | Shows only the newest points. |
| `NumberPointsPlotted` | How many points that is. The default is 600. |

The settings button on the chart lets the user change axis limits, colors, line and marker styles, visibility and limits for each series.
Numbers there are shown and typed the way the user's current culture writes them, such as `2,5` in German.
Ctrl+click adds a label at a point on the desktop charts.

## Feed it data

A source turns an observable into one series.
Give the chart one source for each series:

```csharp
using CrissCross.WPF.Plot;

public sealed class MeasurementsViewModel
{
    public MeasurementsViewModel(IObservable<TimestampedValue> temperature) =>
        Sources = [ReactivePlotSource.FromDateTimeLive(new PlotSeriesKey("Temperature", 0), temperature)];

    public IReadOnlyList<IReactivePlotSource> Sources { get; }
}
```

A series is known by its name and axis. Later updates with the same name and axis go to the same series.

| Factory | Data | New data | X values |
| --- | --- | --- | --- |
| `FromLive` | Numbered points | Added | Numbers |
| `FromDateTimeLive` | Timed points | Added | Dates and times |
| `FromSignalTicks` | Values with .NET ticks | Added | Ticks |
| `FromSignalPoints` | Values with X positions | Added | Numbers |
| `FromDataLoggerPoints` | Values only | Added | Count |
| `FromStreamerPoints` | Values in a scrolling window | Added | Numbers |
| `FromScatterPoints` | X and Y points | Replaces | Numbers |
| `FromSignalXyPoints`, `FromSignalXySnapshot` | X and Y points in X order | Replaces | Numbers |
| `FromStatic` | A fixed `PlotSeriesData` | Drawn once | Any |
| `FromHistoric` | A long `PlotSeriesData`, thinned to a point count | Drawn once | Any |
| `FromUpdates` | Your own `ReactivePlotUpdate` stream | As each update says | Any |

`FromStatic` and `FromHistoric` can draw a line, step line, area, bars, stems or points. Pass a `PlotType`.

The factories that take points use `PlotSeriesPoints(Name, X, Y, Axis)`. `X` is the horizontal values and `Y` is the vertical values.
`FromDataLoggerPoints` takes `CappedSeriesValues(Name, Values, Axis, MaximumPoints)`.

```csharp
var speed = ReactivePlotSource.FromSignalPoints(
    readings.Select(static r => new PlotSeriesPoints("Speed", r.Seconds, r.Speeds, 0)));
```

Some points are handled in a special way:

- A signal series only moves forward. It skips points at or before its newest time.
- A tick value that is not a time leaves a gap.
- A color is a name, `#RRGGBB` or `#RRGGBBAA`. Other text is drawn gray.

## Show history

`PlotSeriesData` holds a fixed set of points.
`FromHistoric` thins a long series before it is drawn, and keeps its shape and its first and last points:

```csharp
var history = PlotSeriesData.DateTime("Ten-year trend", 0, timestamps, values);
var source = ReactivePlotSource.FromHistoric(history, targetPointCount: 2_000, PlotType.Line);
```

The timestamps can be `DateTimeOffset` or `DateTime` values. A chart shows clock times, so it draws each date at its clock
time and never applies a time zone. `TimestampedValue` works the same way.

On .NET 10 and .NET 11 the chart also takes `DateOnly` and `TimeOnly`:

| You want | Use |
| --- | --- |
| A series of days | `PlotSeriesData.DateTime(name, axis, days, values)`. Each day is drawn at midnight on that day. |
| A series of times of day | `PlotSeriesData.TimeOfDay(name, axis, times, values)`. Each time is drawn at the part of one day that has passed. |
| One live value on a day, or at a time on a day | `new TimestampedValue(day, value)`, `new TimestampedValue(day, time, value)` |
| The day or the time of day of a live value | `value.Date`, `value.TimeOfDay` |

Date labels are written in the current culture and its calendar. Some calendars only cover a span of years; for example,
the Um Al Qura calendar that `ar-SA` uses on Windows and macOS covers 1900 to 2077. A date outside that span is written
in the Gregorian calendar of the same culture.

A financial axis marks Gregorian months and years, because that is how the data is dated. A culture whose calendar has
months of its own, such as a Hijri or Persian one, names them in its Gregorian calendar.

If you write your own label formatter, `CrissCross.Plot.DateLabels.Format`
does the same:

```csharp
var ticks = new CrissCross.Plot.TickGenerators.DateTimeAutomatic
{
    LabelFormatter = date => DateLabels.Format(date, "d MMM yyyy"),
};
```

## Add studies

`ReactivePlotStudies` works out a study from any source and returns more sources:

```csharp
var price = ReactivePlotSource.FromStatic(priceData);
List<IReactivePlotSource> sources =
[
    price,
    ReactivePlotStudies.SimpleMovingAverage(price, 20),
    ReactivePlotStudies.ExponentialMovingAverage(price, 12),
    .. ReactivePlotStudies.BollingerBands(price),
];
```

It also has the relative strength index, MACD and Ichimoku.
`TechnicalIndicators` works out the same studies for a fixed `PlotSeriesData`.

## Style a series

```csharp
var style = new ReactivePlotSeriesStyle
{
    Color = "#4FC3F7",
    LineWidth = 2,
    ShowInLegend = true,
};
var source = ReactivePlotSource.FromStatic(history, PlotType.Area, style);
```

Give the whole chart a theme with `LiveChartViewModel.ApplyTheme(ReactivePlotTheme.Dark)`, `ReactivePlotTheme.Light`, or a theme of your own.

## Tune a busy feed

Each update is drawn as it arrives.
For a fast feed, join updates together and limit the points kept:

```csharp
var options = new ReactivePlotBindingOptions
{
    BatchWindow = TimeSpan.FromMilliseconds(16),
    MaxBatchSize = 128,
    MaxVisiblePoints = 10_000,
    OverflowStrategy = ReactivePlotOverflowStrategy.DropOldest,
};
```

A batch is drawn when its window ends, or as soon as it holds `MaxBatchSize` updates.
To use the options for every chart, set `ReactivePlotBindingOptions.Default` at start-up.
[Limits](../limits/README.md) lists every option and its default.

| `OverflowStrategy` | When a series is full |
| --- | --- |
| `DropOldest` | Removes the oldest points. |
| `DropNewest` | Ignores new points. |

A user can pause a series in the settings. A paused series ignores new data until it is resumed.

## Handle errors

Bind the sources yourself to watch the connection:

```csharp
IReactivePlotConnection connection = new ReactivePlotBinder()
    .Bind(chartViewModel, sources, options);
```

- `connection.State` says whether it is connecting, active, completed, faulted or disposed.
- `connection.Errors` gives each error from a source, and each update that was refused.
- `connection.Dispose()` stops the feed and removes its series.

| `ErrorMode` | What a bad update does |
| --- | --- |
| `SurfaceAndStopSeries` | Reports the error and stops. |
| `SurfaceAndContinueWithRetry` | Reports the error and carries on. |
| `IgnoreInvalidUpdates` | Skips the update. |

## Threads

Sources can produce data on any thread. The chart moves it to the UI thread.

- Create charts and their view models on the UI thread.
- Change the chart's lists, such as `SeriesSettings`, on the UI thread. When the chart changes them from another thread, the change appears shortly after.
- `plot.Add`, `plot.Remove`, `plot.Clear`, the `Move` methods and the methods on `plot.Axes` can be called from any thread.

Take the plot's lock yourself in these cases:

- You change the data or style of an item that is already on the plot.
- You change `plot.PlottableList` directly.
- You want several changes to appear in one drawing.

```csharp
using (plot.EnterSync())
{
    // Change items here.
}
```

Never hold the lock across an `await`, or while you wait for another thread.

## Platform notes

- **WPF on .NET Framework:** use `WpfPlot`. `WpfPlotGL` needs .NET 10 or later, because .NET Framework refuses to load the OpenGL package it depends on.
- **MAUI:** the legend is drawn inside the plot. On the desktop charts it is a list with check boxes beside the plot.
- **WinUI:** `WinUiPlot` draws on a `SKXamlCanvas` from `SkiaSharp.Views.WinUI`. The settings editors read and write each setting through typed accessors, not WinUI bindings, so the package stays trim and Native AOT clean. `WinUiPlotViewer.Launch` shows a plot in a window of its own.
- **WPF plot controls:** `WpfPlot` and `WpfPlotGL` implement `IWpfPlot`. To write your own control, derive from `WpfPlotBase`, or implement `IWpfPlot` and use `WpfPlotInput`, `WpfPlotOperations` and `PlotControlOperations`.

`ReactivePlotSeriesSettings` and `ChartObjects` both implement `ISeriesAppearance`, so one panel can edit the color, line width, visibility and pause state of either.

A chart class of your own that implements `IRxObject` can release its resources the way the built-in ones do. Call `DisposalOperations.ReleaseManaged` from your `Dispose(bool)`, then `RxObjectOperations.Dispose`.

## Write your own plot items

`CrissCross.Plot.Core` draws every chart. Built-in items do not derive from one another. Each one implements an interface, and you can do the same, or derive from one of the public base classes such as `AxisBase`, `XAxisBase`, `AxisSpan`, `PieBase` or `SignalSourceBase`.

When you implement an interface yourself, call these static helpers to get the built-in behaviour:

| Your item | Interface | Helpers |
| --- | --- | --- |
| An axis | `IXAxis` or `IYAxis`, with `IStandardAxis` | `StandardAxisRules`, `AxisDrawing`, `AxisDefaults` |
| An axis span | `IAxisSpan` | `AxisSpans` |
| A pie | `IPie` | `PieRules`, `SquareAxisRules` |
| A signal source | `ISignalSource` with `ISampleRangeSource` | `SignalSources` |
| A price source | `IOHLCSource` | `OHLCSources` |
| A plot style | `IPlotStyle` | `PlotStyleRules` |
| A round chart | `IPolarAxisCircle` | `PolarCircleDefaults` |
| A star axis | `ISpokedStarAxis` | `StarAxisDrawing` |
| A mouse response | The matching response interface | `ResponseRules` |

`PlottableHitTesting` tells you whether a pixel is on a built-in item.

## Examples

The [examples folder](../../src/examples) has a chart app for each framework, with every chart type, live streams, a long history, studies and themes.
