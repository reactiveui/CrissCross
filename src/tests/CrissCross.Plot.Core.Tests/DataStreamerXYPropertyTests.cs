// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using DataStreamerXY = CrissCross.Plot.Plottables.DataStreamerXY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="DataStreamerXY"/>.</summary>
public sealed partial class DataStreamerXYPropertyTests
{
    /// <summary>Points from left to right.</summary>
    private static readonly int[] _inOrder = [1, 2, 3, 4];

    /// <summary>The same points in another order.</summary>
    private static readonly int[] _outOfOrder = [3, 1, 4, 2];

    /// <summary>Checks points that arrive out of order are drawn as the same points in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsOutOfOrder_AreDrawnFromLeftToRight()
    {
        var inOrder = Draw(_inOrder);

        await Assert.That(Draw(_outOfOrder).AsSpan().SequenceEqual(inOrder)).IsTrue();
        await Assert.That(Draw(_inOrder[1..]).AsSpan().SequenceEqual(inOrder)).IsFalse();
    }

    /// <summary>Checks pixels are sorted from left to right, and those in the same column keep their order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortByX_KeepsTheOrderInsideAColumn() =>
        await Assert.That(PropertyCheck.Holds(Gen.Int[0, 5].Array[0, 40], static columns =>
        {
            // The height of each pixel is its place before the sort.
            var pixels = new Pixel[columns.Length];
            for (var index = 0; index < pixels.Length; index++)
            {
                pixels[index] = new(columns[index], index);
            }

            DataStreamerXY.SortByX(pixels);
            for (var index = 0; index < pixels.Length; index++)
            {
                if (columns[(int)pixels[index].Y] != (int)pixels[index].X)
                {
                    return false;
                }

                if (index == 0)
                {
                    continue;
                }

                var order = pixels[index - 1].X.CompareTo(pixels[index].X);
                if (order > 0 || (order == 0 && pixels[index - 1].Y >= pixels[index].Y))
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new DataStreamerXY(1),
                SettingCheck.Of<DataStreamerXY, LinePattern>(
                    nameof(DataStreamerXY.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern),
                SettingCheck.Of<DataStreamerXY, Color>(
                    nameof(DataStreamerXY.LineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.LineColor = value,
                    static owner => owner.LineColor),
                SettingCheck.Of<DataStreamerXY, MarkerShape>(
                    nameof(DataStreamerXY.MarkerShape),
                    Gen.Enum<MarkerShape>(),
                    static (owner, value) => owner.MarkerShape = value,
                    static owner => owner.MarkerShape),
                SettingCheck.Of<DataStreamerXY, float>(
                    nameof(DataStreamerXY.MarkerSize),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerSize = value,
                    static owner => owner.MarkerSize),
                SettingCheck.Of<DataStreamerXY, Color>(
                    nameof(DataStreamerXY.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<DataStreamerXY, Color>(
                    nameof(DataStreamerXY.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<DataStreamerXY, float>(
                    nameof(DataStreamerXY.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks items that manage the view set it from their own size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ManagingItems_SetTheView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            var streamer = plot.Add.DataStreamer(PlottableMemberCases.Few);
            streamer.Add(y);
            DataViews.Scroll view = new(streamer, newOnRight: true);
            streamer.ViewCustom(view);
            streamer.ManageAxisLimits = true;
            streamer.UpdateAxisLimits(plot);
            var streamed = plot.Axes.Bottom.Max >= PlottableMemberCases.Few - 1 && double.IsFinite(plot.Axes.Left.Min) && plot.Axes.Left.Max >= y;

            var points = plot.Add.DataStreamerXY(PlottableMemberCases.Few);
            points.Add(DateTime.FromOADate(x), y);
            points.Add(DateTime.FromOADate(x + 1), y + 1);
            points.UpdateAxisLimits(plot);
            var across = plot.Axes.Bottom.Min <= x + 1;

            var logger = plot.Add.DataLogger();
            logger.Add(x, y);
            logger.Add(x + PlottableMemberCases.Largest, y + PlottableMemberCases.Largest);
            logger.UpdateAxisLimits(plot);
            var logged = plot.Axes.Bottom.Max >= x + PlottableMemberCases.Largest;

            // Round items keep their shape through one rule, however many of them ask for it.
            var pie = plot.Add.Pie([(double)x, y]);
            pie.UpdateAxisLimits(plot);
            double[] corners = [x, y, x + y];
            List<double[]> series = [corners];
            var radar = plot.Add.Radar(series);
            radar.UpdateAxisLimits(plot);
            var smith = plot.Add.SmithChartAxis();
            smith.UpdateAxisLimits(plot);
            var square = plot.Axes.Rules.Count == 1 && plot.Axes.Rules[0] is AxisRules.SquareZoomOut && radar.PolarAxis.Circles.Count > 0;
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            return streamed && across && logged && square && streamer.Renderer == view;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Draws points whose height is their distance across.</summary>
    /// <param name="values">The points, in the order they arrive.</param>
    /// <returns>The picture.</returns>
    private static byte[] Draw(int[] values)
    {
        using var plot = new Plot();
        var streamer = plot.Add.DataStreamerXY(values.Length);
        foreach (var value in values)
        {
            streamer.Add(value, value);
        }

        plot.Axes.SetLimits(0, PlottableMemberCases.Largest, 0, PlottableMemberCases.Largest);
        return plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size).GetImageBytes();
    }
}
