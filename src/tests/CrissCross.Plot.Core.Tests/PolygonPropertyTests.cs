// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using Checker = CrissCross.Plot.Hatches.Checker;
using Polygon = CrissCross.Plot.Plottables.Polygon;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="Polygon"/>.</summary>
public sealed partial class PolygonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new Polygon([default(Coordinates), default(Coordinates)]),
                SettingCheck.Of<Polygon, LinePattern>(
                    nameof(Polygon.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern),
                SettingCheck.Of<Polygon, Color>(
                    nameof(Polygon.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<Polygon, IHatch?>(
                    nameof(Polygon.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch),
                SettingCheck.Of<Polygon, float>(
                    nameof(Polygon.MarkerSize),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerSize = value,
                    static owner => owner.MarkerSize),
                SettingCheck.Of<Polygon, Color>(
                    nameof(Polygon.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<Polygon, Color>(
                    nameof(Polygon.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<Polygon, float>(
                    nameof(Polygon.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks a polygon, the bar lists and the boxes hold what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shapes_HoldTheirData()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Drawn.Of), static input =>
        {
            var (x, y) = input;
            using var plot = new Plot();
            Coordinates[] corners = [new(x, y), new(x + 1, y), new(x, y + 1)];
            var empty = Polygon.Empty;
            var emptied = empty.IsEmpty && empty.PointCount == 0;
            empty.UpdateCoordinates(corners);
            var filled = !empty.IsEmpty && empty.PointCount == corners.Length && empty.Coordinates[1].Equals(corners[1]);

            var bars = plot.Add.Bars([(double)x, y]);
            bars.ValueLabelStyle.ForeColor = Colors.Red;
            var histogram = plot.Add.Histogram(Statistics.Histogram.WithBinCount(PlottableMemberCases.Few, [x, y, x + y]));
            histogram.LabelStyle.IsVisible = true;
            var boxes = plot.Add.Box(new Box { Position = x });
            var prices = plot.Add.Candlestick(new List<OHLC> { new(y, y + 1, y - 1, y, DateTime.FromOADate(x), TimeSpan.FromDays(1)) });
            var signal = plot.Add.Signal(new double[] { x, y });
            var xy = plot.Add.SignalXY(new double[] { x, x + 1 }, new double[] { y, y });
            var function = plot.Add.Function(static value => value + value);
            plot.Axes.SetLimits(0, PlottableMemberCases.Largest + PlottableMemberCases.Largest, 0, PlottableMemberCases.Largest + PlottableMemberCases.Largest);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            var details = plot.RenderManager.LastRender;
            Coordinates second = new(x + 1, y);
            return emptied && filled
                && bars.Bars.Count == PlottableMemberCases.Two && PlottableMemberCases.Near(bars.Bars[1].Value, y) && bars.ValueLabelStyle.ForeColor == Colors.Red
                && histogram.Bars.Count == PlottableMemberCases.Few && histogram.LabelStyle.IsVisible
                && boxes.Boxes.Count == 1 && PlottableMemberCases.Near(boxes.Boxes[0].Position, x)
                && prices.Data.Count == 1 && PlottableMemberCases.Near(signal.Data.GetY(1), y)
                && xy.Data.Count == PlottableMemberCases.Two && xy.GetNearest(second, details, PlottableMemberCases.Size).Index == 1
                && xy.GetNearestX(second, details, PlottableMemberCases.Size).Index == 1
                && PlottableMemberCases.Near(function.GetY(x), x + x);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
