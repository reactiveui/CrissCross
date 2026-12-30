// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.StarAxes;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SquarePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks drawing star axes of generated spoke counts.</summary>
public sealed partial class StarAxisDrawingPropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Side = 200;

    /// <summary>Verifies a chart with any number of spokes can be drawn and leaves a picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Radar_AnySpokes_Draws()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, 12], static spokes =>
        {
            using var plot = new Plot();
            var values = new double[spokes];
            Array.Fill(values, 1);
            _ = plot.Add.Radar([values]);

            return plot.GetImage(Side, Side).GetImageBytes().Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the radius is the asked share of a unit, and the canvas is restored, for any share and turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenRingFrame_ScalesTheRadiusAndRestores() =>
        await Assert.That(PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Double[0D, 3D], Gen.Float[-720F, 720F], Drawn.Of), static input =>
        {
            var (share, turn) = input;
            using var plot = DrawSquare();
            using var surface = Drawing.CreateSurface(Side, Side);
            using var rp = new RenderPack(plot, new(0, Side, Side, 0), surface.Canvas);
            var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
            var unit = Math.Abs(axes.GetPixelX(1) - axes.GetPixelX(0));
            var before = surface.Canvas.TotalMatrix;
            CircularStarAxis star = new();
            double radius;
            using (StarAxisDrawing.OpenRingFrame(star, rp, axes, share, 1, turn, out var found))
            {
                radius = found;
            }

            return radius.CompareTo(unit * share) == 0 && surface.Canvas.TotalMatrix == before;
        })).IsGreaterThan(0);
}
