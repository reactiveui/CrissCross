// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GridContourCases;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Pie</c>.</summary>
public sealed partial class PiePropertyTests
{
    /// <summary>Checks the pieces match those worked out from each cell alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contours_DrawEveryPieceOnce() =>
        await Assert.That(static () => Gen.Select(GridContourCases.Grids, Gen.Bool, Drawn.Of).Sample(static drawn =>
        {
            var (input, isOrdered) = drawn;
            var expected = GetExpectedPieces(input.First, input.Second, input.Third);
            List<string> actual = [];
            foreach (var contour in GetContours(input, isOrdered))
            {
                var points = contour.Path.Points;
                for (var i = 1; i < points.Count; i++)
                {
                    actual.Add(Describe(points[i - 1], points[i]));
                }
            }

            expected.Sort(StringComparer.Ordinal);
            actual.Sort(StringComparer.Ordinal);
            return expected.SequenceEqual(actual, StringComparer.Ordinal);
        })).ThrowsNothing();

    /// <summary>Checks a pie lists its slices, turns by its rotation, and keeps a square view when asked to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pie_TurnsItsSlicesAndListsThem()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(PlottableMeasureCases.Length, Gen.Int[0, 359], Gen.Int[0, PlottableMeasureCases.Span], Gen.Bool, Drawn.Of), static input =>
        {
            var (radius, degrees, padding, manage) = input;
            using var plot = Picture.Blank();
            var pie = plot.Add.Pie(
                [new PieSlice { Value = 1, FillColor = PlottableMeasureCases.Ink, LegendText = "first" }, new PieSlice { Value = 1, FillColor = PlottableMeasureCases.Other, LegendText = "second" }]);
            pie.Radius = radius;
            pie.Rotation = Angle.FromDegrees(degrees);
            pie.LineWidth = 0;
            pie.Padding = padding;
            pie.ManageAxisLimits = manage;
            var picture = Picture.Of(plot);

            // Angles run clockwise on the screen, so the middle of the first slice is a quarter turn after its start.
            var middle = Angle.FromDegrees(degrees + PlottableMeasureCases.QuarterTurn).Radians;
            var x = Math.Cos(middle) * radius / PlottableMeasureCases.Rounding;
            var y = -Math.Sin(middle) * radius / PlottableMeasureCases.Rounding;
            var limits = pie.GetAxisLimits();
            var reach = Math.Max(pie.SliceLabelDistance, radius) + padding;
            var legend = Listed(pie);
            var squared = plot.Axes.Rules.Exists(static rule => rule is AxisRules.SquareZoomOut);
            pie.UpdateAxisLimits(plot);
            pie.UpdateAxisLimits(plot);

            return picture.Shows(x, y, PlottableMeasureCases.Ink) && picture.Shows(-x, -y, PlottableMeasureCases.Other)
                && limits.Equals(new(-reach, reach, -reach, reach))
                && legend.Length == pie.Slices.Count && legend[0].LabelText == "first" && legend[1].LabelText == "second"
                && legend[0].FillStyle.Color == PlottableMeasureCases.Ink && legend[1].FillStyle.Color == PlottableMeasureCases.Other
                && squared == manage
                && plot.Axes.Rules.FindAll(static rule => rule is AxisRules.SquareZoomOut).Count == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a slice label sits at the label distance, a fraction of the radius.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pie_LabelSitsAtItsDistance()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, PlottableMeasureCases.Span], LabelSitsAt);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the label farthest from the middle, the one nearest the edge of the data area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pie_LabelAtTheRim_SitsAtItsDistance() => await Assert.That(LabelSitsAt(PlottableMeasureCases.Span)).IsTrue();

    /// <summary>Checks a pie fits its radius, explosion and labels in its limits, and draws whole, cut and ringed slices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pie_FitsAndDrawsItsSlices()
    {
        var values = Gen.Int[1, PolarSeriesCases.Maximum].Array[1, PolarSeriesCases.MaximumCount];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(values, Gen.Int[0, PolarSeriesCases.Maximum], Gen.Int[0, PolarSeriesCases.Maximum], Drawn.Of), static input =>
        {
            var (slices, explode, donut) = input;
            using var plot = new Plot();
            var pie = plot.Add.Pie(Array.ConvertAll(slices, static value => (double)value));
            pie.ExplodeFraction = explode / PolarSeriesCases.Parts;
            pie.DonutFraction = donut / PolarSeriesCases.Parts;
            var limits = pie.GetAxisLimits();
            var reach = Math.Max(pie.SliceLabelDistance, pie.Radius + pie.ExplodeFraction) + pie.Padding;
            plot.Axes.SetLimits(limits);
            var drawn = plot.GetImage(PolarSeriesCases.Size, PolarSeriesCases.Size).GetImageBytes();
            pie.IsVisible = false;
            var hidden = plot.GetImage(PolarSeriesCases.Size, PolarSeriesCases.Size).GetImageBytes();
            AxisLimits expected = new(-reach, reach, -reach, reach);
            return limits.Equals(expected) && pie.Slices.Count == slices.Length
                && !drawn.AsSpan().SequenceEqual(hidden);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Draws a one slice pie and looks for its label.</summary>
    /// <param name="tenths">The label distance, in tenths of the radius.</param>
    /// <returns><see langword="true"/> when the label is centred at that distance.</returns>
    private static bool LabelSitsAt(int tenths)
    {
        using var plot = Picture.Blank();

        // One letter, so the label stays inside the data area whatever font the system draws it with.
        var pie = plot.Add.Pie([new PieSlice { Value = 1, FillColor = PlottableMeasureCases.Ink, Label = "M" }]);
        pie.Slices[0].LabelStyle.FontSize = PlottableMeasureCases.LargeText;
        pie.Slices[0].LabelStyle.Bold = true;
        pie.Radius = PlottableMeasureCases.Span;
        pie.Rotation = Angle.FromDegrees(0);
        pie.SliceLabelDistance = tenths / PlottableMeasureCases.Tenth;
        pie.Slices[0].LabelStyle.ForeColor = PlottableMeasureCases.Other;
        pie.Slices[0].LabelStyle.Alignment = Alignment.MiddleCenter;

        // The only slice is a full turn, so its middle is half a turn round, to the left.
        var label = Picture.Of(plot).Find(PlottableMeasureCases.Other);
        var expected = Picture.Margin + ((Picture.Reach - (PlottableMeasureCases.Span * tenths / PlottableMeasureCases.Tenth)) * Picture.Unit);
        var centre = (double)(label.Second + label.Third) / PlottableMeasureCases.Rounding;
        return label.First > 0 && Math.Abs(centre - expected) <= PlottableMeasureCases.Rounding + PlottableMeasureCases.Rounding;
    }
}
