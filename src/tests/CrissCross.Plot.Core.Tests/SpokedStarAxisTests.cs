// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.StarAxes;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the frame that the rings of a star axis are drawn in.</summary>
public sealed class SpokedStarAxisTests
{
    /// <summary>The canvas is moved to the origin and turned until the scope is disposed, and the radius is a share of one unit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenRingFrame_MovesAndRestoresTheCanvas()
    {
        const int Side = 200;
        const float Turn = 90;
        const double Share = 0.25;
        const float Allowed = 1;
        using var plot = new Plot();
        plot.Axes.SetLimits(-1, 1, -1, 1);
        using var surface = Drawing.CreateSurface(Side, Side);
        plot.Render(surface.Canvas, Side, Side);
        using var rp = new RenderPack(plot, new(0, Side, Side, 0), surface.Canvas);
        var axes = new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        var origin = axes.GetPixel(Coordinates.Origin);
        var unit = Math.Min(Math.Abs(axes.GetPixelX(1) - origin.X), Math.Abs(axes.GetPixelY(1) - origin.Y));
        CircularStarAxis star = new();
        var before = surface.Canvas.TotalMatrix;
        SKMatrix inside;
        double radius;

        using (StarAxisDrawing.OpenRingFrame(star, rp, axes, Share, 1, Turn, out var found))
        {
            inside = surface.Canvas.TotalMatrix;
            radius = found;
        }

        var moved = inside.MapPoint(1, 0);
        using (Assert.Multiple())
        {
            await Assert.That(radius).IsEqualTo(unit * Share);
            await Assert.That(moved.X).IsEqualTo(origin.X).Within(Allowed);
            await Assert.That(moved.Y).IsEqualTo(origin.Y + 1).Within(Allowed);
            await Assert.That(surface.Canvas.TotalMatrix).IsEqualTo(before);
        }
    }
}
