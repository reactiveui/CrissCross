// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Colormaps;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <see cref="PixelDrawing"/>.</summary>
public sealed class PixelDrawingTests
{
    /// <summary>The width of the lines drawn.</summary>
    private const float Wide = 4;

    /// <summary>The size of the markers drawn.</summary>
    private const float Large = 16;

    /// <summary>The first column and row used.</summary>
    private const int Near = 8;

    /// <summary>The last column and row used.</summary>
    private const int Far = 56;

    /// <summary>The middle column and row.</summary>
    private const int Center = (int)ScratchSurface.Middle;

    /// <summary>Checks a single pixel and a line that cannot be seen draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawLines_NothingToSee_DrawsNothing()
    {
        var single = ScratchSurface.Draw(static (canvas, paint) => PixelDrawing.DrawLines(canvas, paint, [new(Near, Near)], CreateLine()));
        var hidden = ScratchSurface.Draw(static (canvas, paint) => PixelDrawing.DrawLines(canvas, paint, [new(Near, Near), new(Far, Far)], LineStyle.None));

        await Assert.That(ScratchSurface.Ink(single)).IsEqualTo(0);
        await Assert.That(ScratchSurface.Ink(hidden)).IsEqualTo(0);
    }

    /// <summary>Checks a line is drawn through its pixels, and not across a pixel that is not a number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawLines_LeavesAGapAtMissingPixels()
    {
        var pixels = ScratchSurface.Draw(static (canvas, paint) =>
            PixelDrawing.DrawLines(canvas, paint, [new(0, Near), new(Near, Near), new(float.NaN, Near), new(Far, Near), new(ScratchSurface.Side, Near)], CreateLine()));

        await Assert.That(ScratchSurface.At(pixels, 1, Near)).IsEqualTo(SKColors.Black);
        await Assert.That(ScratchSurface.At(pixels, Center, Near)).IsEqualTo(SKColors.White);
        await Assert.That(ScratchSurface.At(pixels, ScratchSurface.Side - 1, Near)).IsEqualTo(SKColors.Black);
    }

    /// <summary>Checks markers that are hidden or have no shape draw nothing, with a color map or without.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawMarkers_NothingToSee_DrawsNothing()
    {
        MarkerStyle hidden = new(MarkerShape.FilledCircle, Large, Colors.Red) { IsVisible = false };
        var pixels = ScratchSurface.Draw((canvas, paint) =>
        {
            PixelDrawing.DrawMarkers(canvas, paint, [new(Near, Near)], hidden);
            PixelDrawing.DrawMarkers(canvas, paint, [new(Near, Near)], MarkerStyle.None);
            PixelDrawing.DrawMarkers(canvas, paint, [new(Near, Near)], hidden, new Viridis());
        });

        await Assert.That(ScratchSurface.Ink(pixels)).IsEqualTo(0);
    }

    /// <summary>Checks a color map colors the markers from its start to its end, and the style keeps its own colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawMarkers_WithAColormap_KeepsTheColorsOfTheStyle()
    {
        Viridis colormap = new();
        MarkerStyle style = new(MarkerShape.FilledSquare, Large, Colors.Red) { LineColor = Colors.Blue };
        var pixels = ScratchSurface.Draw((canvas, paint) => PixelDrawing.DrawMarkers(canvas, paint, [new(Near, Near), new(Far, Far)], style, colormap));

        await Assert.That(ScratchSurface.At(pixels, Near, Near)).IsEqualTo(colormap.GetColor(0).ToSKColor());
        await Assert.That(ScratchSurface.At(pixels, Far, Far)).IsEqualTo(colormap.GetColor(1).ToSKColor());
        await Assert.That(style.FillColor).IsEqualTo(Colors.Red);
        await Assert.That(style.LineColor).IsEqualTo(Colors.Blue);
    }

    /// <summary>Checks a custom marker is asked for each pixel, because it can look different at each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawMarkers_CustomMarker_IsAskedForEachPixel()
    {
        var places = new Pixel[Near + Near];
        for (var index = 0; index < places.Length; index++)
        {
            places[index] = new(index, index);
        }

        RecordingMarker marker = new();
        MarkerStyle style = new(MarkerShape.None, Large, Colors.Red) { CustomRenderer = marker };
        _ = ScratchSurface.Draw((canvas, paint) => PixelDrawing.DrawMarkers(canvas, paint, places, style));

        await Assert.That(marker.Places.ToArray().AsSpan().SequenceEqual(places)).IsTrue();
    }

    /// <summary>Checks a joined line follows its style: straight, across first, or up first.</summary>
    /// <param name="style">How the pixels are joined.</param>
    /// <param name="overCorner">Whether the corner above the first pixel is drawn on.</param>
    /// <param name="overMiddle">Whether the straight way between the pixels is drawn on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ConnectStyle.Straight, false, true)]
    [Arguments(ConnectStyle.StepHorizontal, false, false)]
    [Arguments(ConnectStyle.StepVertical, true, false)]
    public async Task DrawConnected_FollowsTheStyle(ConnectStyle style, bool overCorner, bool overMiddle)
    {
        var pixels = ScratchSurface.Draw((canvas, paint) =>
        {
            using var plot = new Plot();
            using var pack = new RenderPack(plot, new(0, ScratchSurface.Side, ScratchSurface.Side, 0), canvas);
            PixelDrawing.DrawConnected(pack, [new(Near, Near), new(Far, Far)], style, CreateLine(), MarkerStyle.None);
            PixelDrawing.DrawConnected(pack, [], style, CreateLine(), MarkerStyle.None);
        });

        await Assert.That(ScratchSurface.At(pixels, Near, Far - 1) != SKColors.White).IsEqualTo(overCorner);
        await Assert.That(ScratchSurface.At(pixels, Center, Center) != SKColors.White).IsEqualTo(overMiddle);
    }

    /// <summary>Makes a wide black line.</summary>
    /// <returns>The line.</returns>
    private static LineStyle CreateLine() => new() { Width = Wide, Color = Colors.Black };

    /// <summary>A marker that notes where it is asked to draw.</summary>
    private sealed class RecordingMarker : IMarker
    {
        /// <summary>Gets the places asked for.</summary>
        internal List<Pixel> Places { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle) => Places.Add(center);
    }
}
