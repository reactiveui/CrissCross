// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.AxisRules;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;
using static CrissCross.Plot.Core.Tests.GeometryCases;
using static CrissCross.Plot.Core.Tests.LimitCases;
using static CrissCross.Plot.Core.Tests.NonFiniteLimitCases;
using static CrissCross.Plot.Core.Tests.ShapeCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>AxisLimits</c>.</summary>
public sealed partial class AxisLimitsPropertyTests
{
    /// <summary>Checks the view asked for is the data, or the default where it is not finite, kept in reach, given an area and padded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_FollowsTheFormula()
    {
        var margins = Gen.Select(AutoScalerCases.Fraction, AutoScalerCases.Fraction, AutoScalerCases.Fraction, AutoScalerCases.Fraction, Drawn.Of);
        var checks = PropertyCheck.Holds(Gen.Select(AutoScalerCases.Points, margins, Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), Hidden, Drawn.Of), static input =>
        {
            var (points, (left, right, bottom, top), (turnedX, turnedY), hidden) = input;
            using var plot = new Plot();
            for (var index = 0; index < points.Length; index++)
            {
                var marker = plot.Add.Marker(points[index].First, points[index].Second);
                marker.IsVisible = IsShown(hidden, index);
            }

            var scaler = new FractionalAutoScaler(left, right, bottom, top) { InvertedX = turnedX, InvertedY = turnedY };
            var shown = AutoScalerCases.Shown(points, hidden);
            var across = Asked(shown, true, left, right);
            var up = Asked(shown, false, bottom, top);
            try
            {
                var actual = scaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
                return across is { } horizontal && up is { } vertical
                    && AutoScalerCases.Same(actual.Left, turnedX ? horizontal.Second : horizontal.First)
                    && AutoScalerCases.Same(actual.Right, turnedX ? horizontal.First : horizontal.Second)
                    && AutoScalerCases.Same(actual.Bottom, turnedY ? vertical.Second : vertical.First)
                    && AutoScalerCases.Same(actual.Top, turnedY ? vertical.First : vertical.Second);
            }
            catch (InvalidOperationException)
            {
                return across is null || up is null;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks limits grow to hold each point, and ignore a missing one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_GrowToHoldEveryPoint()
    {
        var across = Weighted.Choose(Weighted.Of(GeometryCases.Steep, GeometryCases.Positions.Select(static x => (double)x)), Weighted.Of(1, Gen.Const(double.NaN)));
        var points = Gen.Select(across, GeometryCases.Positions, static (x, y) => new Coordinates(x, y));
        var checks = PropertyCheck.Holds(points.Array[1, GeometryCases.Maximum], static input =>
        {
            var limits = AxisLimits.NoLimits;
            foreach (var point in input)
            {
                limits = limits.Expanded(point);
            }

            var (left, right) = GeometryCases.Extremes(Array.ConvertAll(input, static point => point.X));
            var (bottom, top) = GeometryCases.Extremes(Array.ConvertAll(input, static point => point.Y));
            AxisLimits expected = new(left, right, bottom, top);
            return limits == expected
                && new AxisLimits(input) == expected
                && new AxisLimits(Array.ConvertAll(input, static point => new Coordinates3d(point.X, point.Y, 0))) == expected
                && limits.Expanded(AxisLimits.NoLimits) == expected
                && AxisLimits.NoLimits.Expanded(limits) == expected
                && limits.ExpandedToInclude(limits) == expected
                && limits.Expanded(limits.Rect) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pans, zooms and reversals can be undone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task LimitChanges_CanBeUndone()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Fours, GeometryCases.Positions, GeometryCases.Positions, Drawn.Of), static input =>
        {
            var ((left, right, bottom, top), x, y) = input;
            AxisLimits limits = new(left, right, bottom, top);
            return limits.WithPan(x, y).WithPan(-x, -y) == limits
                && limits.WithZoom(GeometryCases.Steep, GeometryCases.Half).WithZoom(1D / GeometryCases.Steep, 1 / GeometryCases.Half) == limits
                && GeometryCases.IsNear(limits.WithZoom(GeometryCases.Steep, 1).HorizontalSpan * GeometryCases.Steep, limits.HorizontalSpan)
                && limits.InvertedHorizontally().InvertedHorizontally() == limits
                && limits.InvertedVertically().InvertedVertically() == limits
                && new AxisLimits(limits.XRange, limits.YRange) == limits
                && new AxisLimits(limits.Rect) == limits
                && limits.Contains(limits.Center) && limits.Contains(left, top)
                && limits.HasArea == (left != right && bottom != top)
                && limits.HorizontalRange == limits.XRange && limits.VerticalRange == limits.YRange
                && limits.ToString(0) == limits.ToString()
                && AxisLimits.FromPoint(x, y) == AxisLimits.FromPoint(new(x, y))
                && AxisLimits.FromPoint(x, y) == new AxisLimits(new Coordinates(x, y));
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(AxisLimits.VerticalOnly(0, 1).IsRealX).IsFalse();
        await Assert.That(AxisLimits.HorizontalOnly(0, 1).IsRealY).IsFalse();
        await Assert.That(AxisLimits.Unset.HasArea).IsFalse();
        await Assert.That(AxisLimits.Default.HasArea).IsTrue();
        await Assert.That(new AxisLimits(double.MaxValue, double.MaxValue, 0, 0).HorizontalCenter).IsEqualTo(double.MaxValue);
    }

    /// <summary>Checks boundaries keep the view inside them or around them, in the direction it runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Boundaries_KeepTheViewInsideOrAround()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Bool, Drawn.Of), static input =>
        {
            var (across, up, limitAcross, limitUp, inside) = input;
            using var plot = new Plot();
            AxisLimits limits = new(
                Math.Min(limitAcross.First, limitAcross.Second),
                Math.Max(limitAcross.First, limitAcross.Second),
                Math.Min(limitUp.First, limitUp.Second),
                Math.Max(limitUp.First, limitUp.Second));
            plot.Axes.SetLimits(across.First, across.Second, up.First, up.Second);
            plot.Axes.Rules.Add(inside
                ? new MaximumBoundary(plot.Axes.Bottom, plot.Axes.Left, limits)
                : new MinimumBoundary(plot.Axes.Bottom, plot.Axes.Left, limits));
            _ = plot.GetImage(LimitCases.Width, LimitCases.Height);
            var actual = plot.Axes.GetLimits();
            var (left, right) = Bounded(across.First, across.Second, limits.Left, limits.Right, inside);
            var (bottom, top) = Bounded(up.First, up.Second, limits.Bottom, limits.Top, inside);
            return Are(actual, left, right, bottom, top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks zooming in and out resize each direction by its own amount.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomingInAndOut_ResizesEachDirection()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[1, 8], Gen.Int[1, 8], Drawn.Of), static input =>
        {
            var (across, up, wide, tall) = input;
            var x = wide / LimitCases.Half;
            var y = tall / LimitCases.Half;
            using var plot = new Plot();
            var axes = plot.Axes;
            bool Resized(double widthFactor, double heightFactor)
            {
                var centerX = (across.First + across.Second) / LimitCases.Half;
                var centerY = (up.First + up.Second) / LimitCases.Half;
                var halfX = (across.Second - across.First) / LimitCases.Half * widthFactor;
                var halfY = (up.Second - up.First) / LimitCases.Half * heightFactor;
                var same = Are(axes.GetLimits(), centerX - halfX, centerX + halfX, centerY - halfY, centerY + halfY);
                axes.SetLimits(across.First, across.Second, up.First, up.Second);
                return same;
            }

            axes.SetLimits(across.First, across.Second, up.First, up.Second);
            axes.ZoomIn(x, y);
            var ok = Resized(1 / x, 1 / y);
            axes.ZoomOut(x, y);
            ok &= Resized(x, y);
            axes.ZoomOutX(x);
            ok &= Resized(x, 1);
            axes.ZoomOutY(y);
            return ok && Resized(1, y);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks autoscaling frames the visible data with its margins, on the axes asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Autoscaling_FramesTheVisibleData()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[0, (int)LimitCases.Ends.All], Drawn.Of),
            static input =>
        {
            var (across, up, stale, hidden, chosen) = input;
            var flips = (Ends)chosen;
            using var plot = new Plot();
            var axes = plot.Axes;
            var first = plot.Add.Marker(across.First, up.First);
            var second = plot.Add.Marker(across.Second, up.Second);
            var unseen = plot.Add.Marker(hidden.First * LimitCases.Far, hidden.Second * LimitCases.Far);
            unseen.IsVisible = false;
            var lowX = Math.Min(across.First, across.Second);
            var highX = Math.Max(across.First, across.Second);
            var lowY = Math.Min(up.First, up.Second);
            var highY = Math.Max(up.First, up.Second);
            var marginX = (highX - lowX) * SideMargin;
            var marginY = (highY - lowY) * EndMargin;
            var flipX = (flips & LimitCases.Ends.Left) != 0;
            var flipY = (flips & LimitCases.Ends.Right) != 0;
            var (left, right) = flipX ? Drawn.Of(highX + marginX, lowX - marginX) : Drawn.Of(lowX - marginX, highX + marginX);
            var (bottom, top) = flipY ? Drawn.Of(highY + marginY, lowY - marginY) : Drawn.Of(lowY - marginY, highY + marginY);

            axes.AutoScale(flipX, flipY);
            var all = Are(axes.GetLimits(), left, right, bottom, top);
            axes.SetLimits(stale.First, stale.Second, stale.First, stale.Second);
            axes.AutoScaler.InvertedX = flipX;
            axes.AutoScaler.InvertedY = flipY;

            first.IsVisible = false;
            second.IsVisible = false;
            var shown = plot.Add.Marker(across.First, up.First);
            var also = plot.Add.Marker(across.Second, up.Second);
            plot.Remove(first);
            plot.Remove(second);
            axes.AutoScaleX();
            var onlyX = Are(axes.GetLimits(), left, right, stale.First, stale.Second);
            axes.SetLimits(stale.First, stale.Second, stale.First, stale.Second);
            axes.AutoScaler.InvertedX = flipX;
            axes.AutoScaler.InvertedY = flipY;
            axes.AutoScaleY();
            var onlyY = Are(axes.GetLimits(), stale.First, stale.Second, bottom, top);

            axes.SetLimits(stale.First, stale.Second, stale.First, stale.Second);
            axes.AutoScaler.InvertedX = flipX;
            axes.AutoScaler.InvertedY = flipY;
            axes.AutoScale(axes.Bottom, axes.Left, true, false);
            var flagged = Are(axes.GetLimits(), left, right, stale.First, stale.Second);
            axes.SetLimits(stale.First, stale.Second, stale.First, stale.Second);
            axes.AutoScaler.InvertedX = flipX;
            axes.AutoScaler.InvertedY = flipY;
            axes.AutoScale(axes.Bottom, axes.Left, false);
            flagged &= Are(axes.GetLimits(), stale.First, stale.Second, bottom, top);
            return all && onlyX && onlyY && flagged && shown.IsVisible && also.IsVisible;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scaling everything forgets the old view and keeps the direction last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScalingEverything_ForgetsTheOldView()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, LimitCases.SampleEnds, Drawn.Of), static input =>
        {
            var (across, up, viewX, viewY) = input;
            using var plot = new Plot();
            var axes = plot.Axes;
            _ = plot.Add.Marker(across.First, up.First);
            _ = plot.Add.Marker(across.Second, up.Second);
            var lowX = Math.Min(across.First, across.Second);
            var highX = Math.Max(across.First, across.Second);
            var lowY = Math.Min(up.First, up.Second);
            var highY = Math.Max(up.First, up.Second);
            var marginX = (highX - lowX) * SideMargin;
            var marginY = (highY - lowY) * EndMargin;
            var flipX = viewX.First > viewX.Second;
            var flipY = viewY.First > viewY.Second;
            var (left, right) = flipX ? Drawn.Of(highX + marginX, lowX - marginX) : Drawn.Of(lowX - marginX, highX + marginX);
            var (bottom, top) = flipY ? Drawn.Of(highY + marginY, lowY - marginY) : Drawn.Of(lowY - marginY, highY + marginY);

            axes.SetLimits(viewX.First * LimitCases.Far, viewX.Second * LimitCases.Far, viewY.First * LimitCases.Far, viewY.Second * LimitCases.Far);
            var remembered = axes.AutoScaler.InvertedX == flipX && axes.AutoScaler.InvertedY == flipY;
            axes.AutoScale();
            return remembered && Are(axes.GetLimits(), left, right, bottom, top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks expanding an axis that has no view takes the suggested one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandingWithoutAView_TakesTheData()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Drawn.Of), static input =>
        {
            var (across, up) = input;
            using var plot = new Plot();
            _ = plot.Add.Marker(across.First, up.First);
            _ = plot.Add.Marker(across.Second, up.Second);
            var wanted = plot.Axes.AutoScaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
            plot.Axes.AutoScaleExpand();
            return Are(plot.Axes.GetLimits(), wanted.Left, wanted.Right, wanted.Bottom, wanted.Top);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the view fits the finite positions and values, as if each bad one were not there.</summary>
    /// <param name="name">The item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(NonFiniteLimitCases), nameof(NonFiniteLimitCases.Points))]
    public async Task BadPoints_DoNotCount(string name)
    {
        var make = NonFiniteLimitCases.SamplePoints[name];
        var checks = PropertyCheck.Holds(Gen.Select(NonFiniteLimitCases.Value.Array[NonFiniteLimitCases.Length], NonFiniteLimitCases.Value.Array[NonFiniteLimitCases.Length], Drawn.Of), input =>
        {
            var (xs, ys) = input;

            // Every item needs one finite value to stand in for the bad ones.
            xs[0] = 1;
            ys[0] = 1;
            return Fit(plot => make(plot, xs, ys)) == Fit(plot => make(plot, Mended(xs), Mended(ys)));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks limits expand, move, zoom and turn over as their formulas say, with NaN meaning none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_FollowTheFormulas()
    {
        var edge = Gen.Select(ShapeCases.Value, Gen.Int[0, ShapeCases.Missing], Drawn.Of).Select(static input => input.Second == 0 ? double.NaN : input.First);
        var four = Gen.Select(edge, edge, edge, edge, Drawn.Of);
        var checks = PropertyCheck.Holds(Gen.Select(four, four, ShapeCases.Value, ShapeCases.Value, Drawn.Of), static input =>
        {
            var ((a, b, c, d), (e, f, g, h), x, y) = input;
            var limits = new AxisLimits(a, b, c, d);
            var other = new AxisLimits(e, f, g, h);
            return Includes(limits, x, y) && Unites(limits, other) && ShapeCases.Zooms(limits, x, y) && ShapeCases.Describes(limits, x, y);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
