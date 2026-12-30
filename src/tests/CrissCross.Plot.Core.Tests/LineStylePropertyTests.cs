// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;
using static CrissCross.Plot.Core.Tests.ForwardedCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="LineStyle"/>.</summary>
public sealed partial class LineStylePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new LineStyle(),
                SettingCheck.Of<LineStyle, bool>(nameof(LineStyle.HandDrawn), Gen.Bool, static (owner, value) => owner.HandDrawn = value, static owner => owner.HandDrawn),
                SettingCheck.Of<LineStyle, double>(
                    nameof(LineStyle.HandDrawnSegmentLength),
                    ValidValues.Length,
                    static (owner, value) => owner.HandDrawnSegmentLength = value,
                    static owner => owner.HandDrawnSegmentLength),
                SettingCheck.Of<LineStyle, double>(
                    nameof(LineStyle.HandDrawnJitter),
                    ValidValues.Number,
                    static (owner, value) => owner.HandDrawnJitter = value,
                    static owner => owner.HandDrawnJitter),
                SettingCheck.Of<LineStyle, SKStrokeCap>(
                    nameof(LineStyle.StrokeCap),
                    Gen.Enum<SKStrokeCap>(),
                    static (owner, value) => owner.StrokeCap = value,
                    static owner => owner.StrokeCap),
                SettingCheck.Of<LineStyle, SKStrokeJoin>(
                    nameof(LineStyle.StrokeJoin),
                    Gen.Enum<SKStrokeJoin>(),
                    static (owner, value) => owner.StrokeJoin = value,
                    static owner => owner.StrokeJoin)) > 0).IsTrue();

    /// <summary>Checks rounding sets both the cap and the joint of a line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rounded_SetsTheCapAndTheJoint()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static rounded =>
        {
            LineStyle style = new() { Rounded = !rounded };
            style.Rounded = rounded;
            return style.Rounded == rounded
                && style.StrokeCap == (rounded ? SKStrokeCap.Round : SKStrokeCap.Butt)
                && style.StrokeJoin == (rounded ? SKStrokeJoin.Round : SKStrokeJoin.Miter);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line style keeps its settings, copies them and hands them to a paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineStyle_CopiesAndApplies()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Corner], Gen.Bool, Drawn.Of), static input =>
        {
            var (width, flag) = input;
            LineStyle style = new(width, Colors.Red, LinePattern.Dashed) { IsVisible = flag };
            var plain = new LineStyle(width);
            var copy = style.Clone();
            using var paint = Paint.NewDisposablePaint();
            style.ApplyToPaint(paint);
            return DrawingPrimitiveCases.Near(plain.Width, width) && DrawingPrimitiveCases.Near(copy.Width, width) && copy.IsVisible == flag && copy.Color.Equals(Colors.Red)
                && style.CanBeRendered == flag && !LineStyle.None.CanBeRendered
                && DrawingPrimitiveCases.Near(paint.StrokeWidth, width) && paint.Color.Equals(Colors.Red);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the line shortcuts of every item with a line of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineShortcuts_AreTheLineStyle()
    {
        var checks = PropertyCheck.Holds(ForwardedCases.SampleValues, static values =>
        {
            IHasLine[] lines =
            [
                new PlainLine(),
                new PlainSpan(),
                new PlainPie(),
                new SmithChartAxis.RealTick(1),
                new SmithChartAxis.ImaginaryTick(1),
            ];
            foreach (var item in lines)
            {
                if (!LineFollows(item, values))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
