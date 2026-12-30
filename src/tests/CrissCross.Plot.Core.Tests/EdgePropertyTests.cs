// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;
using static CrissCross.Plot.Core.Tests.InteractiveCases;
using static CrissCross.Plot.Core.Tests.InteractiveItemCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Edge</c>.</summary>
public sealed class EdgePropertyTests
{
    /// <summary>Checks a new horizontal axis of any make writes its label level.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HorizontalAxis_StartsWithALevelLabel()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, AxisPanelCases.Largest], static size =>
        {
            var axis = new PlainAxis { MinimumSize = size };
            return AxisPanelCases.Near(axis.LabelStyle.Rotation, 0) && axis.Edge == Edge.Bottom && AxisPanelCases.Near(axis.MinimumSize, size);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the edges of a span move alone, and its middle moves it without changing its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Spans_MoveByEdgeOrBody()
    {
        var checks = PropertyCheck.Holds(Drags, static drag =>
        {
            var (low, length, across, toX, toY) = drag;
            var high = low + length;
            var middle = low + (length / (double)(1 + 1));
            var wide = new InteractiveHorizontalSpan { X1 = low, X2 = high };
            var tall = new InteractiveVerticalSpan { Y1 = low, Y2 = high };

            var ok = wide.GetHandle(InteractiveCases.Around(high + length, across)) is null && tall.GetHandle(InteractiveCases.Around(across, high + length)) is null;
            ok &= InteractiveCases.Drag(wide, InteractiveCases.Around(low, across), new(toX, toY)) && InteractiveCases.Same(wide.X1, toX) && InteractiveCases.Same(wide.X2, high);
            ok &= InteractiveCases.Drag(tall, InteractiveCases.Around(across, low), new(toX, toY)) && InteractiveCases.Same(tall.Y1, toY) && InteractiveCases.Same(tall.Y2, high);
            wide.X1 = low;
            tall.Y1 = low;
            ok &= InteractiveCases.Drag(wide, InteractiveCases.Around(high, across), new(toX, toY)) && InteractiveCases.Same(wide.X2, toX);
            ok &= InteractiveCases.Drag(tall, InteractiveCases.Around(across, high), new(toX, toY)) && InteractiveCases.Same(tall.Y2, toY);
            ok &= InteractiveCases.Same(wide.XMin, Math.Min(low, toX)) && InteractiveCases.Same(wide.XMax, Math.Max(low, toX));
            ok &= InteractiveCases.Same(tall.YMin, Math.Min(low, toY)) && InteractiveCases.Same(tall.YMax, Math.Max(low, toY));
            wide.X2 = high;
            tall.Y2 = high;
            ok &= InteractiveCases.Drag(wide, InteractiveCases.Around(middle, across), new(toX, toY)) && InteractiveCases.Same(wide.GetAxisLimits().HorizontalCenter, toX)
                && InteractiveCases.Same(wide.XMax - wide.XMin, length);
            ok &= InteractiveCases.Drag(tall, InteractiveCases.Around(across, middle), new(toX, toY)) && InteractiveCases.Same(tall.GetAxisLimits().VerticalCenter, toY)
                && InteractiveCases.Same(tall.YMax - tall.YMin, length);

            wide.IsVisible = false;
            tall.IsVisible = false;
            return ok && wide.GetHandle(InteractiveCases.Around(toX, across)) is null && tall.GetHandle(InteractiveCases.Around(across, toY)) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a trend line that crosses the plot is drawn from edge to edge, corners included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrendLine_ReachesBothEdges()
    {
        var anywhere = Gen.Int[-AreaMargin, AreaSize + AreaMargin];
        var positions = Gen.OneOf(anywhere, Gen.OneOf(0, AreaSize));
        var inputs = Gen.Select(positions, positions, anywhere, anywhere, Drawn.Of).Where(static line => line.First != line.Third || line.Second != line.Fourth);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (x1, y1, x2, y2) = input;
            var drawn = InteractiveTrendLine.GeometryHelpers.ExtendLineToEdges(new(x1, y1, x2, y2), new(0, AreaSize, AreaSize, 0));
            double[] sides = [GetSide(0, 0), GetSide(0, AreaSize), GetSide(AreaSize, 0), GetSide(AreaSize, AreaSize)];
            Array.Sort(sides);
            var length = Math.Sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)));
            var staysOnLine = Math.Abs(GetSide(drawn.X1, drawn.Y1)) / length < InteractiveItemCases.Tolerance && Math.Abs(GetSide(drawn.X2, drawn.Y2)) / length < InteractiveItemCases.Tolerance;
            var crosses = sides[0] < 0 && sides[^1] > 0;
            return staysOnLine && (!crosses || InteractiveItemCases.Spans(drawn));

            double GetSide(double x, double y) => ((x2 - x1) * (y - y1)) - ((y2 - y1) * (x - x1));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a span lists its edges in order whichever way they were set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpanEdges_StayInOrder()
    {
        var edges = Gen.Select(Gen.Int[-PlottableSettingsCases.Maximum, PlottableSettingsCases.Maximum], Gen.Int[-PlottableSettingsCases.Maximum, PlottableSettingsCases.Maximum], Drawn.Of);

        var checks = PropertyCheck.Holds(edges, static edge =>
        {
            var (first, second) = edge;
            var across = new HorizontalSpan { Left = first, Right = second };
            var up = new VerticalSpan { Bottom = first, Top = second };
            var low = Math.Min(first, second);
            var high = Math.Max(first, second);
            return Drawn.Of(across.Left, across.Right, up.Bottom, up.Top).Equals(Drawn.Of<double, double, double, double>(low, high, low, high));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
