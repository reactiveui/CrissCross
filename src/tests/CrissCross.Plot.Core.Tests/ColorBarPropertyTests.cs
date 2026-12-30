// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Panels;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisPanelCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ColorBar</c>.</summary>
public sealed partial class ColorBarPropertyTests
{
    /// <summary>Checks a color bar and a legend panel take the room they measure on their side and draw there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorBarAndLegendPanel_TakeTheirRoom()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(Gen.Int[0, AxisPanelCases.Two + 1], Gen.Int[1, AxisPanelCases.Wide], Gen.String[Gen.Char.AlphaNumeric, 1, AxisPanelCases.Kinds], Drawn.Of),
            static input =>
        {
            var (side, width, text) = input;
            var edge = (Edge)side;
            using var plot = new Plot();
            RectangularGrid<double> values = new([[0, 1], [AxisPanelCases.Two, width]]);
            var heatmap = plot.Add.Heatmap(values);
            var bar = new ColorBar(heatmap, edge) { Width = width, Label = text };
            using var paint = Paint.NewDisposablePaint();
            var size = bar.Measure(paint);
            var thickness = bar.GetPanelRect(new(AxisPanelCases.Size, AxisPanelCases.Size + AxisPanelCases.Size, AxisPanelCases.Size + AxisPanelCases.Size, AxisPanelCases.Size), size, 0, paint);
            var placed = bar.Source == heatmap && bar.Edge == edge && bar.Axis.Edge == edge && bar.IsVisible
                && bar.Label == text && bar.LabelStyle.Text == text && AxisPanelCases.Near(bar.Width, width) && size >= width
                && (edge is Edge.Left or Edge.Right ? thickness.Width : thickness.Height) >= width;
            var least = Laid(plot, bar, AxisPanelCases.Size - AxisPanelCases.Wide, float.MaxValue);
            var most = Laid(plot, bar, 0, 1);
            bar.MinimumSize = 0;
            bar.MaximumSize = float.MaxValue;
            bar.ShowDebugInformation = true;
            var drawn = Renders(plot, bar, size) && bar.ShowDebugInformation;
            bar.IsVisible = false;

            plot.Add.Marker(0, 0).LegendText = text;
            var legend = new LegendPanel(plot.Legend) { Edge = edge, Alignment = Alignment.UpperLeft, Padding = new(width) };
            var needed = legend.Measure(paint);
            legend.ShowDebugInformation = true;
            var room = Room(legend, needed, paint);
            var clamped = Laid(plot, legend, AxisPanelCases.Size - AxisPanelCases.Wide, float.MaxValue);
            var rendered = Renders(plot, legend, needed);
            var listed = legend.Legend == plot.Legend && legend.Alignment == Alignment.UpperLeft && AxisPanelCases.Near(legend.Padding.Left, width)
                && legend.IsVisible && needed > width && room && rendered && clamped;
            return placed && least && most && drawn && listed && !bar.IsVisible;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
