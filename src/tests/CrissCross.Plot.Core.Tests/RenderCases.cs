// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisRules;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the contracts of the parts that take turns in drawing a plot.</summary>
internal static class RenderCases
{
    /// <summary>The side of the drawing.</summary>
    internal const int Side = 200;

    /// <summary>The extent of the view rules start from.</summary>
    internal const int View = 100;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The number of times wider than the drawing a figure is.</summary>
    internal const int Twice = 2;

    /// <summary>The fewest spokes of a star axis.</summary>
    internal const int FewestSpokes = 3;

    /// <summary>The most spokes of a star axis.</summary>
    internal const int MostSpokes = 12;

    /// <summary>The width of the lines of a star axis.</summary>
    internal const int SpokeWidth = 2;

    /// <summary>Makes two numbers inside the view, the first smaller.</summary>
    internal static readonly Gen<Drawn<int, int>> SampleRange = Gen.Select(Gen.Int[1, View / 2], Gen.Int[1, View / 2], Drawn.Of)
        .Select(static input => Drawn.Of(input.First, input.First + input.Second));

    /// <summary>Backs <see cref="Rules"/>.</summary>
    private static readonly Func<Plot, int, int, Drawn<IAxisRule, Func<RenderPack, bool>>>[] _rules = [.. LockingRules(), .. BoundingRules()];

    /// <summary>Gets makes each axis rule.</summary>
    internal static Func<Plot, int, int, Drawn<IAxisRule, Func<RenderPack, bool>>>[] Rules => [.. _rules];

    /// <summary>Gets whether drawing on a laid out plot leaves a mark.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="draw">What to draw.</param>
    /// <returns>Whether any pixel was painted.</returns>
    internal static bool Marks(Plot plot, Action<RenderPack> draw)
    {
        using SKBitmap bitmap = new(Side, Side);
        bitmap.Erase(SKColors.Transparent);
        using (SKCanvas canvas = new(bitmap))
        {
            using RenderPack pack = new(plot, new(0, Side, Side, 0), canvas);
            pack.CalculateLayout();
            draw(pack);
        }

        foreach (var value in bitmap.GetPixelSpan())
        {
            if (value != 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Gets whether the data area gives a unit the same length both ways.</summary>
    /// <param name="pack">The drawing.</param>
    /// <returns>Whether units are square.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Square(RenderPack pack) =>
        Near(pack.DataRect.Width / pack.Plot.Axes.Bottom.Range.Span, pack.DataRect.Height / pack.Plot.Axes.Left.Range.Span);

    /// <summary>Makes the rules that lock a part of the view, with what should hold once each is applied.</summary>
    /// <returns>The makers, which take a plot and two positions in the view.</returns>
    internal static Func<Plot, int, int, Drawn<IAxisRule, Func<RenderPack, bool>>>[] LockingRules() =>
    [
        static (plot, low, _) =>
        {
            LockedBottom rule = new(plot.Axes.Left, low);
            return new(rule, pack => ReferenceEquals(rule.YAxis, pack.Plot.Axes.Left) && Near(rule.YAxis.Range.Value1, low));
        },
        static (plot, _, high) =>
        {
            LockedTop rule = new(plot.Axes.Left, high);
            return new(rule, pack => ReferenceEquals(rule.YAxis, pack.Plot.Axes.Left) && Near(rule.YAxis.Range.Value2, high));
        },
        static (plot, low, _) =>
        {
            LockedLeft rule = new(plot.Axes.Bottom, low);
            return new(rule, pack => ReferenceEquals(rule.XAxis, pack.Plot.Axes.Bottom) && Near(rule.XAxis.Range.Value1, low));
        },
        static (plot, _, high) =>
        {
            LockedRight rule = new(plot.Axes.Bottom, high);
            return new(rule, pack => ReferenceEquals(rule.XAxis, pack.Plot.Axes.Bottom) && Near(rule.XAxis.Range.Value2, high));
        },
        static (plot, low, _) =>
        {
            LockedCenterX rule = new(plot.Axes.Bottom, low);
            return new(rule, _ => Near(rule.XAxis.Range.Center, low) && Near(rule.XAxis.Range.Span, View));
        },
        static (plot, low, _) =>
        {
            LockedCenterY rule = new(plot.Axes.Left, low);
            return new(rule, _ => Near(rule.YAxis.Range.Center, low) && Near(rule.YAxis.Range.Span, View));
        },
        static (plot, low, high) =>
        {
            LockedHorizontal rule = new(plot.Axes.Bottom, 0, 1) { XMin = low, XMax = high };
            return new(rule, _ => Near(rule.XAxis.Range.Value1, rule.XMin) && Near(rule.XAxis.Range.Value2, rule.XMax));
        },
        static (plot, low, high) =>
        {
            LockedVertical rule = new(plot.Axes.Left, 0, 1) { YMin = low, Max = high };
            return new(rule, _ => Near(rule.YAxis.Range.Value1, rule.YMin) && Near(rule.YAxis.Range.Value2, rule.Max));
        },
    ];

    /// <summary>Makes the rules about boundaries, spans, ticks and shape.</summary>
    /// <returns>The makers, which take a plot and two positions in the view.</returns>
    internal static Func<Plot, int, int, Drawn<IAxisRule, Func<RenderPack, bool>>>[] BoundingRules() =>
    [
        static (plot, low, high) =>
        {
            AxisLimits inner = new(low, high, low, high);
            MaximumBoundary rule = new(plot.Axes.Bottom, plot.Axes.Left, AxisLimits.Default) { Limits = inner };
            return new(rule, pack => Within(pack.Plot.Axes.GetLimits(), rule.Limits) && rule.Limits.Equals(inner));
        },
        static (plot, low, high) =>
        {
            AxisLimits wide = new(-high, View + high, -low, View + low);
            MinimumBoundary rule = new(plot.Axes.Bottom, plot.Axes.Left, AxisLimits.Default) { Limits = wide };
            return new(rule, pack => Within(rule.Limits, pack.Plot.Axes.GetLimits()) && rule.Limits.Equals(wide));
        },
        static (plot, low, high) =>
        {
            MaximumSpan rule = new(plot.Axes.Bottom, plot.Axes.Left, 1, 1) { XSpan = low, YSpan = high };
            return new(rule, pack => pack.Plot.Axes.Bottom.Range.Span <= rule.XSpan + Tolerance && pack.Plot.Axes.Left.Range.Span <= rule.YSpan + Tolerance);
        },
        static (plot, low, high) =>
        {
            MinimumSpan rule = new(plot.Axes.Bottom, plot.Axes.Left, 1, 1) { XSpan = View + low, YSpan = View + high };
            return new(rule, pack => pack.Plot.Axes.Bottom.Range.Span >= rule.XSpan - Tolerance && pack.Plot.Axes.Left.Range.Span >= rule.YSpan - Tolerance);
        },
        static (plot, _, high) =>
        {
            plot.Axes.SetLimits(0, high, 0, View);
            SnapToTicksX rule = new(plot.Axes.Bottom);
            return new(rule, _ => rule.XAxis.Range.Value1 <= 0 && rule.XAxis.Range.Value2 >= high);
        },
        static (plot, _, high) =>
        {
            plot.Axes.SetLimits(0, View, 0, high);
            SnapToTicksY rule = new(plot.Axes.Left);
            return new(rule, _ => rule.YAxis.Range.Value1 <= 0 && rule.YAxis.Range.Value2 >= high);
        },
        static (plot, _, high) =>
        {
            plot.Axes.SetLimits(0, high, 0, View);
            return new(new SquarePreserveX(plot.Axes.Bottom, plot.Axes.Left), Square);
        },
        static (plot, _, high) =>
        {
            plot.Axes.SetLimits(0, high, 0, View);
            return new(new SquarePreserveY(plot.Axes.Bottom, plot.Axes.Left), Square);
        },
        static (plot, _, high) =>
        {
            plot.Axes.SetLimits(0, high, 0, View);
            return new(new SquareZoomOut(plot.Axes.Bottom, plot.Axes.Left), Square);
        },
    ];

    /// <summary>Gets whether one view lies inside another.</summary>
    /// <param name="inner">The inner view.</param>
    /// <param name="outer">The outer view.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Within(in AxisLimits inner, in AxisLimits outer) =>
        inner.Left >= outer.Left - Tolerance && inner.Right <= outer.Right + Tolerance
        && inner.Bottom >= outer.Bottom - Tolerance && inner.Top <= outer.Top + Tolerance;
}
