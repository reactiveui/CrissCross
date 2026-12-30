// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Phasor</c>.</summary>
public sealed partial class PhasorPropertyTests
{
    /// <summary>Checks the arrow shortcuts of phasors and vector fields are their arrow styles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Phasor_AndVectorField_ShortcutsAreTheirArrowStyles()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            using var plot = new Plot();
            var phasor = plot.Add.Phasor();
            var field = plot.Add.VectorField([]);
            var turn = phasor.ArrowStyle;
            var arm = field.ArrowStyle;
            var anchor = v.Flags.First ? ArrowAnchor.Center : ArrowAnchor.Tip;
            return PlottableAliasCases.Same(new(() => phasor.ArrowLineColor, x => phasor.ArrowLineColor = x), new(() => turn.LineStyle.Color, x => turn.LineStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => phasor.ArrowFillColor, x => phasor.ArrowFillColor = x), new(() => turn.FillStyle.Color, x => turn.FillStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => phasor.ArrowLineWidth, x => phasor.ArrowLineWidth = x), new(() => turn.LineStyle.Width, x => turn.LineStyle.Width = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => phasor.ArrowMinimumLength, x => phasor.ArrowMinimumLength = x), new(() => turn.MinimumLength, x => turn.MinimumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => phasor.ArrowMaximumLength, x => phasor.ArrowMaximumLength = x), new(() => turn.MaximumLength, x => turn.MaximumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => phasor.ArrowWidth, x => phasor.ArrowWidth = x), new(() => turn.ArrowWidth, x => turn.ArrowWidth = x), v.Sizes)
                && PlottableAliasCases.Same(
                new(() => phasor.ArrowheadAxisLength, x => phasor.ArrowheadAxisLength = x),
                new(() => turn.ArrowheadAxisLength, x => turn.ArrowheadAxisLength = x),
                v.Sizes)
                && PlottableAliasCases.Same(new(() => phasor.ArrowAnchor, x => phasor.ArrowAnchor = x), new(() => turn.Anchor, x => turn.Anchor = x), Drawn.Of(anchor, ArrowAnchor.Tail))
                && PlottableAliasCases.Same(new(() => field.ArrowLineColor, x => field.ArrowLineColor = x), new(() => arm.LineStyle.Color, x => arm.LineStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => field.ArrowFillColor, x => field.ArrowFillColor = x), new(() => arm.FillStyle.Color, x => arm.FillStyle.Color = x), v.Colors)
                && PlottableAliasCases.Same(new(() => field.ArrowLineWidth, x => field.ArrowLineWidth = x), new(() => arm.LineStyle.Width, x => arm.LineStyle.Width = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowMinimumLength, x => field.ArrowMinimumLength = x), new(() => arm.MinimumLength, x => arm.MinimumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowMaximumLength, x => field.ArrowMaximumLength = x), new(() => arm.MaximumLength, x => arm.MaximumLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowWidth, x => field.ArrowWidth = x), new(() => arm.ArrowWidth, x => arm.ArrowWidth = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowheadAxisLength, x => field.ArrowheadAxisLength = x), new(() => arm.ArrowheadAxisLength, x => arm.ArrowheadAxisLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowheadLength, x => field.ArrowheadLength = x), new(() => arm.ArrowheadLength, x => arm.ArrowheadLength = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowheadWidth, x => field.ArrowheadWidth = x), new(() => arm.ArrowheadWidth, x => arm.ArrowheadWidth = x), v.Sizes)
                && PlottableAliasCases.Same(new(() => field.ArrowAnchor, x => field.ArrowAnchor = x), new(() => arm.Anchor, x => arm.Anchor = x), Drawn.Of(anchor, ArrowAnchor.Tail));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks phasor labels sit a share of the view beyond their arrows, turned by an arc length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Phasor_PaddingPlacesItsLabels()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[2, 5], Gen.Int[1, 4], Drawn.Of), static input =>
        {
            var (radius, steps) = input;
            var fraction = steps / (PlottableSettingDrawingCases.Tenth * PlottableSettingDrawingCases.Tenth) * PlottableSettingDrawingCases.Rounding;
            var arc = steps / (PlottableSettingDrawingCases.Rounding * 1.0);
            var near = PlottableSettingDrawingCases.Label(radius, 0, 0);
            var further = PlottableSettingDrawingCases.Label(radius, fraction, 0);
            var turned = PlottableSettingDrawingCases.Label(radius, 0, arc);

            var shift = fraction * (Picture.Reach + Picture.Reach) * Picture.Unit;
            var angle = arc / radius;
            var pixels = radius * Picture.Unit;
            return Math.Abs(further.First - near.First - shift) <= PlottableSettingDrawingCases.Rounding && Math.Abs(further.Second - near.Second) <= PlottableSettingDrawingCases.Rounding
                && Math.Abs(turned.First - near.First - (pixels * (Math.Cos(angle) - 1))) <= PlottableSettingDrawingCases.Rounding
                && Math.Abs(near.Second - turned.Second - (pixels * Math.Sin(angle))) <= PlottableSettingDrawingCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks phasor limits hold every tip and the centre, and arrows are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Phasor_HoldsAndDrawsItsArrows()
    {
        var points = Gen.Select(Gen.Int[0, PolarSeriesCases.Maximum], Gen.Int[0, PolarSeriesCases.Turn], Drawn.Of).Array[0, PolarSeriesCases.MaximumCount];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(points, Gen.Int[0, PolarSeriesCases.MaximumCount], Gen.Int[0, PolarSeriesCases.Maximum], Drawn.Of), static input =>
        {
            var (polar, labels, offset) = input;
            using var plot = new Plot();
            var phasor = plot.Add.Phasor(Array.ConvertAll(polar, static p => new PolarCoordinates(p.First, Angle.FromDegrees(p.Second))));
            phasor.ArrowOffset = offset;
            for (var i = 0; i < labels; i++)
            {
                phasor.Labels.Add("arrow");
            }

            var limits = phasor.GetAxisLimits();
            plot.Axes.SetLimits(-PolarSeriesCases.Maximum, PolarSeriesCases.Maximum, -PolarSeriesCases.Maximum, PolarSeriesCases.Maximum);
            var drawn = plot.GetImage(PolarSeriesCases.Size, PolarSeriesCases.Size).GetImageBytes();
            phasor.IsVisible = false;
            var hidden = plot.GetImage(PolarSeriesCases.Size, PolarSeriesCases.Size).GetImageBytes();
            var holds = polar.Length == 0
                ? limits.Equals(AxisLimits.NoLimits)
                : phasor.Points.TrueForAll(point => limits.Contains(point.ToCartesian())) && limits.Contains(Coordinates.Origin);
            var visible = Array.Exists(polar, static p => p.First > 0);
            return holds && (!visible || !drawn.AsSpan().SequenceEqual(hidden));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
