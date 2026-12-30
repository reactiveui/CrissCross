// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LollipopPlot</c>.</summary>
public sealed partial class LollipopPlotPropertyTests
{
    /// <summary>Checks lollipops bound their points, find the nearest one as a search by hand does, and stem from their base.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LollipopPlot_StemsFromItsBaseAndFindsTheNearestPoint()
    {
        var points = Gen.Select(PlottableMeasureCases.Place, PlottableMeasureCases.Place, static (x, y) => new Coordinates(x, y)).Array[1, PlottableMeasureCases.Span];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(points, PlottableMeasureCases.Place, PlottableMeasureCases.Place, PlottableMeasureCases.Place, Gen.Bool, Drawn.Of), static input =>
        {
            var (spots, atX, atY, baseValue, sideways) = input;
            using var plot = Picture.Blank();
            var lollipop = plot.Add.Lollipop(spots);
            lollipop.BaseValue = baseValue;
            lollipop.Orientation = sideways ? Orientation.Horizontal : Orientation.Vertical;
            lollipop.Color = PlottableMeasureCases.Ink;
            lollipop.LineWidth = PlottableMeasureCases.Thick;
            var picture = Picture.Of(plot);

            var xs = Array.ConvertAll(spots, static spot => spot.X);
            var ys = Array.ConvertAll(spots, static spot => spot.Y);
            Array.Sort(xs);
            Array.Sort(ys);
            var bounds = new AxisLimits(xs[0], xs[^1], ys[0], ys[^1]);
            var (left, right) = sideways ? Drawn.Of(Math.Min(xs[0], baseValue), Math.Max(xs[^1], baseValue)) : Drawn.Of(xs[0], xs[^1]);
            var (bottom, top) = sideways ? Drawn.Of(ys[0], ys[^1]) : Drawn.Of(Math.Min(ys[0], baseValue), Math.Max(ys[^1], baseValue));

            var mouse = new Coordinates(atX, atY);
            var render = plot.RenderManager.LastRender;
            var nearest = lollipop.GetNearest(mouse, render, Picture.Side * Picture.Side);
            var column = lollipop.GetNearestX(mouse, render, Picture.Side * Picture.Side);
            var closest = double.MaxValue;
            var closestColumn = double.MaxValue;
            foreach (var spot in spots)
            {
                closest = Math.Min(closest, Math.Pow(spot.X - atX, PlottableMeasureCases.Rounding) + Math.Pow(spot.Y - atY, PlottableMeasureCases.Rounding));
                closestColumn = Math.Min(closestColumn, Math.Abs(spot.X - atX));
            }

            return lollipop.GetAxisLimits().Equals(bounds)
                && Listed(lollipop).Length == 1
                && Exactly.Same(Math.Pow(nearest.X - atX, PlottableMeasureCases.Rounding) + Math.Pow(nearest.Y - atY, PlottableMeasureCases.Rounding), closest)
                && Exactly.Same(Math.Abs(column.X - atX), closestColumn)
                && PlottableMeasureCases.Covers(picture.Find(PlottableMeasureCases.Ink), left, right, bottom, top, MarkerReach);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
