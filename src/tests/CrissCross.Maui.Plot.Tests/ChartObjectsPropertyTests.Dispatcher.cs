// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ChartObjects"/>.</summary>
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>The largest number of edits.</summary>
    private const int EditCount = 12;

    /// <summary>The largest line width of an edit.</summary>
    private const int Widest = 9;

    /// <summary>The single point of a series.</summary>
    private static readonly double[] One = [1];

    /// <summary>The kinds of edit.</summary>
    private enum EditKind
    {
        /// <summary>Sets the color.</summary>
        Color = 0,

        /// <summary>Sets the line width.</summary>
        Width = 1,

        /// <summary>Sets the ticked flag.</summary>
        Checked = 2,

        /// <summary>Sets the visibility text.</summary>
        Visibility = 3,

        /// <summary>Sets the crosshair flag.</summary>
        Pointer = 4,
    }

    /// <summary>Checks a series of every kind that is colored by name is drawn in that color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedColors_AreDrawnInEverySeries() =>
        await Assert.That(static () => Gen.OneOf(PlotGenerators.Red, "Yellow", "DeepPink", "Cyan", "Orange").Sample(
            static name =>
            {
                using var pointer = new Signal<Coordinates>();
                using var points = new Signal<PlotSeriesPoints>();
                using var logged = new Signal<CappedSeriesValues>();
                using var plot = new PlotControl();
                using var scatter = new ScatterUI(plot, points, name);
                using var signal = new SignalUI(plot, points, pointer, name);
                using var logger = new DataLoggerUI(plot, logged, name);
                using var streamer = new StreamerUI(plot, points, 1, 1, DefaultWidth, name);
                using var fixedPoints = new SignalXY_UI(plot, new PlotSeriesPoints(ItemName, One, One, 0), name);
                var expected = CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(name));
                return scatter.PlotLine!.Color.Equals(expected)
                    && signal.PlotLine!.Color.Equals(expected)
                    && logger.PlotLine!.Color.Equals(expected)
                    && streamer.PlotLine!.Color.Equals(expected)
                    && fixedPoints.PlotLine!.Color.Equals(expected);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the plotted item and cursor elements follow any sequence of edits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edits_AreShownByThePlottedItem()
    {
        var edit = Gen.Select(Gen.Enum<EditKind>(), PlotGenerators.Color, Gen.Int[0, Widest], Gen.Bool, Drawn.Of);

        edit.Array[1, EditCount].Sample(
            static edits =>
            {
                using var plot = new PlotControl();
                using var item = new ChartObjects(ItemName, PlotGenerators.Red);
                using var cursorOnly = new ChartObjects(nameof(EditKind), PlotGenerators.Red);
                var line = plot.Plot.Add.Scatter(One, One);
                item.CreateCursorValues(plot, PlotGenerators.Red);
                cursorOnly.CreateCursorValues(plot, PlotGenerators.Red);
                item.AppearanceSubsriptions(plot, line);
                cursorOnly.AppearanceSubsriptions(plot);
                var color = PlotGenerators.Red;
                var width = DefaultWidth;
                var isShown = true;
                var isPointed = false;
                foreach (var (kind, newColor, newWidth, flag) in edits)
                {
                    Apply(item, kind, newColor, newWidth, flag);
                    Apply(cursorOnly, kind, newColor, newWidth, flag);
                    color = kind == EditKind.Color ? newColor : color;
                    width = kind == EditKind.Width ? newWidth : width;
                    isShown = kind is EditKind.Checked or EditKind.Visibility ? flag : isShown;
                    isPointed = kind == EditKind.Pointer ? flag : isPointed;
                    var expected = ChartObjects.ParseSeriesColor(color);
                    var cursor = isPointed && isShown;
                    if (item.IsChecked != isShown
                        || cursorOnly.IsChecked != isShown
                        || line.IsVisible != isShown
                        || !PlotGenerators.IsNear(line.LineStyle.Width, width)
                        || !line.LineStyle.Color.Equals(expected)
                        || !line.MarkerStyle.FillColor.Equals(expected)
                        || !item.Marker.Color.Equals(expected)
                        || !cursorOnly.Marker.Color.Equals(expected)
                        || item.Marker.IsVisible != cursor
                        || item.Crosshair.IsVisible != cursor
                        || item.MarkerText.IsVisible != cursor
                        || cursorOnly.Marker.IsVisible != cursor)
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);
    }

    /// <summary>Checks no cursor is created without a plot, and unknown colors are drawn gray.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCursorValues_HandlesMissingPlotAndColor()
    {
        using var plot = new PlotControl();
        using var item = new ChartObjects();
        item.CreateCursorValues(null!, "Red");
        var count = PlotGenerators.ItemsOf(plot).Length;
        item.CreateCursorValues(plot, "no such color");
        var observed = new CountAndColor(count, item.Marker.Color);

        await Assert.That(observed.Count).IsEqualTo(0);
        await Assert.That(observed.Color).IsEqualTo(ColorNames.Resolve(ColorNames.Fallback));
    }

    /// <summary>Makes one edit to an item.</summary>
    /// <param name="target">The item.</param>
    /// <param name="kind">The kind of edit.</param>
    /// <param name="color">The new color.</param>
    /// <param name="width">The new width.</param>
    /// <param name="flag">The new flag.</param>
    private static void Apply(ChartObjects target, EditKind kind, string color, int width, bool flag)
    {
        switch (kind)
        {
            case EditKind.Color:
            {
                target.Color = color;
                break;
            }

            case EditKind.Width:
            {
                target.LineWidth = width;
                break;
            }

            case EditKind.Checked:
            {
                target.IsChecked = flag;
                break;
            }

            case EditKind.Visibility:
            {
                target.Visibility = flag ? "Visible" : "Invisible";
                break;
            }

            default:
            {
                target.IsCrossHairVisible = flag;
                break;
            }
        }
    }
}
