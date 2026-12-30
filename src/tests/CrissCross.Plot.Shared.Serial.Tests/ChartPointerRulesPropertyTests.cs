// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot;
using CsCheck;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the rules of <see cref="ChartPointerRules"/> over generated input.</summary>
public sealed class ChartPointerRulesPropertyTests
{
    /// <summary>The name of the series used.</summary>
    private const string SeriesName = "Speed";

    /// <summary>The most sources a generated chart has.</summary>
    private const int MostSources = 6;

    /// <summary>The farthest place of a generated axis line.</summary>
    private const double Furthest = 1_000;

    /// <summary>The number of inputs tried.</summary>
    private const int Iterations = 500;

    /// <summary>The kinds of horizontal axis a source can ask for.</summary>
    private enum SourceKind
    {
        /// <summary>The source names a date axis.</summary>
        Dates = 0,

        /// <summary>The source names a number axis.</summary>
        Numbers = 1,

        /// <summary>The source names no axis.</summary>
        Unnamed = 2,
    }

    /// <summary>Checks that any set of sources shares a date axis exactly when one names dates and none names numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UsesDateAxis_NeedsDatesAndNoNumbers()
    {
        var tried = 0;

        Gen.Enum<SourceKind>().Array[0, MostSources].Sample(
            kinds =>
            {
                _ = Interlocked.Increment(ref tried);
                var sources = new IReactivePlotSource[kinds.Length];
                var hasDates = false;
                var hasNumbers = false;
                for (var index = 0; index < kinds.Length; index++)
                {
                    sources[index] = kinds[index] switch
                    {
                        SourceKind.Dates => ReactivePlotSource.FromDateTimeLive(new(SeriesName, index), Observable.Empty<TimestampedValue>()),
                        SourceKind.Numbers => ReactivePlotSource.FromLive(new(SeriesName, index), Observable.Empty<PlotDataPoint>()),
                        _ => ReactivePlotSource.FromUpdates(new(SeriesName, index), PlotType.Signal, Observable.Empty<ReactivePlotUpdate>()),
                    };
                    hasDates |= kinds[index] == SourceKind.Dates;
                    hasNumbers |= kinds[index] == SourceKind.Numbers;
                }

                return ChartPointerRules.UsesDateAxis(sources) == (hasDates && !hasNumbers);
            },
            iter: Iterations);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>Checks that only a line that can be dragged gets a drag cursor, and that the cursor follows the way the line moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragCursor_FollowsTheWayADraggableLineMoves()
    {
        var tried = 0;

        Gen.Select(Gen.Bool, Gen.Bool, Gen.Double[-Furthest, Furthest], static (upright, draggable, at) => new LineCase(upright, draggable, at)).Sample(
            line =>
            {
                _ = Interlocked.Increment(ref tried);
                using PlotModel plot = new();
                PlotCursor cursor;
                if (line.Upright)
                {
                    var upright = plot.Add.VerticalLine(line.At);
                    upright.IsDraggable = line.Draggable;
                    cursor = ChartPointerRules.DragCursor(upright);
                }
                else
                {
                    var level = plot.Add.HorizontalLine(line.At);
                    level.IsDraggable = line.Draggable;
                    cursor = ChartPointerRules.DragCursor(level);
                }

                var expected = line switch
                {
                    { Draggable: false } => PlotCursor.Arrow,
                    { Upright: true } => PlotCursor.SizeWestEast,
                    _ => PlotCursor.SizeNorthSouth,
                };
                return cursor == expected;
            },
            iter: Iterations);

        await Assert.That(tried).IsGreaterThanOrEqualTo(Iterations);
    }

    /// <summary>An axis line to try.</summary>
    /// <param name="Upright">Whether the line is vertical.</param>
    /// <param name="Draggable">Whether the line can be dragged.</param>
    /// <param name="At">Where the line is.</param>
    private readonly record struct LineCase(bool Upright, bool Draggable, double At);
}
#endif
