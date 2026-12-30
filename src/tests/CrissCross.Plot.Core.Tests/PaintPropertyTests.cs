// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.DrawingOptionCases;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;
using static CrissCross.Plot.Core.Tests.GuardCases;
using static CrissCross.Plot.Core.Tests.TickCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Paint</c>.</summary>
public sealed partial class PaintPropertyTests
{
    /// <summary>Checks plottables given no data yet have empty limits and draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoData_GivesEmptyAnswers()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, AbsentInputCases.Most], static size =>
        {
            var fill = new FillY().GetAxisLimits();
            FinancialTickGenerator financial = new((DateTimeOffset[])[]);
            using var paint = Paint.NewDisposablePaint();
            financial.Regenerate(new(0, size), Edge.Bottom, new(AbsentInputCases.Side), paint, new());
            return fill.Equals(Polygon.Empty.GetAxisLimits()) && financial.Ticks.Length == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every way of filling a shape paints the same pixels, and a hidden style paints none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fills_PaintTheSameShapeEveryWay()
    {
        var corner = Gen.Int[1, DrawingOptionCases.Size - 1];

        var checks = PropertyCheck.Holds(Gen.Select(corner, corner, corner, corner, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2) = input;
            Pixel[] pixels = [new(x1, y1), new(x2, y1), new(x2, y2)];
            PixelPath path = new(pixels, true);
            var fill = new FillStyle { Color = Colors.Red };
            var expected = Sketch((canvas, paint) => Drawing.FillPath(canvas, paint, pixels, fill));

            var same = DrawingOptionCases.Same(expected, Sketch((canvas, paint) => Drawing.FillPath(canvas, paint, path, fill)));
            var hidden = new FillStyle { Color = Colors.Red, IsVisible = false };
            var clear = new FillStyle { Color = Colors.Transparent };
            var blank = Sketch(static (_, _) => { });
            return same && DrawingOptionCases.Same(blank, Sketch((canvas, paint) => Drawing.FillPath(canvas, paint, pixels, hidden)))
                && DrawingOptionCases.Same(blank, Sketch((canvas, paint) => Drawing.FillPath(canvas, paint, pixels, clear)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a paint keeps what it is given and measures longer text as wider.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paint_KeepsItsSettings()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Corner], Gen.Bool, Gen.Int[1, Corner], Drawn.Of), static input =>
        {
            var (number, flag, length) = input;
            using var paint = Paint.NewDisposablePaint();
            using var face = SKTypeface.FromFamilyName(null);
            using var effect = SKPathEffect.CreateDash([number, number], 0);
            paint.StrokeWidth = number;
            paint.StrokeMiter = number;
            paint.TextSize = DrawingPrimitiveCases.Least;
            paint.SubpixelText = flag;
            paint.TextAlign = flag ? HorizontalAlignment.Center : HorizontalAlignment.Right;
            paint.SKTypeface = face;
            paint.SKPathEffect = effect;
            paint.SKStrokeCap = SKStrokeCap.Round;
            paint.SKStrokeJoin = SKStrokeJoin.Bevel;
            paint.SKPaintStyle = SKPaintStyle.Stroke;
            paint.SetResizeFilter(flag ? default : ResizeFilter.NearestNeighbor);
            var (lineHeight, _) = paint.GetFontMetrics();
            string shorter = new('m', length);
            string longer = new('m', length + 1);
            var ok = DrawingPrimitiveCases.Near(paint.StrokeWidth, number) && DrawingPrimitiveCases.Near(paint.StrokeMiter, number) && paint.SubpixelText == flag
                && paint.SKTextAlign == (flag ? SKTextAlign.Center : SKTextAlign.Right)
                && paint.SKPaint.PathEffect is not null && paint.SKFont.Typeface is not null
                && paint.SKStrokeCap == SKStrokeCap.Round && paint.SKStrokeJoin == SKStrokeJoin.Bevel
                && paint.SKPaintStyle == SKPaintStyle.Stroke && lineHeight > 0 && paint.SKSamplingOptions.Equals(paint.SKSamplingOptions)
                && paint.MeasureText(longer).Width > paint.MeasureText(shorter).Width;
            paint.SKPathEffect = null!;
            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks hidden styles and empty legends draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenStyles_PaintNothing()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, GuardCases.Most], static size =>
        {
            using var plot = new Plot();
            plot.RenderInMemory(GuardCases.Side, GuardCases.Side);
            PixelLine line = new(0, 0, size, size);
            return !GuardCases.Paints(plot, pack => new ArrowStyle { IsVisible = false }.Render(pack.Canvas, line, pack.Paint))
                && !GuardCases.Paints(plot, pack => new GridStyle { IsVisible = false }.Render(pack, plot.Axes.Bottom, [new Tick(size, "a", true)]))
                && !GuardCases.Paints(plot, pack => new LabelStyle { IsVisible = false, Text = "x" }.Render(pack.Canvas, new(size, size), pack.Paint))
                && !GuardCases.Paints(plot, pack => Drawing.FillRectangle(pack.Canvas, new(0, size, size, 0), pack.Paint, new FillStyle { IsVisible = false }))
                && !GuardCases.Paints(plot, plot.Legend.Render)
                && !GuardCases.Paints(plot, pack => RenderLine(new() { IsVisible = false }, pack, line))
                && GuardCases.Paints(plot, pack => RenderLine(new() { Color = Colors.Black, Width = size }, pack, line));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a setting that does not exist is refused by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImpossibleSettings_AreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Impossible.Length - 1], static index =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            try
            {
                Impossible[index](plot, paint);
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a fixed interval marks each multiple in view, labelled, up to its cap counted from the far end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task FixedIntervals_MarkEachMultiple()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[-200, 200], Gen.Int[1, 200], Gen.Int[1, TickCases.Most], Gen.Bool, Gen.Int[1, TickCases.Most * TickCases.Most], Drawn.Of),
            static input =>
        {
            var (low, span, quarters, inverted, cap) = input;
            var interval = (double)quarters / TickCases.Quarter;
            CoordinateRange view = inverted ? new(low + span, low) : new(low, low + span);
            var most = cap > TickCases.Most ? UsualCap : cap;
            NumericFixedInterval generator = new(interval) { LabelFormatter = static value => $"at {value}", MaxTickCount = most };
            using var paint = Paint.NewDisposablePaint();
            generator.Regenerate(view, Edge.Bottom, new((float)TickCases.Large), paint, new());

            // Counting starts one whole interval past the view: at its top, or at its bottom when the axis is inverted.
            var from = inverted ? view.Min - (view.Min % interval) - interval : view.Max - (view.Max % interval) + interval;
            var direction = inverted ? interval : -interval;
            List<double> expected = [];
            for (var index = 0; index < most; index++)
            {
                var value = from + (index * direction);
                if (!view.Contains(value))
                {
                    continue;
                }

                expected.Add(value);
            }

            expected.Sort();

            var positions = new double[generator.Ticks.Length];
            var labelled = true;
            for (var index = 0; index < positions.Length; index++)
            {
                var tick = generator.Ticks[index];
                positions[index] = tick.Position;
                labelled &= tick.IsMajor && tick.Label == $"at {tick.Position}";
            }

            Array.Sort(positions);
            return labelled && Match(positions, expected, TickCases.Close);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
