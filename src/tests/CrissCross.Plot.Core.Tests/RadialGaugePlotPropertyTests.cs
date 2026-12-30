// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.PlottableSettingDrawingCases;
using RadialGaugePlot = CrissCross.Plot.Plottables.RadialGaugePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="RadialGaugePlot"/>.</summary>
public sealed partial class RadialGaugePlotPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new RadialGaugePlot([1, 1], [default(Color), default(Color)]),
                SettingCheck.Of<RadialGaugePlot, int>(
                    nameof(RadialGaugePlot.XAxisIndex),
                    ValidValues.Count,
                    static (owner, value) => owner.XAxisIndex = value,
                    static owner => owner.XAxisIndex),
                SettingCheck.Of<RadialGaugePlot, int>(
                    nameof(RadialGaugePlot.YAxisIndex),
                    ValidValues.Count,
                    static (owner, value) => owner.YAxisIndex = value,
                    static owner => owner.YAxisIndex)) > 0).IsTrue();

    /// <summary>Checks a gauge refuses to be made or changed with no levels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Gauges_RefuseNoLevels()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, AbsentInputCases.Most], static size =>
        {
            double[] none = [];
            Color[] colors = [];
            RadialGaugePlot gauge = new([size], [Colors.Red]);
            var made = AbsentInputCases.Refused(() => _ = new RadialGaugePlot(none, colors));
            var changed = AbsentInputCases.Refused(() => gauge.Update(none, colors));
            return made && changed && gauge.Levels.Length == 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks new levels replace the old ones, the colors must match their number, and labels list in the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Levels_MatchTheirColorsAndLabels()
    {
        var checks = PropertyCheck.Holds(Gen.Select(GaugeCases.Levels, GaugeCases.Levels, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var levels = Array.ConvertAll(first, static value => (double)value);
            var next = Array.ConvertAll(second, static value => (double)value);
            var colors = GaugeCases.Colored(levels.Length);
            RadialGaugePlot gauge = new(levels, colors);
            var limits = gauge.GetAxisLimits();
            var expected = 1 + (1D / (1 + 1) / levels.Length) - (gauge.SpaceFraction / levels.Length / (1 + 1 + 1 + 1));
            LegendItem[] unlabelled = [.. gauge.LegendItems];
            var labels = Array.ConvertAll(levels, static level => $"level {level}");
            gauge.SetLabels(labels);
            LegendItem[] listed = [.. gauge.LegendItems];
            var named = unlabelled.Length == 0
                && gauge.Labels == labels
                && listed.Length == levels.Length
                && listed[^1].LabelText == labels[^1]
                && listed[^1].LineColor == colors[^1];

            gauge.ValidateData();
            gauge.SetLabels(null);
            gauge.Update(next, GaugeCases.Colored(next.Length));
            var replaced = gauge.GaugeCount == next.Length && gauge.Levels == next && gauge.Colors.Count == next.Length;
            gauge.Update(next);
            gauge.ValidateData(true);
            return named && replaced && Math.Abs(limits.Right - expected) < GaugeCases.Tolerance && gauge.ToString().Contains($"{next.Length} gauges", StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new RadialGaugePlot([1], GaugeCases.Colored(1)).Update([])).Throws<ArgumentException>();
        await Assert.That(static () => new RadialGaugePlot([1], GaugeCases.Colored(1)).Update([1, 1])).Throws<ArgumentException>();
    }

    /// <summary>Checks every setting out of its range is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_OutOfRangeAreRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 1 + 1 + 1], Gen.Int[1, GaugeCases.Largest], Gen.Bool, Drawn.Of), static input =>
        {
            var (which, excess, below) = input;
            RadialGaugePlot gauge = new([1], GaugeCases.Colored(1));
            var outside = below ? -(double)excess : 1 + (double)excess;
            switch (which)
            {
                case 0:
                {
                    gauge.MaximumAngle = below ? -excess : GaugeCases.FullTurn + excess;
                    break;
                }

                case 1:
                {
                    gauge.LabelPositionFraction = outside;
                    break;
                }

                case 1 + 1:
                {
                    gauge.SpaceFraction = outside;
                    break;
                }

                default:
                {
                    gauge.SetLabels(["one", "two"]);
                    break;
                }
            }

            try
            {
                gauge.ValidateData();
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new RadialGaugePlot([1], GaugeCases.Colored(1)) { Colors = [] }.ValidateData()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a radial gauge starts at its starting angle, with a background as strong as asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadialGaugePlot_StartsAtItsAngleOverAFadedBackground()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, PlottableSettingDrawingCases.FullTurn - 1], Gen.Int[0, 10], Drawn.Of), static input =>
        {
            var (start, tenths) = input;
            using var plot = Picture.Blank();
            var gauge = Gauge(plot, start);
            gauge.BackgroundTransparencyFraction = tenths / PlottableSettingDrawingCases.Tenth;
            var picture = Picture.Of(plot);

            var inside = PlottableSettingDrawingCases.At(picture, start + (PlottableSettingDrawingCases.QuarterTurn / PlottableSettingDrawingCases.Rounding));
            var opposite = PlottableSettingDrawingCases.At(
                picture,
                start + (PlottableSettingDrawingCases.QuarterTurn / PlottableSettingDrawingCases.Rounding) + (PlottableSettingDrawingCases.FullTurn / PlottableSettingDrawingCases.Rounding));
            var expected = byte.MaxValue * (1 - (tenths / PlottableSettingDrawingCases.Tenth));
            return inside.Green <= PlottableSettingDrawingCases.Rounding && inside.Red >= byte.MaxValue - PlottableSettingDrawingCases.Rounding
                && Math.Abs(opposite.Green - expected) <= PlottableSettingDrawingCases.Thick;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a full turn, as background or as level, is drawn whatever angle it starts at.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadialGaugePlot_DrawsAFullTurnFromAnyAngle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(Gen.Int[0, PlottableSettingDrawingCases.FullTurn - 1], Gen.Int[0, PlottableSettingDrawingCases.FullTurn - 1], Gen.Bool, Drawn.Of),
            static input =>
        {
            var (start, probe, clockwise) = input;
            using var plot = Picture.Blank();
            var gauge = Gauge(plot, start);
            gauge.MaximumAngle = PlottableSettingDrawingCases.FullTurn;
            gauge.Clockwise = clockwise;
            return PlottableSettingDrawingCases.At(Picture.Of(plot), probe).Green <= PlottableSettingDrawingCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a round cap reaches past the end of an arc and a butt cap does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadialGaugePlot_CapsEndItsArcs()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, PlottableSettingDrawingCases.FullTurn - 1], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (start, roundStart, roundEnd) = input;
            using var plot = Picture.Blank();
            var gauge = Gauge(plot, start);
            gauge.BackgroundTransparencyFraction = 0;
            gauge.StartCap = roundStart ? SKStrokeCap.Round : SKStrokeCap.Butt;
            gauge.EndCap = roundEnd ? SKStrokeCap.Round : SKStrokeCap.Butt;
            var picture = Picture.Of(plot);

            // Ten degrees is well inside the half width of the arc, which a round cap adds.
            var before = PlottableSettingDrawingCases.At(picture, start - Beyond).Green < byte.MaxValue / PlottableSettingDrawingCases.Rounding;
            var after = PlottableSettingDrawingCases.At(picture, start + PlottableSettingDrawingCases.QuarterTurn + Beyond).Green < byte.MaxValue / PlottableSettingDrawingCases.Rounding;
            return before == roundStart && after == roundEnd;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a radial gauge writes its levels in the chosen format and size, or not at all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadialGaugePlot_WritesItsLevels()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, PlottableSettingDrawingCases.FullTurn - 1], static start =>
        {
            var hidden = Written(start, false, SmallFont, "0");
            var small = Written(start, true, SmallFont, "0");
            var large = Written(start, true, LargeFont, "0");
            var longer = Written(start, true, SmallFont, "0.000");
            return hidden == 0 && small > 0 && large > small && longer > small;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
