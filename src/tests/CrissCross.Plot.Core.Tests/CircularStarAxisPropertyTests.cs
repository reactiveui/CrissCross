// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.RenderCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CircularStarAxis</c>.</summary>
public sealed class CircularStarAxisPropertyTests
{
    /// <summary>Checks every star axis draws its rings and spokes in its line style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StarAxes_Draw()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[FewestSpokes, MostSpokes], static spokes =>
        {
            using var plot = new Plot();
            var axes = plot.Add.Marker(0, 0).Axes;
            plot.Axes.SetLimits(-RenderCases.View, RenderCases.View, -RenderCases.View, RenderCases.View);
            axes.XAxis = plot.Axes.Bottom;
            axes.YAxis = plot.Axes.Left;

            // Positions are worked out from the data area of the last drawing.
            plot.RenderInMemory(RenderCases.Side, RenderCases.Side);
            ISpokedStarAxis[] spoked =[new StarAxes.CircularStarAxis(), new StarAxes.PolygonalStarAxis()];
            var ok = true;
            foreach (var axis in spoked)
            {
                axis.LineStyle = new() { Color = Colors.Black, Width = SpokeWidth };
                ok &= RenderCases.Near(axis.LineStyle.Width, SpokeWidth) && RenderCases.Marks(plot, pack => axis.RenderSpokes(pack, axes, RenderCases.View, spokes, 0));
            }

            foreach (var axis in new IStarAxis[] { spoked[0], spoked[1] })
            {
                ok &= axis.LineStyle.IsVisible && RenderCases.Marks(plot, pack => axis.Render(pack, axes, RenderCases.View, spokes, 0));
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
