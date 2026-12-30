// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.AxisPanels;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests drawing the frame and ticks of an axis.</summary>
public sealed class AxisDrawingTests
{
    /// <summary>The side of the drawing surface.</summary>
    private const int Side = 64;

    /// <summary>The middle of the surface.</summary>
    private const int Middle = 32;

    /// <summary>The first edge of the panel.</summary>
    private const int Near = 16;

    /// <summary>The second edge of the panel.</summary>
    private const int Far = 48;

    /// <summary>The line width that is easy to find.</summary>
    private const float Wide = 3;

    /// <summary>The length of a major tick.</summary>
    private const float MajorLength = 8;

    /// <summary>The length of a minor tick.</summary>
    private const float MinorLength = 2;

    /// <summary>A distance along a tick that only a major tick reaches.</summary>
    private const int MajorReach = 6;

    /// <summary>The pixel of the minor tick along its axis.</summary>
    private const int MinorAt = 24;

    /// <summary>The position of the major tick on the axis, which is the middle of the panel.</summary>
    private const double MajorPosition = 0.5;

    /// <summary>The position of the minor tick on the axis.</summary>
    private const double MinorPosition = 0.25;

    /// <summary>Checks the frame is on the side of the panel that faces the data, and nowhere on the opposite side.</summary>
    /// <param name="edge">The edge of the axis.</param>
    /// <param name="inkX">A column the line crosses.</param>
    /// <param name="inkY">A row the line crosses.</param>
    /// <param name="bareX">The column of the opposite side.</param>
    /// <param name="bareY">The row of the opposite side.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Edge.Left, Far, Middle, Near, Middle)]
    [Arguments(Edge.Right, Near, Middle, Far, Middle)]
    [Arguments(Edge.Bottom, Middle, Near, Middle, Far)]
    [Arguments(Edge.Top, Middle, Far, Middle, Near)]
    public async Task DrawFrame_DrawsTheSideFacingTheData(Edge edge, int inkX, int inkY, int bareX, int bareY)
    {
        using var plot = new Plot();
        using SKBitmap bitmap = new(Side, Side);
        bitmap.Erase(SKColors.White);
        using (SKCanvas canvas = new(bitmap))
        {
            using var pack = new RenderPack(plot, new(0, Side, Side, 0), canvas);
            AxisDrawing.DrawFrame(pack, new(Near, Far, Far, Near), edge, new() { Width = Wide, Color = Colors.Black });
        }

        await Assert.That(bitmap.GetPixel(inkX, inkY)).IsNotEqualTo(SKColors.White);
        await Assert.That(bitmap.GetPixel(bareX, bareY)).IsEqualTo(SKColors.White);
    }

    /// <summary>Checks major ticks reach further from the frame than minor ticks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawTicks_UsesTheStyleOfEachKindOfTick()
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(0, 1, 0, 1);
        using SKBitmap bitmap = new(Side, Side);
        bitmap.Erase(SKColors.White);
        using (SKCanvas canvas = new(bitmap))
        {
            using var pack = new RenderPack(plot, new(0, Side, Side, 0), canvas);
            AxisDrawing.DrawTicks(
                pack,
                new() { IsVisible = false },
                new(Near, Far, Far, Near),
                [Tick.Major(MajorPosition, "a"), Tick.Minor(MinorPosition)],
                plot.Axes.Bottom,
                new() { Length = MajorLength, Width = Wide, Color = Colors.Black },
                new() { Length = MinorLength, Width = Wide, Color = Colors.Black });
        }

        using (Assert.Multiple())
        {
            await Assert.That(bitmap.GetPixel(Middle, Near + MajorReach)).IsNotEqualTo(SKColors.White);
            await Assert.That(bitmap.GetPixel(MinorAt, Near)).IsNotEqualTo(SKColors.White);
            await Assert.That(bitmap.GetPixel(MinorAt, Near + MajorReach)).IsEqualTo(SKColors.White);
        }
    }

    /// <summary>Verifies absent arguments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () => AxisDrawing.DrawFrame(null!, default, Edge.Left, new())).Throws<ArgumentNullException>();
            await Assert.That(static () => AxisDrawing.DrawTicks(null!, new(), default, [], null!, new(), new())).Throws<ArgumentNullException>();
        }
    }
}
