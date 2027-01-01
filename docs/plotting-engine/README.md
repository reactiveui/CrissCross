# Plotting engine

`CrissCross.Plot.Core` draws plots without a UI framework.
The [live chart](../charts/README.md) packages use it, and you can use it alone to write plots to image files, for example on a server.

```bash
dotnet add package CrissCross.Plot.Core
```

## Draw a plot to a file

```csharp
using CrissCross.Plot;

Plot plot = new();
_ = plot.Add.Signal(Generate.Sin(1_000));
plot.Title("Sine wave");
plot.XLabel("Sample");
plot.YLabel("Value");
_ = plot.SavePng("sine.png", 800, 400);
```

`plot.Add` has a method for each kind of item, such as `Scatter`, `Bars`, `Pie`, `Heatmap` and `Candlestick`.

## Data in rows and columns

Heatmaps, contour lines, radar plots, images and grid statistics take a `RectangularGrid<T>`.
Pass rows of equal length to copy values in, or a row and column count for an empty grid.
Read and write a cell with `[row, column]`.

```csharp
var values = new RectangularGrid<double>([[1.0, 2.0], [3.0, 4.0]]);
_ = plot.Add.Heatmap(values);
```

- An image grid holds `byte` for gray pixels or `Color` for colored ones.
- `SetContourLineLevels` sets the contour levels. Pass `null` to work them out from the data, or an empty list for none.
- Triangles and contour lines need points that do not all lie on one line. Otherwise they throw `ArgumentException`.

## Dates

`Generate` makes sample data. Its date methods, such as `ConsecutiveDays` and `ConsecutiveHours`, return `DateTimeOffset` values.

`FinancialTickGenerator` labels a price axis. It labels days, months or years to suit the dates in view, and leaves out labels that would overlap.

### Dates without a time, and times without a date

On .NET 10 and .NET 11 the engine also takes `DateOnly` and `TimeOnly`. The .NET Framework builds do not have these types, so they do not have these members.

A `DateOnly` is drawn at midnight on that day. A `TimeOnly` is the part of a day that has passed, from 0 to just under 1.

For a day from 30 December 1899 on, the position of a date plus the position of a time is the position of the matching `DateTime`. Earlier days have negative positions that count the other way, so take the position of the two together: `NumericConversion.ToNumber(day.ToDateTimeOffset(time))`.

```csharp
DateOnly[] days = Generate.ConsecutiveDays(30, new DateOnly(2026, 1, 1));
double[] prices = Generate.RandomWalk(30);

var plot = new Plot();
plot.Add.Scatter(days, prices);
plot.Axes.DateTimeTicksBottom();
```

The types that take a `DateTimeOffset` take a `DateOnly` in the same place, and a `TimeOnly` where a time of day makes sense. They are members of the types themselves:

| You want | Use |
| --- | --- |
| A series of days or of times of day | `plot.Add.Scatter(days, values)`, `plot.Add.Scatter(times, values)`, and any other generic series |
| A financial axis or its tick generator | `new FinancialTimeAxis(days)`, `new FinancialTickGenerator(days)` |
| Manual date ticks | `new DateTimeManual(days, labels)`, `ticks.AddMajor(day, label)`, `ticks.AddMinor(day)` |
| A price bar | `bar.WithDate(day)`, `Generate.RandomOHLC(day)`, `Generate.RandomOHLCs(count, day)` |
| A point on a streaming plot | `streamer.Add(day, value)`, `streamer.Add(time, value)` |
| Positions on a date axis | `axis.ConvertToCoordinateSpace(days)` |
| Sample data | `Generate.ConsecutiveDays(count, day)`, `Generate.ConsecutiveWeekdays(count, day)`, `Generate.ConsecutiveTimes(count, time, step)`, `Generate.ConsecutiveHours(count, time)`, `ConsecutiveMinutes`, `ConsecutiveSeconds` |

To move between the types yourself:

| You have | Use |
| --- | --- |
| A `DateOnly` or `TimeOnly` and need its axis position | `NumericConversion.ToNumber(value)` |
| An axis position and need the day or the time of day | `NumericConversion.ToDateOnly(position)`, `NumericConversion.ToTimeOnly(position)` |
| `DateOnly` values where only `DateTimeOffset` values are taken | `days.ToDateTimeOffsets()`, or `day.ToDateTimeOffset(time)` for one value |
| `DateTimeOffset` values and need the days or the times of day | `dates.ToDateOnlys()`, `dates.ToTimeOnlys()` |

Generic series also take `Half`, `Int128` and `UInt128` values on these targets.

## Trimming and Native AOT

The engine works with trimming and Native AOT on .NET 10 and .NET 11.
`Palette.GetPalettes()` and `Colormap.GetColormaps()` list the built-in types without reflection.

`NumericConversion` does not use reflection for `double`, `float`, `int`, `byte` and `decimal`.
For any other number type, call `AddValues`, `SubtractValues`, `MultiplyValues` and `IsLessThanOrEqual`. The `Create...Function` methods need reflection and give a warning.

[Trimming and Native AOT](../aot/README.md) covers the rest of CrissCross.

## Limits

The engine refuses sizes that would use too much memory, such as a histogram with too many bins.
[Plot limits](../limits/README.md#plot-limits) lists them and how to change them.
