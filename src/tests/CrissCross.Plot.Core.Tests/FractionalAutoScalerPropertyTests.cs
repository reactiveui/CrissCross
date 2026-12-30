// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AutoScalerCases;
using static CrissCross.Plot.Core.Tests.EdgeCases;
using static CrissCross.Plot.Core.Tests.LimitCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the autoscaler margins over generated ranges.</summary>
public sealed partial class FractionalAutoScalerPropertyTests
{
    /// <summary>A range and two margins.</summary>
    private static readonly Gen<Drawn<double, double, double, double>> _inputs =
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Double[-1e6, 1e6], Gen.Double[0D, 2D], Gen.Double[0D, 2D], Drawn.Of);

    /// <summary>Inverting swaps the two ends and changes nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyMargins_Inverted_SwapsTheEnds() =>
        await Assert.That(PropertyCheck.Holds(_inputs, static input =>
        {
            var (min, max, low, high) = input;
            CoordinateRange range = new(min, max);
            var upright = FractionalAutoScaler.ApplyMargins(range, low, high, false);
            var inverted = FractionalAutoScaler.ApplyMargins(range, low, high, true);
            return upright.Value1.CompareTo(inverted.Value2) == 0 && upright.Value2.CompareTo(inverted.Value1) == 0;
        })).IsGreaterThan(0);

    /// <summary>Checks scaling every axis takes the finite data with its margins, and otherwise leaves the axis unset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaleAll_FollowsTheFormula()
    {
        var margins = Gen.Select(AutoScalerCases.Fraction, AutoScalerCases.Fraction, AutoScalerCases.Fraction, AutoScalerCases.Fraction, Drawn.Of);
        var checks = PropertyCheck.Holds(Gen.Select(AutoScalerCases.Points, margins, Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), Hidden, Drawn.Of), static input =>
        {
            var (points, (left, right, bottom, top), (turnedX, turnedY), hidden) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(Past, Past + 1, Past, Past + 1);
            List<IPlottable> items = [];
            for (var index = 0; index < points.Length; index++)
            {
                var marker = plot.Add.Marker(points[index].First, points[index].Second);
                marker.IsVisible = IsShown(hidden, index);
                marker.Axes.XAxis = plot.Axes.Bottom;
                marker.Axes.YAxis = plot.Axes.Left;
                items.Add(marker);
            }

            var scaler = new FractionalAutoScaler(left, right, bottom, top) { InvertedX = turnedX, InvertedY = turnedY };
            scaler.AutoScaleAll(items);
            if (points.Length == 0)
            {
                return AutoScalerCases.Same(plot.Axes.Bottom.Range.Value1, Past) && AutoScalerCases.Same(plot.Axes.Left.Range.Value2, Past + 1);
            }

            var shown = AutoScalerCases.Shown(points, hidden);
            var across = Scaled(shown, true, left, right, turnedX);
            var up = Scaled(shown, false, bottom, top, turnedY);
            var horizontal = plot.Axes.Bottom.Range;
            var vertical = plot.Axes.Left.Range;
            return AutoScalerCases.Same(horizontal.Value1, across.First) && AutoScalerCases.Same(horizontal.Value2, across.Second)
                && AutoScalerCases.Same(vertical.Value1, up.First) && AutoScalerCases.Same(vertical.Value2, up.Second);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a margin given as a whole is shared between the two sides of its direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Margins_AreSharedBetweenTheSides()
    {
        var margin = Gen.Int[0, Past].Select(static parts => parts / (double)Past);
        var checks = PropertyCheck.Holds(Gen.Select(margin, margin, margin, margin, Drawn.Of), static input =>
        {
            var (across, up, nextAcross, nextUp) = input;
            var scaler = new FractionalAutoScaler(across, up);
            var made = AutoScalerCases.Shares(scaler, across, up);
            scaler.SetMarginsX(nextAcross);
            scaler.SetMarginsY(nextUp);
            var set = AutoScalerCases.Shares(scaler, nextAcross, nextUp);
            var plain = new FractionalAutoScaler();
            var usual = AutoScalerCases.Shares(plain, UsualAcross, UsualUp);
            scaler.SetMarginsX();
            scaler.SetMarginsY();
            return made && set && usual && AutoScalerCases.Shares(scaler, UsualAcross, UsualUp);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an autoscaler that would give an empty view says so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScalers_RefuseToEmptyTheView()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, EdgeCases.Most], static size =>
        {
            using var plot = new Plot();
            _ = plot.Add.Marker(size, size);

            // Taking half from each side leaves no view at all.
            FractionalAutoScaler scaler = new(TakeHalf, TakeHalf, TakeHalf, TakeHalf);
            try
            {
                _ = scaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each fraction of the autoscaler widens its own side, with fixed room where there is no span.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoscalerFractions_WidenTheirOwnSide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(LimitCases.SampleEnds, LimitCases.SampleEnds, Gen.Int[0, 3].Array[4], Gen.Bool, Drawn.Of), static input =>
        {
            var (across, up, parts, flat) = input;
            using var plot = new Plot();
            _ = plot.Add.Marker(across.First, up.First);
            _ = plot.Add.Marker(flat ? across.First : across.Second, flat ? up.First : up.Second);
            var l = parts[0] / LimitCases.Half;
            var r = parts[1] / LimitCases.Half;
            var b = parts[2] / LimitCases.Half;
            var t = parts[3] / LimitCases.Half;
            var (lowX, highX) = flat ? Drawn.Of(across.First - 1, across.First + 1) : Drawn.Of(Math.Min(across.First, across.Second), Math.Max(across.First, across.Second));
            var (lowY, highY) = flat ? Drawn.Of(up.First - 1, up.First + 1) : Drawn.Of(Math.Min(up.First, up.Second), Math.Max(up.First, up.Second));
            var spanX = highX - lowX;
            var spanY = highY - lowY;
            FractionalAutoScaler scaler = new(l, r, b, t);
            var limits = scaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
            var each = Are(limits, lowX - (spanX * l), highX + (spanX * r), lowY - (spanY * b), highY + (spanY * t));
            scaler.SetMarginsX(l);
            scaler.SetMarginsY(t);
            var shared = Are(
                scaler.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left),
                lowX - (spanX * l / LimitCases.Half),
                highX + (spanX * l / LimitCases.Half),
                lowY - (spanY * t / LimitCases.Half),
                highY + (spanY * t / LimitCases.Half));
            using var empty = new Plot();
            var unset = new FractionalAutoScaler(0, 0).GetAxisLimits(empty, empty.Axes.Bottom, empty.Axes.Left);
            return each && shared && Are(unset, -Unset, Unset, -Unset, Unset)
                && LimitCases.Near(scaler.LeftFraction, scaler.RightFraction) && LimitCases.Near(scaler.BottomFraction, scaler.TopFraction);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks automatic scaling leaves the margins asked for around the data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoScaler_LeavesItsMargins()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedUtilityMemberCases.Most], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (span, flipX, flipY) = input;
            using var plot = new Plot();
            double[] data = [0, span];
            _ = plot.Add.Scatter(data, data);
            var even = new FractionalAutoScaler(SharedUtilityMemberCases.Margin, SharedUtilityMemberCases.Margin);
            var sided = new FractionalAutoScaler(SharedUtilityMemberCases.Margin, 0, 0, SharedUtilityMemberCases.Margin);
            var changed = new FractionalAutoScaler();
            changed.SetMarginsX(SharedUtilityMemberCases.Margin);
            changed.SetMarginsY(SharedUtilityMemberCases.Margin);
            sided.InvertedX = flipX;
            sided.InvertedY = flipY;
            var limits = sided.GetAxisLimits(plot, plot.Axes.Bottom, plot.Axes.Left);
            even.AutoScaleAll(plot.PlottableList);
            var margin = span * SharedUtilityMemberCases.Margin * SharedUtilityMemberCases.Half;
            return Math.Abs(even.LeftFraction - even.RightFraction) < SharedUtilityMemberCases.Tolerance && Math.Abs(even.BottomFraction - even.TopFraction) < SharedUtilityMemberCases.Tolerance
                && Math.Abs(changed.LeftFraction - even.LeftFraction) < SharedUtilityMemberCases.Tolerance && Math.Abs(changed.TopFraction - even.TopFraction) < SharedUtilityMemberCases.Tolerance
                && sided.InvertedX == flipX && sided.InvertedY == flipY
                && (limits.Left > limits.Right) == flipX && (limits.Bottom > limits.Top) == flipY
                && plot.Axes.Bottom.Range.Span >= span + margin - SharedUtilityMemberCases.Tolerance;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
