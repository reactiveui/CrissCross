# Upgrade from version 6 to 7

This guide takes an app from CrissCross 6.1.0 to version 7. It is written for the person doing the upgrade: find what you see, and it tells you what to write.

Most apps need only a few of these changes. Start with the two tables below, then read the sections for the packages your app uses.

## How to upgrade

1. Update every CrissCross package in the app to the same version. CrissCross 7 uses ReactiveUI 29, so also update the ReactiveUI packages that your app lists itself. The [ReactiveUI 29 release notes](https://github.com/reactiveui/ReactiveUI/releases/tag/29.0.0) list what changed there.
2. Build. Look up each error in [Fix your build](#fix-your-build).
3. Read [Check these even if the build passes](#check-these-even-if-the-build-passes). The compiler does not point at these.
4. Run the app and try going back, live charts, saved settings and documents.

## Fix your build

| What the compiler says | What to write | More |
| --- | --- | --- |
| `NU1605`: a ReactiveUI package was downgraded | Update that package to the version in the message. `ReactiveUI.SourceGenerators` must be 8.0.0 or later | [How to upgrade](#how-to-upgrade) |
| `RXUIBIND024`: several views for one view model share a contract | Keep one view as the default. Put `[ViewContract("name")]` on the others, or `[ExcludeFromViewRegistration]` on a view that you create yourself | [How to upgrade](#how-to-upgrade) |
| The namespace `CrissCross.MAUI` does not exist | `CrissCross.Maui`, with small letters | [MAUI apps](#maui-apps) |
| It cannot convert a CrissCross control, window or view model to a CrissCross base type, such as `CommandButton` to `Button` or a chart view model to `RxObject` | Use the interface in the table for that package, or the framework's own type | [Why](#1-crisscross-types-no-longer-derive-from-each-other) |
| It cannot convert a tuple, or a type has no `Item1` | Write `new(...)` where you wrote `(...)`, and use the named type | [Why](#2-tuples-are-named-types) |
| `QuaternaryList<T>` cannot be converted | `ReactiveList<T>` | [Live charts](#lists-are-reactivelistt) |
| It cannot convert `DateTimeOffset` to `DateTime` | Add `.DateTime` to one value, or `.ToDateTimes()` to a list | [Dates](#dates) |
| No parameter is named `xMin`, `yAxis` or similar | The names are now `minimumX`, `verticalAxis` and so on | [Parameter names](#parameter-names-changed) |
| A call that skips an optional argument has no matching overload | Pass every value up to the one you want | [Overloads](#optional-parameters-are-now-overloads) |
| A call such as `AutoScale(null)` is ambiguous | Give the argument a type: `AutoScale(default(bool?))` | [Overloads](#optional-parameters-are-now-overloads) |
| A property such as `pixel.X` cannot be assigned | `pixel = pixel with { X = 5 }` | [Values](#values-that-cannot-be-changed-in-place) |
| A list such as `boxPlot.Boxes` has no `Add` | Call the method on its owner: `boxPlot.AddBox(box)` | [Collections](#collections-are-read-only) |
| `plot.Sync` does not exist | `using (plot.EnterSync()) { ... }` | [Locking](#locking-sample-data-and-the-mock-control) |
| `Property(x => x.Width)` on the WPF settings tracker does not compile | `Property("x.Width", x => x.Width, (x, value) => x.Width = value)` | [Saved settings](#saved-settings) |

## Check these even if the build passes

| What you may see | What to do | More |
| --- | --- | --- |
| A signal or streamer chart draws with its axes swapped | Swap the two lists: horizontal values come first now | [Chart data](#chart-data-uses-named-types) |
| A WPF or WinUI navigation view throws `InvalidOperationException` for a page | Register the page: `PageRegistrations.Register(context => new MyPage(context))` | [WPF controls](#wpf-controls), [WinUI controls](#winui-controls) |
| Saved window sizes and settings are not restored | Give each property the name that version 6 saved it under | [Saved settings](#saved-settings) |
| A style no longer applies to a control | Target the control itself, not the CrissCross type it used to derive from | [Why](#1-crisscross-types-no-longer-derive-from-each-other) |
| Going back stops after 100 pages | Set `MaximumHistoryDepth` | [Navigation](#navigation) |
| A date picker starts empty | Set `SelectedDate` | [Defaults](#defaults-that-now-match-across-frameworks) |
| A large document, picture or chart is refused | Raise the limit once at start-up | [New limits](#new-limits) |

Each package section below has two parts. **Change your code** lists what no longer compiles. **Behaves differently** lists what compiles but acts in a new way.

| Your app uses | Read |
| --- | --- |
| Any MAUI package | [MAUI apps](#maui-apps) |
| Navigation hosts and view models | [Navigation](#navigation) |
| `LiveChart` and the chart packages | [Live charts](#live-charts) |
| `Plot`, plottables, axes | [Plotting engine](#plotting-engine) |
| `CrissCross.WPF.UI` | [WPF and WinUI controls](#wpf-and-winui-controls), then [WPF controls](#wpf-controls) |
| `CrissCross.WinUI.UI` | [WPF and WinUI controls](#wpf-and-winui-controls), then [WinUI controls](#winui-controls) |
| `CrissCross.Avalonia.UI` | [Avalonia controls](#avalonia-controls) |
| `CrissCross.Maui.UI` | [MAUI controls](#maui-controls) |

## Four changes behind most errors

These four changes run through every package. Knowing them makes the tables that follow quick to read.

### 1. CrissCross types no longer derive from each other

In version 6 many CrissCross classes derived from another CrissCross class. `CommandButton` was a CrissCross `Button`, a `GelButton` was a `CommonButtonBase`, a chart view model was an `RxObject`.
In version 7 each class derives straight from the framework type, and shares its members through an interface.

What this means for you:

- **Code that uses a control as itself does not change.** Members keep their names.
- **Casts and parameter types change.** Where your code treats one CrissCross type as another, name the interface or the framework type. The tables in each section give the pair.

  ```csharp
  // Before
  void Highlight(CrissCross.WPF.UI.Controls.Button button) { ... }
  Highlight(commandButton);

  // After
  void Highlight(System.Windows.Controls.Button button) { ... }
  Highlight(commandButton);
  ```

- **Styles change.** A style that targets a CrissCross base type no longer applies to the types that used to derive from it. Target the control itself.
- **You can still derive.** The base classes that you could derive from remain, except where a table says a class is sealed.

The generic WPF roots are unchanged: `NavigationWindow<TViewModel>`, `ModernWindow<TViewModel>`, `FluentNavigationWindow<TViewModel>` and `NavigationUserControl<TViewModel>` still derive from their non-generic class, so your XAML keeps working.

### 2. Tuples are named types

Every tuple in the public API is now a named type, such as `PlotSeriesPoints` or `NamedColor`.
The value names stay the same, so `tick.Index` and `var (index, label) = tick` still compile. Change code that makes a tuple, names the tuple type, or reads `Item1`:

```csharp
// Before
plot.Add.FillY([(1, 5, 0), (2, 6, 1)]);
List<(string Name, Color Value)> colors = Colors.GetNamedColors();

// After
plot.Add.FillY([new(1, 5, 0), new(2, 6, 1)]);
List<NamedColor> colors = Colors.GetNamedColors();
```

### 3. You name things that version 6 looked up for you

Version 6 searched your types while the app ran: it found a page's constructor, read saved properties from an expression, and worked out how to save your own types.
Version 7 does not search, so that it works in trimmed and Native AOT apps. You tell it instead:

- **Pages.** Register each page of a navigation view with `PageRegistrations.Register`.
- **Saved settings.** Give each saved property a name, a way to read it and a way to write it.
- **Your own saved types.** Pass them to `AllowType` on the settings store.

Each section says where. See [Trimming and Native AOT](../aot/README.md).

### 4. Dates are `DateTimeOffset`

The plotting engine and the chart packages use `DateTimeOffset`. A chart still shows the clock time of each value, so it draws where it did, and most code that passes a `DateTime` compiles unchanged. See [Dates](#dates).

## MAUI apps

### Change your code

The namespace is `CrissCross.Maui`, with small letters.

| Before | After |
| --- | --- |
| `CrissCross.MAUI` | `CrissCross.Maui` |
| `CrissCross.Reactive.MAUI` | `CrissCross.Reactive.Maui` |

Change it in `using` directives, in XAML `clr-namespace` values, and in package references.
NuGet ignores the case of a package name, so a reference with the old spelling still restores.

## Navigation

### Change your code

| Package | Before | After |
| --- | --- | --- |
| Core | `ViewModelNavigatingEventArgs` as `ViewModelNavigationEventArgs` or `ViewModelNavigationBaseEventArgs` | `IViewModelNavigatingEventArgs`, `IViewModelNavigationEventArgs` or `IViewModelNavigationBaseEventArgs` |
| Core | `ViewModelNavigationEventArgs` as `ViewModelNavigationBaseEventArgs` | `IViewModelNavigationEventArgs` or `IViewModelNavigationBaseEventArgs` |
| Core | `items.ToListOfObservables(x => x.Title)`, with an expression | `items.ToListOfObservables(x => x.WhenAnyValue(y => y.Title))`, with a method that returns an observable |
| WPF | A hosting helper with `where TWindow : NavigationWindow` | `where TWindow : Window, INavigationHostWindow`. Your window is registered as `INavigationHostWindow`, so ask your services for that. Both `NavigationWindow` and `NavigationWindow<TViewModel>` meet it. |
| Avalonia | `NavigationWindow<TViewModel>` as `NavigationWindow` | `INavigationHostWindow`, or `Avalonia.Controls.Window`. A style that targets `NavigationWindow` no longer applies to it. |
| Avalonia | `NavigationUserControl<TViewModel>` as `NavigationUserControl` | `INavigationHostControl`, or `Avalonia.Controls.UserControl` |
| Avalonia | `ViewModelRoutedViewHost` as `ReactiveTransitioningContentControl` | `Avalonia.Controls.ContentControl`. A style that targets `ReactiveTransitioningContentControl` no longer applies to the host: name `ViewModelRoutedViewHost`. |
| WinForms | `NavigationForm<TViewModel>` as `NavigationForm` | `INavigationHostForm`, or `System.Windows.Forms.Form` |
| MAUI | `[DisableAnimation]`, from CrissCross or ReactiveUI, on a page | Implement `INavigationAnimationPreference` on the page and return false from `AnimatesNavigation`. |

### Behaves differently

| API | What happens |
| --- | --- |
| `ViewModelRoutedViewHost`, MAUI `NavigationShell` | A host keeps its newest 100 history entries and releases older views. Set `MaximumHistoryDepth` if users go back further. See [History limit](../navigation/README.md#history-limit). |
| `ViewModelRoutedViewHostMixins`, `NavigationExtensions` | The methods throw `ArgumentNullException` for null as soon as you call them. |
| `CanNavigateBack`, `WhenSetup` | They follow only their own host, and do not repeat a value. |
| `WhenNavigatedTo`, `WhenNavigatedFrom`, `WhenNavigating` | A handler belongs to its view and does not keep it in memory. Keep a reference to a view that you still need. |
| WPF `NavigationWindow` | A template with no `NavigationFrame` part no longer throws. The window opens with `NavigationFrame` set to null, and `CanNavigateBack` reports false. |
| `IViewModelRoutedViewHost.Refresh`, WPF and WinForms | A call from another thread returns at once, and the refresh runs on the host's thread. |
| `ViewModelRoutedViewHost.HostName`, WPF | A name that WPF cannot use as an element name, such as `main-host`, leaves `Name` empty. Find the host by `HostName`. |
| `NavigationShell.Name`, MAUI | A new name moves the shell to that name. A blank name removes it from the registry. |

## Live charts

### Change your code

#### Lists are `ReactiveList<T>`

The lists of a live chart keep their order, so their type is `ReactiveList<T>` in place of `QuaternaryList<T>`. Code that uses `var` does not change.

| Type | Members |
| --- | --- |
| `LiveChart` | `ControlMenu` |
| `LiveChartViewModel` | `Axes`, `AxisLinesUI`, `ChartObjectsCollection`, `ControlMenu`, `CrosshairCollection`, `LabelCollection`, `PlotLinesCollectionUI`, `SeriesSettings` |
| `RightPropertiesViewModel` | `LineColors`, `Visibilities` |

```csharp
// Before
QuaternaryList<ReactivePlotSeriesSettings> settings = viewModel.SeriesSettings;

// After
ReactiveList<ReactivePlotSeriesSettings> settings = viewModel.SeriesSettings;
```

On .NET Framework, `LiveChartViewModel.Axes` holds `IYAxis` in place of `IAxis`.

`LiveChartViewModel.Axes` and `LiveChartViewModel.YAxisList` can no longer be assigned in WPF, as in the other UI frameworks. Change the list that the view model gives you:

```csharp
// Before
viewModel.YAxisList = myAxes;

// After
viewModel.YAxisList.Clear();
viewModel.YAxisList.AddRange(myAxes);
```

#### Chart data uses named types

| Data | Tuple before | Type after |
| --- | --- | --- |
| One set of points for a series | `(string? Name, IList<double>? X, IList<double> Y, int Axis)`, `(Name, Y, X, Axis)` or `(Name, Value, DateTime, Axis)` | `PlotSeriesPoints(Name, X, Y, Axis)` |
| Data logger values | `(string? Name, IList<double>? Value, int Axis, int NMaxPoints)` | `CappedSeriesValues(Name, Values, Axis, MaximumPoints)` |
| `FromDateTimeLive` items | `(DateTime Timestamp, double Value)` | `TimestampedValue(Timestamp, Value)` |
| `Observables` items | `(string Name, double Value)` | `PlotNamedValue(Name, Value)` |
| Axis line updates | `(string? Name, double? Position)` | `AxisLinePosition(Name, Position)` |
| Crosshair target | `(string? Name, int Axis)` | `CrosshairTarget(Name, Axis)` |
| `YAxisName`, `YAxesSetup` | `(IList<string> YNames, IList<string> HexColors)` | `YAxisLabels(YNames, HexColors)` |
| `LabelCollection` items | `(Marker marker, Text text)` | `PlotLabel(Marker, Text)` |

**Check the order of your lists.** In `PlotSeriesPoints`, `X` is always the horizontal values and `Y` is always the vertical values.
Version 6 put the vertical values first for signal, streamer, SignalXY and time stamped signal data, so swap the two lists when you move them:

```csharp
// Before: values first
chart.SignalWithPoints = ("Speed", speeds, seconds, 0);
chart.DataWithTimeStamp = ("Speed", speeds, times, 0);

// After: horizontal values first
chart.SignalWithPoints = new("Speed", seconds, speeds, 0);
chart.DataWithTimeStamp = new("Speed", times, speeds, 0);
```

Scatter data keeps its order. The compiler cannot tell the two lists apart, so check each place.

#### Chart classes

| Before | After |
| --- | --- |
| `LiveChartViewModel`, `RightPropertiesViewModel`, `ReactivePlotSeriesSettings`, `ChartObjects`, `AxisLinesUI`, `Crosshair_UI`, `DataLoggerUI`, `ScatterUI`, `SignalUI`, `SignalXY_UI` or `StreamerUI` as `RxObject` | `IRxObject`, or `ReactiveObject`. Their members do not change. Overrides of `Dispose(bool)` do not change. |
| `WpfPlot` or `WpfPlotGL` as `WpfPlotBase` | `IWpfPlot`, or `System.Windows.Controls.Control`. A style that targets `WpfPlotBase` no longer applies to them. `WpfPlotBase` remains for your own controls. |
| `new WpfPlotMenu(WpfPlotBase)` | `new WpfPlotMenu(IWpfPlot)`. Passing any CrissCross plot control or a `WpfPlotBase` still compiles. |
| `AxisLinesUI.AxisLine` as `AxisLine` | `IAxisLine` |
| `RightPropertiesViewModel.SaveConfiguration` stays usable after the view model is disposed | Disposing the view model disposes the command. Do not run it afterwards. |

#### Chart dates

`PlotSeriesData.DateTime` takes `DateTimeOffset` values and still takes `DateTime` values, and `TimestampedValue.Timestamp` is a `DateTimeOffset`. Both draw each date at its clock time, so a `DateTime` lands where it did before. An untyped `[]` or `null`, and a collection such as `[time]` of `DateTime` values, use the `DateTime` form, as they did before.

### Behaves differently

| API | What happens |
| --- | --- |
| `ReactivePlotSeriesSettings.IsPaused` | A paused series ignores new data until it is resumed. |
| `NumberPointsPlotted`, `UseFixedNumberOfPoints` | The limit counts every point of a series, including points sent before you set it. A series that you add later takes the same values. |
| `IReactivePlotSource` | A tick value that is not a time leaves a gap. The series carries on. |
| `LiveChartViewModel` lists | A change that the chart makes from another thread appears a moment later, on the UI thread. |
| WPF and Avalonia `LiveChart` on a date axis | Where the axis is scrolled past the dates that .NET can show, the pointer shows no coordinates, Ctrl and click adds no marker, and an upright crosshair line does not move. Version 6 converted the position to a date there, which .NET refuses. |
| `WpfPlot`, `WpfPlotGL` | The plot is exactly as large as the control. It was laid out 2 pixels too wide and too tall, so images compared pixel by pixel change. |
| `WpfPlotMenu`, `AvaPlotMenu`, `MauiPlotMenu` | Copying a plot that was never drawn does nothing. Saving one gives the message "Image save failed: the plot has not been drawn yet". |
| `MauiPlotMenu` | A file name that Windows cannot use is refused on every platform. |
| MAUI `LiveChart` settings, `RightPropertiesView` | Numbers are shown and read in the current culture, as in the Avalonia charts, not the invariant culture. A comma-decimal user types `2,5`. |
| Financial chart axis labels | Month and year labels name Gregorian months. Under a culture with a Hijri or Persian calendar, such as `ar-SA` on Windows or `fa-IR`, they are written in that culture's Gregorian calendar, not the Hijri or Persian one. |

## Plotting engine

### Change your code

#### Removed members

| Before | After |
| --- | --- |
| `Testing.MD5Hasher` | `System.Security.Cryptography.MD5` |
| `UsePixelOverlap` on `SignalXYSourceDoubleArray`, `SignalXYSourceGenericArray` and `SignalXYSourceGenericList` | Remove it. It was always false. |
| `SignalConst<T>` and `Label`, which only raised errors | Remove them. |
| Members that version 6 marked obsolete | Use the replacement their message named. The most common ones are `Label` on plottables (use `LegendText` or `LabelStyle`), the style shortcuts on `Text` (use `LabelStyle`), `PlotStyler` (use `Plot.SetStyle`) and the older `Drawing.DrawPath` forms. |

#### Named types in place of tuples

| Member | Tuple before | Type after |
| --- | --- | --- |
| `PlottableAdder.FillY` and `FillY.SetDataSource` | `(double X, double Top, double Bottom)` | `FillYPoint` |
| `Colors.GetNamedColors` | `(string Name, Color Value)` | `NamedColor` |
| `RenderDetails.TimedActions` and the `RenderDetails` constructor | `(string ActionName, TimeSpan Duration)` | `TimedAction` |
| `IFinancialTickGenerator.GetTicks` and the built-in generators | `(int Index, string Label)` | `FinancialTick` |

```csharp
// Before
plot.Add.FillY(readings, r => (r.Time, r.High, r.Low));

// After
plot.Add.FillY(readings, r => new(r.Time, r.High, r.Low));
```

In your own `IFinancialTickGenerator`, return `List<FinancialTick>` and add each tick with `ticks.Add(new(index, label))`.

The other tuples in the engine are named types too: `AnnotationPair`, `NamedRange`, `NamedEdgeValues`, `IndexedOhlc`, `CellIndex`, `IsoLinePosition`, `HslColor`, `TallestText`, `WidestText`, `TextLineMetrics` and `TriangularTick`. `var (x, y) = coordinates` still compiles.

#### Base classes are now interfaces

The built-in axes, lines, spans and sources no longer derive from the public base classes. The base classes are still there for your own types. Change code that casts a built-in object to a base class:

| Cast to before | Cast to now |
| --- | --- |
| `AxisBase`, `XAxisBase`, `YAxisBase` | `IStandardAxis`, `IXAxis`, `IYAxis` |
| `AxisLine` | `IAxisLine` |
| `AxisSpan` | `IAxisSpan` |
| `PieBase` | `IPie` |
| `OHLCSourceBase` | `IOHLCSource` |
| `PlotStyle` | `IPlotStyle` |
| `PolarAxisCircle` | `IPolarAxisCircle` |

`PlotFigure` is sealed, so classes can no longer derive from it.

#### Optional parameters are now overloads

A call that names a later argument and skips an earlier one no longer compiles. Pass every value up to the one you want:

```csharp
// Before
plot.Axes.SetLimits(right: 10, bottom: 0, top: 5);
double[] wave = Generate.Sin(100, offset: 2);

// After
plot.Axes.SetLimits(null, 10, 0, 5);
double[] wave = Generate.Sin(100, 1, 2);
```

A call such as `plot.Axes.AutoScale(null)` can now match more than one overload. Give the argument a type: `AutoScale(default(bool?))`.

#### Parameter names changed

Parameter names no longer start with a short prefix. Positional calls work as before. Change calls that name these arguments:

| Old name | New name |
| --- | --- |
| `xAxis`, `yAxis` | `horizontalAxis`, `verticalAxis` |
| `xCenter`, `yCenter`, `xOffset`, `yOffset` | `centerX`, `centerY`, `offsetX`, `offsetY` |
| `xMin`, `xMax`, `yMin`, `yMax` | `minimumX`, `maximumX`, `minimumY`, `maximumY` |
| `xMult`, `yMult` | `multiplierX`, `multiplierY` |
| `xPixel`, `yPixel`, `dX`, `dY` | `pixelX`, `pixelY`, `deltaX`, `deltaY` |

Other names that began with `x`, `y` or `sd` changed in the same way, for example `yRange` to `rangeY` and `sdColor` to `standardDeviationColor`. `ISignalSource.GetIndex` and `GetPixelColumn` rename parameters to `visibleDataOnly` and `pixelIndex`.

#### Values that cannot be changed in place

| Before | After |
| --- | --- |
| `pixel.X = 5` and other writes to `Angle`, `Coordinates`, `Coordinates3d`, `CoordinateRect`, `CoordinateSize`, `OHLC`, `Pixel`, `PixelPadding`, `PolarCoordinates`, `RootedCoordinateVector` or `RootedPixelVector` | These structs cannot be changed after they are made. Write `pixel = pixel with { X = 5 }`. |
| `padding.Expand(5)`, `padding.Contract(5)` on `PixelPadding` | `padding = padding.Expanded(5)`, `padding = padding.Contracted(5)` |
| `axis.Range` as a `CoordinateRangeMutable` | A `CoordinateRange` that you set: `axis.Range = axis.Range.Panned(d)`. Use `Including`, `ZoomedByFraction`, `ZoomedOut`, `ZoomedByMouse` or `PannedByMouse`, or set `axis.Min` and `axis.Max`. A mirrored axis takes no range of its own. |
| `axis.Range.Min` and `axis.Range.Max` on an inverted axis | `Range.Value1` and `Range.Value2`, or `axis.Min` and `axis.Max`. `Range.Min` is now the smaller end and `Range.Max` the larger one. |
| `ExpandingAxisLimits` as a class you change | A struct: `limits = limits.Including(x, y)`, `limits.WithX(left, right)`, `limits.WithY(bottom, top)`. Start from `new ExpandingAxisLimits()`, not `default`. |
| `Vertex` as a class | A `readonly record struct`. `null` checks on a vertex no longer compile. |
| `BitmapHeader` public fields | Read-only properties with the same names |

#### Collections are read-only

| Version 6 | Version 7 |
| --- | --- |
| `source.Xs = xs; source.Ys = ys;` on `SignalXYSourceGenericArray` | `source.SetData(xs, ys)` |
| `tree.SourceArray = values` | `tree.SetSourceArray(values)` |
| `boxPlot.Boxes.Add(box)` | `boxPlot.AddBox(box)`, `AddBoxes`, `ClearBoxes` |
| `isoLines.ManualPositions.Add(position)` | `isoLines.AddManualPosition(position)`, `ClearManualPositions` |
| `processor.UserActionResponses.Add(response)`, `RemoveAll`, `Clear` | `processor.AddResponse(response)`, `RemoveResponses(match)`, `ClearResponses()` |
| `processor.RemoveAll<T>()` on `UserInputProcessor` | `processor.RemoveResponses(static x => x is T)` |
| `plot.RenderManager.Remove<T>()` | `plot.RenderManager.RenderActions.RemoveAll(static x => x is T)` |
| `plot.GetPlottables()`, `plot.GetPlottables<T>()` | `plot.PlottableList`, `plot.PlottableList.OfType<T>()` |
| `plot.Remove<T>()`, `plot.Clear<T>()` | `plot.Remove<T>(static _ => true)` |
| `Colors.Category10`, `Category20`, `ColorblindFriendly`, `ColorblindFriendlyDark` and `SampleData.FirstHundredPrimes` as arrays | Read-only lists. Use `Count` in place of `Length`, and copy with `[.. Colors.Category10]` when you need an array. |
| Arrays on `Gradient`, `RadialGaugePlot`, `HistogramBars`, `CoordinatePath`, `PixelPath`, the moving average, the Bollinger bands and `RenderDetails` | Read-only lists and dictionaries. Set a whole list to change it. Copy with `[.. values]` when you need an array. |

The arrays you give to a data source are used as they are, so changes to their values still show.

#### Renamed and reshaped members

| Before | After |
| --- | --- |
| `GetNearest(location, renderInfo, maxDistance = 15)` on your own `IScatterSource`, `ISignalXYSource` or `IVectorFieldSource` | The interface member has no default. Your implementation takes all three arguments. A call with two arguments still compiles against the interfaces. |
| `ITimeUnit.Next(date)` | `ITimeUnit.Next(date, 1)` |
| `unknown.device`, `unknown.description` | `unknown.Device`, `unknown.Description` |
| `mouseButton.name` | `mouseButton.Name` |
| `vertex.i`, `vertex.j` | `vertex.I`, `vertex.J` |
| `plot.Axes.GetXAxes()`, `GetYAxes()` | `ListXAxes()`, `ListYAxes()` |
| `DataLoggerSource.GetRangeX()` | `CalculateRangeX()` |
| `axis.GetRange()` on `IAxis`, `IXAxis` or `IYAxis` | `axis.ToRange()` |
| `ArrowShape.GetShape()`, `MarkerShape.GetMarker()` | `CreateShape()`, `CreateMarker()` |
| `Location.GetPixel()`, `GetCoordinates()` | `ToPixel()`, `ToCoordinates()` |
| `UnScaleCoordinate(pixel, info, factorX, offsetX, factorY, offsetY, xAxis, yAxis)` | `UnScaleCoordinate(pixel, info, new(factorX, offsetX, factorY, offsetY), xAxis, yAxis)` |
| `Drawing.DrawLine(canvas, paint, pt1, pt2, color, width, antiAlias, pattern)` | `Drawing.DrawLine(canvas, paint, new(pt1, pt2), color, width, antiAlias, pattern)` |
| `AnnularEllipticalSector(center, outerX, outerY, innerX, innerY, ...)` | `AnnularEllipticalSector(center, new(outerX, outerY), new(innerX, innerY), ...)` |
| `savedImage.ConsoleWritePath()` | `Console.WriteLine(savedImage.Path)` |
| `BinarySearch<T, TList>` and `GetClosestIndex<TValue, TList>` on `DataSourceUtilities` | They are on `DataSourceExtensions`. Calls on the list itself still compile. |
| `GetRenderIndexRange`, `IsAscending` and `BinarySearch` called through `DataSourceUtilities` | Call them on the value, or through `DataSourceExtensions` |
| `values.DoubleToGeneric<T>()` and `values.ToGenericArray<T>()` on `double[]` | `values.ConvertTo(destination)`, with a `T[]` of at least the same length |
| `NumericConversion.DoubleToGeneric<T>(value)` | `NumericConversion.DoubleToGeneric(value, out T result)` |
| `var add = NumericConversion.CreateAddFunction<T>()`, and the same for `CreateMultFunction`, `CreateSubtractFunction` and `CreateLessThanOrEqualFunction` | `NumericConversion.CreateAddFunction(out Func<T, T, T> add)` |
| `BinarySearchComparer.GetComparer<T>()` | `Comparer<T>.Default`, or `BinarySearchComparer.Instance` for coordinates and rooted vectors |

#### Locking, sample data and the mock control

| Version 6 | Version 7 |
| --- | --- |
| `lock (plot.Sync) { ... }` | `using (plot.EnterSync()) { ... }` |
| `Monitor.IsEntered(plot.Sync)` | `plot.IsSyncEntered` |
| `new MockPlotControl()` | `MockPlotControl.Create()` |
| A seed passed to `RandomDataGenerator` or `Generate.Random...` gave the data of `System.Random` | A seed gives the same data on every runtime, but not the data version 6 gave. Update any expected values you stored. |

#### Dates

The engine's dates are `DateTimeOffset`. A chart still shows the clock time of each value, so it draws where it did.

These compile unchanged:

- Passing one `DateTime`, for example to `new OHLC(...)`, `DataStreamerXY.Add` or `DateTimeManual.AddMajor`. .NET converts it. The offset is zero for a `Utc` value, and your machine's local offset for a `Local` or `Unspecified` value.
- Passing `DateTime` arrays to `FinancialTimeAxis`, `FinancialTickGenerator`, `DateTimeManual`, `ConvertToCoordinateSpace` on a date tick generator or `DateTimeXAxis`, and `GetTicks` on a financial tick generator.
- Plotting `DateTime` arrays as data.

These need a change:

| Version 6 code | Version 7 |
| --- | --- |
| Reads one date back as a `DateTime`, such as `ohlc.DateTime` | `ohlc.DateTime.DateTime` |
| Keeps dates from the engine in a `DateTime[]`, such as `Generate.ConsecutiveDays(...)` or a finance `DateTimes` | Add `.ToDateTimes()` |
| Passes a `DateTime` array or list where a `DateTimeOffset` one is now asked for | Add `.ToDateTimeOffsets()` |
| Compares an engine date with a `DateTime` | Compare `value.DateTime`. Comparing the two types applies your time zone. |
| Your own `IFinancialTickGenerator`, `IDateTimeTickGenerator` or `ITimeUnit` | Take and return `DateTimeOffset` |
| Passes `null` dates to `FinancialTimeAxis` or `FinancialTickGenerator` | Pass `[]`. `null` now throws `ArgumentNullException`. |

A single `DateTime` within a day of `DateTime.MinValue` or `DateTime.MaxValue` can fail to convert, depending on your time zone. `ToDateTimeOffsets()` never fails.

### Behaves differently

| API | What happens |
| --- | --- |
| `Color` | Text that is not a color becomes gray. A fraction below 0 or above 1 counts as 0 or 1. |
| `AxisManager.AutoScale` | It skips infinite and missing values, and hidden items. A fast signal with a long gap of missing values has finite limits. |
| `SimpleMovingAverage`, `BollingerBands`, `Series.MovingAverage`, `Series.SimpleMovingStandardDeviation` | The results include the first full window, so there is one more of them. |
| `FinancialTickGenerator` | Years are labeled when two or more are in view, and labels that would overlap are left out. |
| `Histogram` | A bin size or count of zero or less throws. |
| `Image` | Data that cannot be read as an image throws. Using an `Image` after disposing it throws `ObjectDisposedException`. |
| `Plot.Render(SKSurface)` | The plot is exactly as large as the surface. It was 2 pixels too wide and too tall, so its layout moves by a pixel. |
| `Multiplot.Render(SKSurface)` | On a scaled canvas, the plots are laid out in the canvas's own units, so they no longer run past its edge. |
| `Delaunator`, `ContourLines`, `TINPlot` | Points that all lie on one line throw `ArgumentException` when you give them. A plot item keeps its old points. |
| `NumericConversion.Create...Function` | A trimmed app gets a build warning, because trimming can remove the operator of your own number type. On .NET 10 or later, call `AddValues`, `SubtractValues`, `MultiplyValues` or `IsLessThanOrEqual`. |
| `RadialGaugePlot` | A full circle is drawn whatever `StartingAngle` is. |
| `ScaleBar` | The gap at the right edge is `EdgePadding.Right`. |
| `HittablePlottableDecorator.IsHit` | It uses the whole radius you pass, so a click can match items further away. |
| `SignalSourceBase.GetIndex(x, false)` | It rounds down, so a position just before the first sample gives -1. |
| `Platform.LaunchWebBrowser` | It opens only `http` and `https` addresses. |
| `LabelStyle.FontName` | Choosing another name discards `Font`, so the name you chose is used instead of a plot-wide default font. Set `Font` after `FontName` to keep your own typeface. |
| `Bar.AxisLimits` | The limits of a bar with a negative value include its base, so autoscaling shows the whole bar. |
| `MaximumBoundary`, `MinimumBoundary` | Limits written high to low, as `GetLimits` gives them for a reversed axis, act like the same limits written low to high. |
| `SmithChartAxis.RealTick` | `LabelText`, `LabelAngle`, `StartAngle` and `SweepAngle` are drawn. They had no effect before. |
| `DataLogger`, `DataStreamer`, `DataStreamerXY` | A hidden one no longer moves the view. Set `IsVisible` to `true` to follow its data again. |
| `SnapToTicksX`, `SnapToTicksY` | A snapped end is a major tick of the drawn axis, and stays one when a change of label width changes the ticks. An axis too short for two ticks may keep the view you asked for. |
| Numeric tick generators | A tick that falls exactly on an end of the range is no longer left out through rounding. |

## WPF and WinUI controls

These changes are the same in `CrissCross.WPF.UI` and `CrissCross.WinUI.UI`. The two sections after this one list what is specific to each.

### Change your code

| Control | No longer a | Use |
| --- | --- | --- |
| `NumberBox`, `PasswordBox` | CrissCross `TextBox` | `ITextInput`, or the framework's `TextBox` |
| Colour pickers and sliders | `PickerControlBase`, `DualPickerControlBase` or `PreviewColorSlider` | `IColorPicker`, `IDualColorPicker` or `IPreviewColorSlider`. The three base classes remain for your own controls. |
| `NavigationModel`, `NotifyableColor`, `ReactiveTreeItem`, `ReactiveTreeViewModel` | `RxObject` | `IRxObject`. Their members do not change. |
| `BrushAnimator` | `Animator` | `IAnimator`. `Animator` is sealed. |
| `ContentDialogButtonEnumToBoolConverter` | `EnumToBoolConverter<ContentDialogButton>` | `IValueConverter`. The converter works as before. |

| Before | After |
| --- | --- |
| `VirtualizingPanelBase` | It is gone. Derive from `VirtualizingWrapPanel`, which now holds its members; the former abstract members are virtual. |
| `(float Hue, float Saturation, float Lightness)` from `ToHsl`, `(float Hue, float Saturation, float Value)` from `ToHsv`, `(int R, int G, int B)` from `FromHslToRgb` and `FromHsvToRgb` | `HslReading`, `HsvReading` and `RgbReading`. The member names do not change and they still deconstruct. Comparing a result with a tuple no longer compiles. |
| A `ListenForMessages` handler received a `Tuple<string, string, MessageBoxButton>` | It receives a `StandardMessageBoxRequest` with `Message`, `Title` and `Buttons`. |

### Saved settings

You now name each property and event that the settings tracker (`Tracker`, `TrackingConfiguration`, `JsonFileStore`) saves:

```csharp
// Before
tracker.Configure(new TrackingRequest<MainWindow>())
    .Property(w => w.Left)
    .Properties(w => new { w.Width, w.Height })
    .PersistOn(w => nameof(w.Closing));

// After
tracker.Configure(new TrackingRequest<MainWindow>())
    .Property("w.Left", w => w.Left, (w, value) => w.Left = value)
    .Property("Width", w => w.Width, (w, value) => w.Width = value)
    .Property("Height", w => w.Height, (w, value) => w.Height = value)
    .PersistOn("Closing", static (w, save) =>
    {
        void OnClosing(object? sender, CancelEventArgs e) => save();
        w.Closing += OnClosing;
        return Scope.Create(() => w.Closing -= OnClosing);
    });
```

`Scope` is in `ReactiveUI.Primitives.Disposables`. Any `IDisposable` that unsubscribes will do, so an app that uses `System.Reactive` can return `Disposable.Create(...)`.

**Keep the saved names**, or the files your users already have are not read:

- `Property(w => w.Left)` saved under the text of the expression, lambda parameter included: `"w.Left"`.
- `Properties(w => new { w.Width })` saved under the property name: `"Width"`.

In WPF, `TrackWindowPlacement()` covers the usual window settings in one call.

| Before | After |
| --- | --- |
| `Property(x => x.Width)`, `Properties(x => new { x.Width, x.Height })` | `Property(name, getter, setter)`, once for each property, as above. On WinUI the old forms still compile, with a warning for trimmed apps. |
| `PersistOn(...)` and `StopTrackingOn(...)` with only an event name, or with an event source | `PersistOn(eventName, subscribe)` and `StopTrackingOn(eventName, subscribe)`. `subscribe` takes the tracked object and the action to run, and returns what unsubscribes. |
| `Trigger(eventName, sourceGetter)` and `SourceGetter` | `Trigger(eventName, subscribe)`, with the same `subscribe`. |
| A `[Trackable]` class that is generic, or that marks an `override` | Its marked properties are no longer saved on their own. Name them with `Property` and `PersistOn`. A class that derives from a `[Trackable]` class still saves what its base type marks. |
| Your type's `[TypeConverter]` converted a stored value | It is not used. Numbers, enums and other `IConvertible` values are converted, and a JSON file store reads the declared type itself. |

These compile as before but behave differently:

| API | What happens |
| --- | --- |
| `JsonFileStore`, types | It reads back only simple values, tracked types, and types you pass to `AllowType`. Call `AllowType` for your own types. |
| `JsonFileStore`, names | A name that leads outside the store's folder throws `ArgumentException`. |
| `JsonFileStore`, large files | A file over 4 MB is not read, and saving one throws `IOException`. Raise `MaximumSettingsFileBytes` if you need more. |
| `Tracker`, `TrackingConfiguration` | When an event asks for a save and the file cannot be written, the error is logged. `PersistAll` throws. |

## WPF controls

### Change your code

#### Use the interface or the WPF type

See [idea 1](#1-crisscross-types-no-longer-derive-from-each-other). A style that targets the CrissCross base type in the middle column no longer applies to the controls on the left: target the control itself.

| Control | No longer a | Use |
| --- | --- | --- |
| `CommandButton`, `AsyncCommandButton`, `DropDownButton`, `HyperlinkButton`, `Anchor`, `SplitButton`, `CalendarDatePicker`, `TitleBarButton` | CrissCross `Button`, `HyperlinkButton` or `CommandButton` | `System.Windows.Controls.Button`, with `IStyledButton` and, for the command buttons, `ICommandStateControl` |
| `BezelButton`, `BezelRepeatButton`, `BezelToggleButton`, `GelButton`, `GelRepeatButton`, `GelToggleButton` | `CommonButtonBase`, `CommonToggleButtonBase` or `CommonRepeatButtonBase` | `ILayeredButton`, or the WPF button type. The three base classes remain for your own buttons. |
| `BBCodeBlock`, `ReactivePage`, `ReactiveTreeView`, `VirtualizingGridView` | CrissCross `TextBlock`, `Page`, `TreeView`, `ListView` | The WPF type of the same name, with `ITypographyText`, `IReactiveTreeSelection` or `IColumnViewList` |
| `DynamicScrollViewer` | `PassiveScrollViewer` | `IScrollSpillControl`, or `ScrollViewer` |
| Colour pickers and sliders | The picker base classes | The pickers are `UserControl`s and the sliders are `Slider`s. |
| `FontIcon`, `SymbolIcon`, `ImageIcon`, `IconSourceElement`, and the two icon sources | `IconElement`, `IconSource`; `SymbolIcon` is no longer a `FontIcon` | `IIconElement` and `IIconSource`, and `IFontIcon` for `SymbolIcon`. Icon properties, parameters and `CreateIconElement` use the interfaces. Derive your own from the base classes or implement the interfaces. |
| `ModernWindow`, `ModernWindow<TViewModel>` | `NavigationWindow` | `System.Windows.Window`, with `IModernWindow` |
| `FluentNavigationWindow`, `FluentNavigationWindow<TViewModel>` | `FluentWindow` | `System.Windows.Window`, with `IFluentWindow` or `IFluentNavigationWindow` |
| `NavigationVMLeft`, `NavigationVMTop` | `NavigationVMBase` | `INavigationList` |
| The specific GIF exceptions | `GifDecoderException` | `catch (Exception e) when (e is IGifDecoderException)` to catch every GIF decoding error |
| `ModernWindow` as a shell | `ReactiveMarbles.Extensions.Hosting.Wpf.IWpfShell` | `ReactiveUI.Hosting.Extensions.Wpf.IWpfShell`, from the `ReactiveUI.Hosting.Extensions` packages |

#### Other changes

| Before | After |
| --- | --- |
| The protected colour channel, hue and gradient constants of `PreviewColorSlider` | Declare the values in your own slider. `ColorChannelScale`, the channel limits, the hue degrees and the gradient offsets are no longer members. |
| `GenerateBackground` of `HslColorSlider`, `HsvColorSlider` and `RgbColorSlider`, and `EnsureColor` of `PickerControlBase`, as protected members | The controls no longer declare them to subclasses. Set `ColorState` or `SelectedColor`; the control redraws itself. |
| `(bool UserChanged, double Value)` and `(bool UserChanged, float Value)` from `NumericPushButton.ValueDoubleObservable` and `ValueSingleObservable`, and in your own `INumberPadButton` | `NumberPadReading<double>` and `NumberPadReading<float>`. `UserChanged` and `Value` keep their names. |
| A navigation view built a page by searching its constructors, filling them from your services or the data context | Register each page with `PageRegistrations.Register(context => new MyPage(context))`, or add the page itself to your services. A page in neither place raises `InvalidOperationException`. |
| `Design.Background` and `Design.Foreground` set any property of that name | They set the brushes of controls, panels, borders, text blocks and text elements. Implement `IDesignBrushTarget` on other types. |
| `AutoSuggestBox.DisplayMemberPath` named one property | It is a binding path, as in other list controls. |
| `ContentDialogService` threw `ArgumentNullException` when no presenter was set | It throws `InvalidOperationException`, as the WinUI controls do. |
| The app bar icons were embedded resources, read by manifest name | They are WPF resources, read with a pack address such as `/CrissCross.WPF.UI;component/Controls/AppBarButton/Assets/svg/run.svg`. |
| `POINT`, `POINTL`, `SIZE`, `RECT` and `RECTL` in `CrissCross.WPF.UI.Interop.WinDef` | Declare the structures you need in your own code. |
| The named argument `hWnd:` on `UnsafeNativeMethods.RemoveWindowCaption`, `ExtendClientAreaIntoTitleBar` and `IsValidWindow` | `windowHandle:`. Calls without a named argument do not change. |
| `DefaultColorPickerStyle.xaml` | The dictionary is gone. It named a file that was not there, so it could not be loaded. Remove any `ResourceDictionary` that points at it. |

### Behaves differently

| API | What happens |
| --- | --- |
| `BBCodeBlock` | It loads pictures from the web only when `AllowRemoteImages` is true. The closing tag of a tag that is nested too deep no longer closes an outer tag. `[/*]` is not drawn. |
| `NavigationView` | A blank search does nothing, where it went to the first page, and a label equal to the query now wins over a partial match, as in the WinUI controls. |
| `NavigationView` | `MenuItems` and `FooterMenuItems` return the collections that the template shows. The first page opened from a view model selects its menu item. A page that could not be made is not kept, so the next visit tries again. |
| `NavigationView.IsPaneVisible`, `CompactPaneLength`, `CardExpander.ContentPadding` | A control made in code starts with `true`, 40 and `14,16,14,16`, as the other frameworks do. Before, the values were `false`, 0 and no padding. |
| `NavigationViewItem` | The default `TargetPageTag` is lower-cased the same way in every culture. |
| `NavigationView`, `TitleBar`, `SplitButton`, `AutoSuggestBox`, `FluentNavigationWindow` | They no longer throw when a template leaves out a part. They work without it. |
| `AutoSuggestBox` | `SuggestionChosen` is raised only while the text box still shows the choice and the list still has it. |
| `NumericPushButton` | `MaxValue` and `MinValue` move the value inside the new range at once, even if the keypad was never opened. `DecimalPlaces` is held between 0 and 15. |
| `NumericPushButton` with a `Command` | The keypad stays open while the command is available, and closes when it is not. The button is enabled again once the command is. |
| `NumberBox` | Typing or pasting `NaN` is treated as text that is not a number. A `MaxDecimalPlaces` outside 0 to 15 is held in that range. Before, it threw. |
| `ListenForMessages`, `ListenForCustomMessages` | When several hosts listen for the same window name, the newest one answers. When its window closes, the one before it answers again. Call `StopListening` to remove one yourself. |
| `ShowAppBarListener` and the other app bar listeners | When several hosts listen, the oldest one answers. A window's handlers are removed when it closes, and another element's when it is unloaded. Call `StopAppBarListeners` to remove them yourself. |
| `AppBar` | A bar that is unloaded and loaded again still opens and closes on clicks. |
| `ModernWindow` | It has a default style without an application dictionary. |
| `ModernWindow`, `ModernWindow<TViewModel>` | Closing the window stops its app bar listeners, so later app bar requests reach a window that is still open. |
| `UnsafeNativeMethods.RemoveWindowCaption`, `ExtendClientAreaIntoTitleBar` | They return false when Windows refuses the change. |
| `ContentDialog` | `ShowAsync` throws `InvalidOperationException` while the dialog is open. Before, the first call never completed. |
| `CommandButton` | The button goes back to `Idle` when its command stops running, unless you set another state. |
| `ChipGroup` | `SelectCommand` and `RemoveCommand` of the group now work for chips without their own. The group does not lend `SelectCommand` when `SelectionMode` is `None`. |
| `Stepper` | Moving to another step runs the `LeaveCommand` of the step you leave. A step with `CanLeave` set to false cannot be left by jumping either. |
| `BreadcrumbBar` | `NavigateTo<T>(request)` no longer writes the host name into your request. Calling `SetupNavigation` again changes the host, and a click still navigates once. |
| `Animator` | Disposing it while the animation loads stops the load, with no error event. |
| `GifImage` | Interlaced frames that reach past the bottom of the image are drawn in the right row order. `AnimationCompleted` is raised after the last frame is drawn, and reading the bitmap while a frame loads no longer freezes the UI thread. |
| `NotifyableColor` | Setting a component to the value it already has, within rounding, no longer writes to the color store. The WinUI control already did this. |
| `TreeGridHeader` | `Title` does not set `Name`. The group made from `Title` is lower-cased the same way in every culture. |
| `CircularGauge` | `OptimalRangeStartValue` and `OptimalRangeEndValue` read back what you set. The drawn range is limited to the scale and does not end below its start. A scale that does not end above its start, or a value that is not a number, puts the pointer at the start. |
| `DateTimeRangePicker`, `ThemeSwitcher` | A number that names no preset or theme counts as `Custom` or `System`. |
| `RatingControl`, `ProgressRing`, `ColorPicker` | A value or channel that is not a number counts as zero. |
| `PersonPicture` | Tabs and line breaks separate the words of a name, as spaces do. |
| `SnackbarPresenter` | A disposed presenter ignores new snackbars. |
| `TitleBarButton` | Hovering a button with no hover or inactive colour set leaves its colour alone. Before, it cleared the colour. |

## WinUI controls

### Change your code

#### Use the interface or the WinUI type

See [idea 1](#1-crisscross-types-no-longer-derive-from-each-other). A style that targets the CrissCross base type in the middle column no longer applies to the controls on the left: target the control itself.

| Control | No longer a | Use |
| --- | --- | --- |
| `CalendarDatePicker`, `CommandButton`, `DropDownButton`, `HyperlinkButton`, `SplitButton`, `TitleBarButton`, `Anchor`, `AsyncCommandButton` | CrissCross `Button`, `HyperlinkButton` or `CommandButton` | The WinUI `Button`, with `IAppearanceControl`, `IIconControl` and, for the command buttons, `ICommandStateControl`. Their members do not change. |
| `BezelButton`, `BezelRepeatButton`, `BezelToggleButton`, `GelButton`, `GelRepeatButton`, `GelToggleButton`, `CommonRepeatButtonBase` | `CommonButtonBase`, `CommonToggleButtonBase` or `CommonRepeatButtonBase` | `ILayeredButton`, or the WinUI `Button` or `ToggleButton`. The three base classes remain for your own buttons. |
| `VirtualizingGridView` | CrissCross `ListView` | `IColumnViewList`, or `VirtualizingGridView`. It keeps `View`, `ViewState`, `GridViewTemplate`, `ColumnHeaderClick` and `Dispose`. |
| `ReactiveTreeView` | CrissCross `TreeView` | `IReactiveTreeSelection`, or `ReactiveTreeView`. `SelectedItem` works as before. |
| `ReactivePage<TViewModel>` | CrissCross `Page` | `Microsoft.UI.Xaml.Controls.Page` |
| `SymbolIcon` | CrissCross `FontIcon` | `Microsoft.UI.Xaml.Controls.FontIcon` |
| `DynamicScrollViewer` | `PassiveScrollViewer` | `IScrollSpillControl`, or `ContentControl` |
| `FluentWindow`, `FluentNavigationWindow`, `ModernWindow`, `MessageBox` | CrissCross `Window` or `FluentWindow` | `IFluentWindow`, `IModernWindow`, or `Microsoft.UI.Xaml.Window` |
| `FluentWindowChrome`, `MessageBoxChrome`, `ModernWindowChrome`, `FluentNavigationWindowChrome` | `WindowChrome` | `IWindowChrome` for `Title` and `Element`. Each chrome is a `ContentControl`. |
| The animation event argument classes | `AnimationEventArgs`, which is removed | `IAnimationEventArgs` for `Source` and `Handled`. Each class derives from `EventArgs`. |

#### Other changes

| Before | After |
| --- | --- |
| Navigation by a runtime type, and the `CrissCrossWinUIRuntimeTypeLookup` trimming property | Register each page with `PageRegistrations`, or call `NavigateToView`. Remove the property. |
| `UiAssembly.Assembly` | It is removed. Use `typeof(SomeControl).Assembly`. |
| The app bar icons were embedded resources, read by manifest name | They are not resources. Set `AppBarButton.Icon`; the path data is compiled into the library. |

### Behaves differently

| API | What happens |
| --- | --- |
| `JsonFileStore`, types | Saving a value of your own type throws `NotSupportedException` until you call `AllowType` with its `JsonTypeInfo`. |
| `BBCodeBlock` | A link opens only when its address is `http`, `https` or `mailto`. |
| `NavigationView.IsPaneVisible`, `CompactPaneLength`, `CardExpander.ContentPadding` | A control made in code starts with `true`, 40 and `14,16,14,16`, as the styled control does. |
| `RatingControl.MaxRating` | A value outside the supported star count is brought inside it. |
| `DateTimePicker.SelectedDate` | It is a `DateTimeOffset?` and starts as null, not today at 8:00. Set it to show a date at first. |
| `NumericPushButton.Value` | An infinite value is kept when there is no limit on that side, as in WPF. |
| `AutoSuggestBox.DisplayMemberPath` | The suggestion list gets it from the control, not from a template binding. A copied template can drop that binding. |

## Avalonia controls

### Change your code

#### Use the interface or the Avalonia type

See [idea 1](#1-crisscross-types-no-longer-derive-from-each-other). A style that targets the CrissCross base type in the middle column no longer applies to the controls on the left: name each type.

| Control | No longer a | Use |
| --- | --- | --- |
| `BezelButton`, `GelButton`, `NumericPushButton`, `CommandButton`, `AsyncCommandButton` | CrissCross `Button` | `IInteractiveButton`, or `Avalonia.Controls.Button` |
| `AsyncCommandButton` | `CommandButton` | `ICommandStateButton` |
| `BBCodeBlock`, `FormattedTextPresenter` | CrissCross `TextBlock` | `ITypographyTextControl`, or `Avalonia.Controls.TextBlock` |
| `PasswordBox`, `HexColorTextBox` | CrissCross `TextBox` | `IIconTextBox`, or `Avalonia.Controls.TextBox` |
| `Anchor` | `HyperlinkButton` | `IHyperlinkControl` |
| `FluentNavigationWindow` | `FluentWindow` | `IFluentWindow`, or `Avalonia.Controls.Window` |
| `ModernWindow`, `MessageBox` | CrissCross `Window` | `IFluentWindow`, or `Avalonia.Controls.Window`. The owner of `MessageBox.ShowDialogAsync` and `MessageBoxAsync` is an `Avalonia.Controls.Window`. |
| Any control that was a CrissCross `Border`, `ItemsControl`, `ListBox` or `StackPanel` | That CrissCross type | The Avalonia type of the same name |
| `FontIcon`, `SymbolIcon`, `ImageIcon`, `PathIcon`, `IconSourceElement` | `IconElement` | `IIconElement`. `IconSource.CreateIconElement`, `Snackbar.Icon`, `ISnackbarService.Show` and `NavigationViewItem.Icon` use `IIconElement`. Derive your own icons from `IconElement` or implement `IIconElement`. |
| `NavigationUserControl<TViewModel>` | `NavigationUserControl` | `IViewFor<TViewModel>`, `ISetNavigation` or `IUseNavigation` |
| Items of `FlowDocument.Blocks`, and inlines | `Block`, `Inline` | `IFlowBlock` and `IFlowInline` |

#### Other changes

| Before | After |
| --- | --- |
| `StyledProperty<string>` for `TextBox.PlaceholderTextProperty` | `StyledProperty<string?>` |
| `PasswordBox.Text` returned the mask | It returns the plain password, the same as `Password`. Do not show or log it. |
| Overrides of `PasswordBox.OnPasswordCharChanged` and `OnPasswordRevealModeChanged` | Override `OnPropertyChanged` and check the property. |
| `(int Start, int Length)` from `FlowDocument.GetRange` and `TextSelection.GetRange` | `DocumentSpan`. It still deconstructs. |
| The HTML parser package that came with `CrissCross.Avalonia.UI` | The package has its own parser and brings no other one. If your code uses that library, add your own reference to it. |
| The `CrissCross.Avalonia.UI.IsRuntimeTypeLookupSupported` switch and the `Requires...` attributes on `BreadcrumbBar` | Remove them. Map your views on the view locator so navigation by view model type can find them. |
| `[ComVisible]`, `[Guid]` and `[InterfaceType]` on the `IWindows...Provider` interfaces | They are plain interfaces. Screen readers work as before. Remove code that passed one of them to COM yourself. |

### Behaves differently

Saved settings:

| API | What happens |
| --- | --- |
| `JsonFileStore`, types | It reads back only simple values, tracked types, and types you pass to `AllowType`. `SetData` throws `NotSupportedException` for your own types, enums, arrays and lists until you give it their JSON details. See [Saved settings](../aot/README.md#saved-settings). |
| `JsonFileStore`, default folder | The company and product names come from the application file's version information. |
| `JsonFileStore`, saved sizes and positions | `Point`, `Size`, `Rect`, `Thickness`, `PixelPoint`, `PixelSize`, `GridLength`, `CornerRadius` and `Color` come back as they were saved, from existing files too. |
| `JsonFileStore`, names | A name that leads outside the store's folder throws `ArgumentException`. A name in a subfolder works. |
| `JsonFileStore`, large files | A file over 4 MB is not read, and saving one throws `IOException`. Raise `MaximumSettingsFileBytes` if you need more. |
| `JsonFileStore.ListIds` | It reads the folder when you call it, not while you loop over the result. |

Rich text:

| API | What happens |
| --- | --- |
| `RichTextBox`, focus | The caret and selection stay where they were when it gets focus again. A new editor starts with the caret at the start. |
| `RichTextBox.ClearFormatting` | It changes only the selected text. |
| `RichTextBox.TrackChanges` | Font and color changes are not recorded, the same as bold and italic. |
| `RichTextBox.Paste` | A single paragraph or list item joins the paragraph it lands in. |
| `RichTextBox.Copy` | A selection that is too large to copy with formatting is copied as plain text. |
| `RichTextBox`, null characters | A null character in the text of a drawing (`<svg>`) or a formula (`<math>`) is shown as the replacement character, as a browser shows it. Before, it was dropped. |
| `FlowDocument.TextChanged` | It is raised once for each change typed into a `RichTextBox`, not once for each character the change removes. |
| `BBCodeBlock` | It reads tags as the WPF control does. The contents of `[code]`, `[c]`, `[pre]`, `[nfo]` and `[noparse]` are drawn as written. `[*]` marks the start of a list item, `[hr]` and `[line]` draw a line, and a slash at the end of an unquoted value, such as a web address, belongs to the value. |
| `BBCodeBlock`, lists and sizes | `[ol]` numbers its items. `[size]` also takes `small`, `large`, `x-large` and percentages, and ignores sizes above 200. |

Other controls:

| API | What happens |
| --- | --- |
| `InfoBar` | `IsOpen` is false until you set it. |
| `BreadcrumbBar` | A click runs the command once. After `SetupNavigation`, a click also opens the view of the item. A trimmed or Native AOT app finds it in the navigation registry. |
| `Stepper` | Moving to another step runs the `LeaveCommand` of the step you leave. A step with `CanLeave` set to false cannot be left. |
| `DateTimeRangePicker`, `ThemeSwitcher` | A number that names no preset or theme counts as `Custom` or `System`. |
| `RatingControl` | A click counts a half star once the pointer is a fifth of the way into it. `MaxRating` is at least 1. It takes the focus, and the arrow keys change the value by one star, or half a star with `HalfStarEnabled`. |
| `ProgressRing` | A value that is not a number counts as zero. |
| `CircularGauge` | A value that is not a number puts the pointer at the start. A scale that ends below its start does the same. The scale has at most 1,000 divisions and 10,000 ticks. |
| `CircularGauge`, defaults | It starts as the WPF gauge does: `MaxValue` 1000, `Radius` 150, `Decimals` 2, `DialText` "CrissCross", optimal range 0.1 to 0.9, `PointerLength` 85, `PointerCapRadius` 35, `ScaleRadius` 110 and `ScaleLabelRadius` 90. Set the old values if your gauge relied on them: `MaxValue="100" Radius="100" Decimals="0" DialText="Gauge"`. |
| `CircularGauge.Radius` | It scales the whole dial, not only its frame. |
| `SystemThemeManager` | It finds a dark theme on macOS and Linux desktops too, and high contrast. The value follows changes while the app runs. |
| `VirtualizingItemsControl` | It makes only the items on screen, and follows `CacheLengthUnit`. |
| `SymbolFilled.Swap`, `SymbolRegular.Swap` | They find the symbol with the same name, not the same number. |
| `SymbolRegular.Empty`, `SymbolFilled.Empty` | `GetString` returns an empty string. |
| `CommandButton` | The button goes back to `Idle` when its command stops running, unless you set another state. |
| `NavigationView` | A page that could not be made is not kept, so the next visit tries again. |
| `NavigationView`, journal | Going back or forward to the page already shown records the new position and returns true. |
| `NavigationView.CompactPaneLength` | The default is 40, not 48. |
| `NavigationViewItem` | An item without a `TargetPageTag` takes one from its `Content`. |
| `ChipGroup` | A chip's own command comes before the group's. The group does not lend `SelectCommand` when `SelectionMode` is `None`. |
| `Snackbar`, `SnackbarService` | A timeout that is negative, other than `Timeout.InfiniteTimeSpan`, or longer than `int.MaxValue` milliseconds throws `ArgumentOutOfRangeException`. |
| `SnackbarPresenter` | A disposed presenter ignores new snackbars, and `HideCurrentAsync` no longer throws after `Dispose`. |
| `CheckBoxModern` | `DisabledState` now applies: a box that stays disabled is checked or cleared as it asks. |
| `PersonPicture` | Without `Initials` it shows initials made from `DisplayName`. `BadgeNumber` and `BadgeGlyph` now show a badge. |
| `NumberPad` | A digit typed after a lone zero takes its place, and a point typed first is written `0.`. |
| `CalendarDatePicker` | Picking a day at either end of the date range no longer throws. `FirstDayOfWeek` defaults to the current culture's first day, not Sunday. |
| `CalendarDatePicker.IsTodayHighlighted` | The default is false. Set it to true to mark today. |
| `CardExpander.ContentPadding` | The default is 14,16. |
| `AppBar` | A right press outside a hidden bar opens it. |
| `SegmentedControl` | A `SelectedKey` that no segment has is kept, not cleared. |
| `BrushToColorConverter` | A `Color` passes through, and any other value that is not a solid brush gives red, not transparent. |
| `TextToAsteriskConverter` | A value that is not a string is masked by the length of its text. |

## MAUI controls

### Change your code

| Before | After |
| --- | --- |
| `AsyncCommandButton` as `CommandButton` | `ICommandStateButton`, or `Microsoft.Maui.Controls.Button`. A style that targets `CommandButton` no longer applies to it. |

### Behaves differently

| API | What happens |
| --- | --- |
| `FilterBar.RemoveFilter` | It throws `ArgumentNullException` for null. |
| `PropertyGridLite` | A row is redrawn when its descriptor is a different object. Use `WithValue` or make a new descriptor to show a change. |
| `PropertyGridLite.CommitChanges` | It runs the command when the command allows it, even while `CanCommit` is false. |
| `DataFilterPanel` | Apply is enabled only when a filter or the search text has changed. |
| `Stepper` | The `LeaveCommand` runs only when you move to another step. |
| `PersonPicture` | Initials follow the rule of the other platforms. A name in Greek, Hebrew, Armenian, Chinese characters, an Indic or Arabic script, or emoji gives none. Text in brackets at the end of the name is skipped. |
| `ChipGroup` | It does not lend `SelectCommand` to its chips when `SelectionMode` is `None`. |
| `DateTimeRangePicker` | Picking a day at either end of the date range no longer throws. |
| `AlarmBanner.IsActive` | The default is false. Set it to true to show a banner as soon as it is made. |
| `CardExpander`, content padding | The default is 14,16, not 12. |

## Defaults that now match across frameworks

Set the old value where your app relied on it.

| Property | Default now | Before |
| --- | --- | --- |
| Avalonia `InfoBar.Title` and `Message` | An empty string | `null` |
| MAUI `InfoBar.Title` and `Message` | An empty string | `null` |
| Avalonia `NavigationViewItemHeader.Text` | An empty string | `null` |
| Avalonia `NavigationViewItem.TargetHostName` | An empty string | `null` |
| MAUI `PersonPicture.DisplayName` and `Initials` | An empty string; a picture with an empty name is described by its initials | `null` |
| Avalonia `TitleBar.Title` | `null`, and the property is `string?` | An empty string |
| MAUI `Snackbar.Title` | `null` | An empty string |
| Avalonia `GifImage.AnimationSpeedRatio` | `null`, and the property is `double?` | `1.0`, as `double` |
| Avalonia `ColorDisplay.CornerRadius` | `0` | `4` |
| WPF `DateTimePicker.DisplayDateEnd` | `DateTimeOffset.MaxValue`, so later dates can be picked | The time the class was loaded |
| WPF and WinUI `DateTimePicker.SelectedDate` | `null`, and the property is `DateTimeOffset?` | A time taken when the class was loaded (WPF), or the zero date (WinUI), as `DateTimeOffset` |

## New limits

CrissCross refuses content that would use too much memory, such as a very large document, picture or histogram.
The defaults suit most apps. If yours needs more, raise a limit once at start-up:

```csharp
RoutedNavigationEngine.DefaultMaximumHistoryDepth = 500;
ControlResourceLimits.Default = new() { MaximumImagePixels = 80_000_000 };
PlotResourceLimits.Default = new() { MaximumHistogramBins = 5_000_000 };
```

[Limits](../limits/README.md) has every setting and its default.

## New features you can use

- **WinUI.** `CrissCross.WinUI` has a navigation window, a shell with a menu, and WebView2 with content on top. `CrissCross.WinUI.UI` has the themed controls. See [WinUI](../winui/README.md) and [WinUI controls](../controls/winui.md).
- **WinUI charts.** `CrissCross.WinUI.Plot` has the live charts for WinUI. See [Charts](../charts/README.md).
- **Days and times of day.** On .NET 10 and .NET 11 the plotting engine, the charts, `DateTimeRange`, `DateTimePicker`, `CalendarDatePicker` and `DateTimeRangePicker` take `DateOnly` and `TimeOnly` directly. See [Plotting engine](../plotting-engine/README.md) and [Charts](../charts/README.md).
- **Your own limits.** Set them for the whole app, or for one host, chart, plot or control.
- **App-wide chart options.** Set `ReactivePlotBindingOptions.Default` once, and every chart uses it.
- **Trimmed and Native AOT apps.** Each method that needs reflection has a warning that names the one to use instead. See [Trimming and Native AOT](../aot/README.md).
- **View models with your own base class.** Implement `IRxObject` on any `ReactiveObject` and forward each member to `RxObjectOperations`. See [RxObject](../navigation/README.md#rxobject).
