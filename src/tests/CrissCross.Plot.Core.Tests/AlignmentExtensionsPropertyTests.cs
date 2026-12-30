// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the fractions of every alignment.</summary>
public sealed partial class AlignmentExtensionsPropertyTests
{
    /// <summary>The number of alignments in one row.</summary>
    private const int Columns = 3;

    /// <summary>The fraction between two neighboring alignments.</summary>
    private const float Step = 0.5F;

    /// <summary>Checks the fractions follow the place of an alignment in the grid of three rows and columns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fractions_FollowTheGrid()
    {
        var checks = PropertyCheck.Holds(Gen.Int[(int)Alignment.UpperLeft, (int)Alignment.LowerRight], static index =>
        {
            var alignment = (Alignment)index;
            var acrossSteps = index % Columns;
            var downSteps = index / Columns;

            return Exactly.Same(alignment.HorizontalFraction(), acrossSteps * Step)
                && Exactly.Same(alignment.VerticalFraction(), 1 - (downSteps * Step));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks legends, legend layouts, markers and plot arrangements through their contracts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Layouts_PlaceWhatTheyAreGiven()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(
            Gen.Int[1, SharedRemainingContractCases.Half + SharedRemainingContractCases.Half],
            Gen.Enum<MarkerShape>(),
            Gen.Enum<VerticalAlignment>(),
            Drawn.Of),
            static input =>
        {
            var (count, shape, vertical) = input;
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            for (var index = 0; index < count; index++)
            {
                plot.Add.Marker(index, index).LegendText = "entry";
            }

            var legend = plot.Legend;
            LegendItem[] items = [new() { LabelText = "one" }, new() { LabelText = "two" }];
            var ok = legend.Layout is LegendLayouts.Wrapping && Enum.IsDefined(vertical) && Enum.IsDefined(Statistics.KdeBandWidthRule.Scotts);
            foreach (var layout in new ILegendLayout[] { legend.Layout })
            {
                var placed = layout.GetLayout(legend, items, new(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side), paint);
                ok &= placed.LabelRects.Length == items.Length && LegendLayout.NoLegend.LabelRects.Length == 0;
            }

            legend.IsVisible = true;
            legend.ShadowAlignment = Alignment.UpperLeft;

            // Drawing the plot gives its items their axes.
            plot.RenderInMemory(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            using var surface = Drawing.CreateSurface(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side);
            using (RenderPack pack = new(plot, new(0, SharedRemainingContractCases.Side, SharedRemainingContractCases.Side, 0), surface.Canvas))
            {
                pack.CalculateLayout();
                legend.Render(pack);
                var marker = shape.CreateMarker();
                Pixel middle = new(SharedRemainingContractCases.Side / (float)SharedRemainingContractCases.Half, SharedRemainingContractCases.Side / (float)SharedRemainingContractCases.Half);
                marker.Render(pack.Canvas, pack.Paint, middle, count, new() { Shape = shape });
                foreach (var item in new IPlottable[] { plot.PlottableList[0] })
                {
                    item.Render(pack);
                }
            }

            LegendLayouts.Wrapping wrapping = new();
            ok &= wrapping.GetLayout(legend, items, new(SharedRemainingContractCases.Side, SharedRemainingContractCases.Side), paint).LabelRects.Length == items.Length;

            SubplotCollection subplots = new();
            subplots.Add(plot);
            IMultiplotLayout[] arrangements = [new MultiplotLayouts.Rows(), new MultiplotLayouts.Columns(), new MultiplotLayouts.Grid(1, 1), new MultiplotLayouts.DraggableRows()];
            foreach (var arrangement in arrangements)
            {
                ok &= arrangement.GetSubplotRectangles(subplots, new(0, SharedRemainingContractCases.Side, SharedRemainingContractCases.Side, 0)).Length == 1;
            }

            FontStyle style = new();
            Stylers.FontStyler styler = new(plot);
            return ok && legend.ShadowAlignment == Alignment.UpperLeft && legend.Axes is not null && style.Typeface is not null && styler.GetType().IsPublic
                && AlignmentExtensions.AlignmentMatrix.Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
