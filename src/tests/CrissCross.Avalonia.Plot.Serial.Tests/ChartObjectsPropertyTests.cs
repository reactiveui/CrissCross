// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the settings of a series.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 60;

    /// <summary>The widest line tried.</summary>
    private const int WidestLine = 20;

    /// <summary>Verifies every constructor keeps the name and color it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepTheNameAndColor() =>
        await Assert.That(static () => Gen.Select(Gen.String, Color, Drawn.Of).Sample(
            static (name, color) =>
            {
                using var plain = new ChartObjects();
                using var named = new ChartObjects(name);
                using var colored = new ChartObjects(name, color);
                return QueuedWork.Run(string.Equals(plain.ItemName, "---", StringComparison.Ordinal)
                    && string.Equals(named.ItemName, name, StringComparison.Ordinal)
                    && string.Equals(colored.Color, color, StringComparison.Ordinal)
                    && colored.IsChecked
                    && colored.IsVisible
                    && !colored.IsPaused
                    && !colored.IsCrossHairVisible);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every property keeps the value given to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_KeepTheirValues() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Int, Gen.String, Drawn.Of).Sample(
            static (flag, number, text) =>
            {
                using var settings = new ChartObjects();
                var crosshair = new CrissCross.Plot.Plottables.Crosshair();
                var marker = new CrissCross.Plot.Plottables.Marker();
                var label = new CrissCross.Plot.Plottables.Text();
                settings.IsCrossHairVisible = flag;
                settings.AutoScale = flag;
                settings.IsChecked = flag;
                settings.IsPaused = flag;
                settings.IsVisible = flag;
                settings.DisplayedValue = number;
                settings.LineWidth = number;
                settings.Icon = text;
                settings.ColorText = text;
                settings.Visibility = text;
                settings.OpacityCheckBox = text;
                settings.Crosshair = crosshair;
                settings.Marker = marker;
                settings.MarkerText = label;
                return QueuedWork.Run(settings.IsCrossHairVisible == flag
                    && settings.AutoScale == flag
                    && settings.IsChecked == flag
                    && settings.IsPaused == flag
                    && settings.IsVisible == flag
                    && settings.DisplayedValue == number
                    && settings.LineWidth.CompareTo(number) == 0
                    && string.Equals(settings.Icon, text, StringComparison.Ordinal)
                    && string.Equals(settings.ColorText, text, StringComparison.Ordinal)
                    && string.Equals(settings.Visibility, text, StringComparison.Ordinal)
                    && string.Equals(settings.OpacityCheckBox, text, StringComparison.Ordinal)
                    && ReferenceEquals(settings.Crosshair, crosshair)
                    && ReferenceEquals(settings.Marker, marker)
                    && ReferenceEquals(settings.MarkerText, label));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a followed series and the cursor elements take the width, color and visibility of the settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppearanceSubsriptions_StyleTheSeriesAndCursor() =>
        await Assert.That(static () => Gen.Select(Color, Gen.Int[0, WidestLine], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (color, width, shown, crosshair) =>
            {
                var plot = new AvaPlot();
                double[] values = [1, 2];
                var series = plot.Plot.Add.Scatter(values, values);
                using var followed = new ChartObjects("Followed", "Red");
                using var cursor = new ChartObjects("Pointer", "Red");
                followed.CreateCursorValues(plot, "Red");
                cursor.CreateCursorValues(plot, "Red");
                followed.AppearanceSubsriptions(plot, series);
                cursor.AppearanceSubsriptions(plot);
                foreach (var settings in new[] { followed, cursor })
                {
                    settings.Color = color;
                    settings.LineWidth = width;
                    settings.IsCrossHairVisible = crosshair;
                    settings.IsChecked = shown;
                }

                var expected = ColorNames.Resolve(color);
                return QueuedWork.Run(series.IsVisible == shown
                    && series.LineStyle.Width.CompareTo(width) == 0
                    && series.LineStyle.Color == expected
                    && series.MarkerStyle.FillColor == expected
                    && followed.Marker.Color == expected
                    && cursor.Crosshair.LineColor == expected
                    && cursor.MarkerText.LabelFontColor == expected
                    && followed.Marker.IsVisible == (shown && crosshair)
                    && cursor.Crosshair.IsVisible == (shown && crosshair)
                    && cursor.MarkerText.IsVisible == (shown && crosshair));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies cursor elements need a plot, and disposal releases the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCursorValues_NeedsAPlot()
    {
        var settings = new ChartObjects();
        var marker = settings.Marker;
        settings.CreateCursorValues(null!, "Red");
        settings.CrosshairSubscription();
        settings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        var command = settings.IsCheckedCmd;
        settings.Dispose();
        var observed = new CreateCursorValuesNeedsAPlotObservation(ReferenceEquals(settings.Marker, marker), ReferenceEquals(settings.IsCheckedCmd, command), settings.IsDisposed);

        await Assert.That(observed).IsEqualTo(new(true, true, true));
    }
}
