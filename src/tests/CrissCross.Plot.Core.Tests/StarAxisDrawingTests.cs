// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.StarAxes;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests drawing the spokes and rings of a star axis.</summary>
public sealed class StarAxisDrawingTests
{
    /// <summary>The side of the drawing surface.</summary>
    private const int Side = 64;

    /// <summary>The pixel of the origin.</summary>
    private const int Middle = 32;

    /// <summary>The length of a spoke in pixels.</summary>
    private const double Length = 20;

    /// <summary>A pixel along a spoke, measured from the origin in each direction.</summary>
    private const int Along = 10;

    /// <summary>The width of a spoke that is easy to find.</summary>
    private const float Wide = 2;

    /// <summary>The number of spokes.</summary>
    private const int Spokes = 4;

    /// <summary>The turn that puts a spoke on the horizontal.</summary>
    private const float HalfSweep = 45;

    /// <summary>The share of a unit the rings reach.</summary>
    private const double Share = 0.5;

    /// <summary>The radius that share gives, in pixels.</summary>
    private const double Radius = 16;

    /// <summary>Checks the spokes start half a sweep round, and turn with the rotation.</summary>
    /// <param name="rotation">The rotation in degrees.</param>
    /// <param name="inkX">A column a spoke crosses.</param>
    /// <param name="inkY">A row a spoke crosses.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0F, Middle + Along, Middle + Along)]
    [Arguments(HalfSweep, Middle + Along, Middle)]
    public async Task RenderSpokes_SpreadsSpokesAroundTheOrigin(float rotation, int inkX, int inkY)
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(-1, 1, -1, 1);
        using SKBitmap bitmap = new(Side, Side);
        bitmap.Erase(SKColors.White);
        using (SKCanvas canvas = new(bitmap))
        {
            using var pack = new RenderPack(plot, new(0, Side, Side, 0), canvas);
            var axes = SquareAxes(plot);
            StarAxisDrawing.RenderSpokes(pack, axes, new() { Width = Wide, Color = Colors.Black }, Length, Spokes, rotation);
        }

        await Assert.That(bitmap.GetPixel(inkX, inkY)).IsNotEqualTo(SKColors.White);
        await Assert.That(bitmap.GetPixel(inkX, Middle - Along - Along - Along)).IsEqualTo(SKColors.White);
    }

    /// <summary>Checks the ring frame is centred on the origin, sized from a unit and undone when closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenRingFrame_MovesTheCanvasToTheOrigin()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(-1, 1, -1, 1);
        using SKBitmap bitmap = new(Side, Side);
        using SKCanvas canvas = new(bitmap);
        using var pack = new RenderPack(plot, new(0, Side, Side, 0), canvas);

        var frame = StarAxisDrawing.OpenRingFrame(new CircularStarAxis(), pack, SquareAxes(plot), Share, Spokes, 0, out var radius);
        var inside = canvas.TotalMatrix.TransX;
        frame.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(radius).IsEqualTo(Radius);
            await Assert.That(inside).IsEqualTo(Middle);
            await Assert.That(canvas.TotalMatrix.TransX).IsEqualTo(0F);
        }
    }

    /// <summary>Verifies absent arguments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () => StarAxisDrawing.RenderSpokes(null!, new Axes(), new(), 1, 1, 0)).Throws<ArgumentNullException>();
            await Assert.That(static () => StarAxisDrawing.OpenRingFrame(null!, null!, new Axes(), 1, 1, 0, out _)).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Gets the main axes of a plot over a data area that fills the surface.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The axes.</returns>
    private static Axes SquareAxes(Plot plot) =>
        new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left, DataRect = new(0, Side, Side, 0) };
}
