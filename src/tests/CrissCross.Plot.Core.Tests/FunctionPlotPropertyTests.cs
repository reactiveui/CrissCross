// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks functions are drawn over the part of their range that is in view.</summary>
public sealed partial class FunctionPlotPropertyTests
{
    /// <summary>The largest coordinate.</summary>
    private const int Maximum = 50;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Checks a function is sampled at least once per pixel, from one end of the visible range to the other, in both directions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drawing_CoversTheVisibleRange()
    {
        var inputs =
            from low in Gen.Int[-Maximum, Maximum]
            from width in Gen.Int[1, Maximum]
            from start in Gen.Int[-Maximum, Maximum]
            from length in Gen.Int[1, Maximum]
            from isReversed in Gen.Bool
            select Drawn.Of((double)low, (double)low + width, new CoordinateRange(start, start + length), isReversed);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            List<double> samples = [];
            using var plot = new Plot();
            var function = plot.Add.Function(x =>
            {
                samples.Add(x);
                return x;
            });
            function.MinX = input.Third.Min;
            function.MaxX = input.Third.Max;
            plot.Axes.SetLimits(input.Fourth ? input.Second : input.First, input.Fourth ? input.First : input.Second, -Maximum, Maximum);
            samples.Clear();
            plot.DrawLayout();

            var first = Math.Max(input.First, input.Third.Min);
            var last = Math.Min(input.Second, input.Third.Max);
            if (first > last)
            {
                return samples.Count is 0;
            }

            var pixel = (input.Second - input.First) / plot.LastRender.DataRect.Width;
            samples.Sort();
            for (var i = 1; i < samples.Count; i++)
            {
                if (samples[i] - samples[i - 1] > pixel + Tolerance)
                {
                    return false;
                }
            }

            return samples.Count > 0 && Math.Abs(samples[0] - first) < Tolerance && Math.Abs(samples[^1] - last) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis limits fit the values that have been drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_FitTheDrawnValues()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Int[1, Maximum], Gen.Int[1, Maximum], Drawn.Of), static input =>
        {
            var (offset, slope, end) = input;
            using var plot = new Plot();
            var function = plot.Add.Function(x => (slope * x) + offset);
            function.MinX = 0;
            function.MaxX = end;
            plot.Axes.SetLimits(0, end, 0, 1);
            plot.DrawLayout();
            var limits = function.GetAxisLimits();
            return Math.Abs(limits.Left) < Tolerance && Math.Abs(limits.Right - end) < Tolerance
                && Math.Abs(limits.Bottom - offset) < Tolerance && Math.Abs(limits.Top - ((slope * end) + offset)) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a function without a range uses the view, and values that cannot be drawn are left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnlimitedFunction_UsesTheView()
    {
        const double Start = -4;
        const double End = 9;
        using var plot = new Plot();
        var function = plot.Add.Function(new FunctionSource(static x => x < 0 ? double.NaN : Math.Sqrt(x)));
        await Assert.That(function.GetAxisLimits().HasArea).IsTrue();

        plot.Axes.SetLimits(Start, End, 0, 1);
        plot.DrawLayout();
        var limits = function.GetAxisLimits();
        await Assert.That(Drawn.Of(function.MinX, function.MaxX)).IsEqualTo(Drawn.Of(Start, End));
        await Assert.That(Drawn.Of(limits.Left, limits.Right)).IsEqualTo(Drawn.Of(Start, End));
        await Assert.That(limits.Top).IsEqualTo(Math.Sqrt(End)).Within(Tolerance);
        await Assert.That(function.GetY(End)).IsEqualTo(Math.Sqrt(End));
    }

    /// <summary>Checks a view too narrow to step across is still drawn.</summary>
    /// <param name="cancellationToken">Stops a drawing that does not end.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Timeout(10_000)]
    public async Task NarrowView_IsDrawn(CancellationToken cancellationToken)
    {
        const double Start = 1e16;
        var samples = 0;
        using var plot = new Plot();
        _ = plot.Add.Function(x =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            samples++;
            return x;
        });
        plot.Axes.SetLimits(Start, Start + Maximum, 0, 1);
        plot.DrawLayout();
        await Assert.That(samples).IsGreaterThan(0);
    }

    /// <summary>Checks a function is evaluated as given and drawn only between its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FunctionPlot_DrawsItsFunctionBetweenItsLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            PlottableMeasureCases.Place,
            PlottableMeasureCases.Place,
            PlottableMeasureCases.Length,
            Gen.Double[-PlottableMeasureCases.Span, PlottableMeasureCases.Span],
            Gen.String,
            Drawn.Of),
            static input =>
        {
            var (level, from, length, x, name) = input;
            using var plot = Picture.Blank();
            var function = new FunctionPlot(new FunctionSource(value => (value * value) + level));
            var flat = plot.Add.Function(_ => level);
            flat.MinX = from;
            flat.MaxX = from + length;
            flat.LineColor = PlottableMeasureCases.Ink;
            flat.LineWidth = PlottableMeasureCases.Thick;
            flat.LegendText = name;
            _ = plot.HideLegend();

            var legend = Listed(flat);
            return Exactly.Same(function.GetY(x), (x * x) + level)
                && legend.Length == 1 && legend[0].LabelText == name && legend[0].LineStyle == flat.LineStyle
                && PlottableMeasureCases.Covers(Picture.Of(plot).Find(PlottableMeasureCases.Ink), from, Math.Min(from + length, Picture.Reach), level, level, PlottableMeasureCases.Thick);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
