// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using PlottablesMarkers = CrissCross.Plot.Plottables.Markers;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Markers</c>.</summary>
public sealed partial class MarkersPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PlottablesMarkers>(PlottablesMarkersCases.ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a filled band, markers, scatter and vector items keep the data and styles they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Series_KeepTheirDataAndStyle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Gen.Bool, Drawn.Of), static input =>
        {
            var (x, y, mapped) = input;
            using var plot = new Plot();
            double[] across = [x, y];
            var fill = plot.Add.FillY(across, across, across);
            fill.SetDataSource([new(x, y + 1, y), new(x + 1, y + PlottableMemberCases.Two, y)]);
            var first = fill.GetAxisLimits();
            fill.SetDataSource([x, x + PlottableMemberCases.Few], static value => new(value, value + 1D, value));
            var second = fill.GetAxisLimits();

            IColormap? colormap = mapped ? new Colormaps.Viridis() : null;
            var markers = plot.Add.Markers(new double[] { x }, new double[] { y });
            markers.Colormap = colormap;
            var scatter = plot.Add.Scatter(new double[] { x, x + 1 }, new double[] { y, y });
            PathStrategies.CubicSpline curve = new();
            scatter.PathStrategy = curve;
            List<RootedCoordinateVector> vectors = [new(new(x, y), new(1, 1))];
            var field = plot.Add.VectorField(vectors);
            field.Colormap = colormap;
            field.ArrowStyle = new() { LineWidth = x };
            double[] heights = [y, y + 1];
            var lollipop = plot.Add.Lollipop(heights);
            plot.Axes.SetLimits(0, PlottableMemberCases.Largest + PlottableMemberCases.Largest, 0, PlottableMemberCases.Largest + PlottableMemberCases.Largest);
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            var details = plot.RenderManager.LastRender;
            Coordinates point = new(1, y + 1);
            return PlottableMemberCases.Near(first.Top, y + PlottableMemberCases.Two) && PlottableMemberCases.Near(first.Left, x)
                && PlottableMemberCases.Near(second.Top, x + PlottableMemberCases.Few + 1) && PlottableMemberCases.Near(second.Right, x + PlottableMemberCases.Few)
                && markers.Data.GetScatterPoints().Count == 1 && markers.Colormap == colormap
                && scatter.Data.GetScatterPoints().Count == PlottableMemberCases.Two && scatter.PathStrategy == curve
                && field.Colormap == colormap && PlottableMemberCases.Near(field.ArrowStyle.LineWidth, x)
                && lollipop.GetNearest(point, details).Index == 1 && lollipop.GetNearest(point, details, PlottableMemberCases.Size).Index == 1
                && lollipop.GetNearestX(point, details).Index == 1 && lollipop.GetNearestX(point, details, PlottableMemberCases.Size).Index == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
