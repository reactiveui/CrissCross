// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using SkiaSharp;
using SkiaSharp.HarfBuzz;
using static CrissCross.Plot.Core.Tests.DrawingOptionCases;
using static CrissCross.Plot.Core.Tests.DrawingPrimitiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the drawing of bitmaps, markers and plain lines.</summary>
public sealed class DrawingTests
{
    /// <summary>The width and height of the canvas.</summary>
    private const int Size = 40;

    /// <summary>The middle of the canvas.</summary>
    private const int Middle = Size / 2;

    /// <summary>The largest rounding error allowed in a part of a color.</summary>
    private const int Rounding = 2;

    /// <summary>A half transparent orange.</summary>
    private static readonly Color _translucent = new(200, 100, 50, 128);

    /// <summary>Checks a bitmap shows the colors it is given, even when they are translucent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bitmap_KeepsTranslucentColors()
    {
        using var bitmap = Drawing.BitmapFromArgbs([_translucent.ARGB, Colors.Blue.ARGB], Rounding, 1);
        var first = bitmap.GetPixel(0, 0);

        await Assert.That(first.Alpha).IsEqualTo(_translucent.Alpha);
        await Assert.That(Math.Abs(first.Red - _translucent.Red)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(first.Green - _translucent.Green)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(bitmap.GetPixel(1, 0)).IsEqualTo(SKColors.Blue);
    }

    /// <summary>Checks pixels too few to fill the bitmap are refused, so nothing is read past their end.</summary>
    /// <param name="width">The bitmap width.</param>
    /// <param name="height">The bitmap height.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Size, Size)]
    [Arguments(Rounding, Rounding)]
    [Arguments(-1, 1)]
    [Arguments(1, -1)]
    public async Task Bitmap_RefusesPixelsThatDoNotFillIt(int width, int height) =>
        await Assert.That(() => Drawing.BitmapFromArgbs([_translucent.ARGB], width, height).Dispose()).Throws<ArgumentException>();

    /// <summary>Checks a translucent heatmap cell is blended the same way by both ways of drawing.</summary>
    /// <param name="isBitmap">Whether the cells are drawn as a bitmap.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task TranslucentHeatmap_IsBlended(bool isBitmap)
    {
        const double InsideCell = 0.1;
        using var plot = new Plot();
        RectangularGrid<double> values = new([[double.NaN]]);
        var heatmap = plot.Add.Heatmap(values);
        heatmap.NaNCellColor = _translucent;
        heatmap.RenderStrategy = isBitmap ? new Heatmap.RenderStrategies.Bitmap() : new Heatmap.RenderStrategies.Rectangles();
        plot.HideAxesAndGrid();
        plot.FigureBackground.Color = Colors.White;
        plot.Axes.SetLimits(0, InsideCell, 0, InsideCell);
        using var bitmap = new SKBitmap(Size, Size);
        using var canvas = new SKCanvas(bitmap);
        plot.Render(canvas, Size, Size);
        canvas.Flush();
        var pixel = bitmap.GetPixel(Middle, Middle);
        var share = _translucent.Alpha / (double)byte.MaxValue;
        var white = byte.MaxValue * (1 - share);

        await Assert.That(Math.Abs(pixel.Red - (_translucent.Red * share) - white)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(pixel.Green - (_translucent.Green * share) - white)).IsLessThanOrEqualTo(Rounding);
        await Assert.That(Math.Abs(pixel.Blue - (_translucent.Blue * share) - white)).IsLessThanOrEqualTo(Rounding);
    }

    /// <summary>Checks markers take their colors from the colormap, and keep their own color for later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_KeepTheirColorAfterAColormap()
    {
        var style = new MarkerStyle(MarkerShape.FilledSquare, Middle) { FillColor = Colors.Red, LineColor = Colors.Blue };
        var colormap = new CrissCross.Plot.Colormaps.Grayscale();
        Pixel[] pixels = [new(0, Middle), new(Size - 1, Middle)];
        using var picture = Draw((canvas, paint) => Drawing.DrawMarkers(canvas, paint, pixels, style, colormap));

        await Assert.That(picture.GetPixel(0, Middle)).IsEqualTo(SKColors.Black);
        await Assert.That(picture.GetPixel(Size - 1, Middle)).IsEqualTo(SKColors.White);
        await Assert.That(style.FillColor).IsEqualTo(Colors.Red);
        await Assert.That(style.LineColor).IsEqualTo(Colors.Blue);
    }

    /// <summary>Checks hidden markers and markers without a shape draw nothing.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="isVisible">Whether the markers are visible.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(MarkerShape.None, true)]
    [Arguments(MarkerShape.FilledSquare, false)]
    public async Task HiddenMarkers_DrawNothing(MarkerShape shape, bool isVisible)
    {
        var style = new MarkerStyle(shape, Middle, Colors.Red) { IsVisible = isVisible };
        Pixel[] pixels = [new(Middle, Middle)];
        using var picture = Draw((canvas, paint) =>
        {
            Drawing.DrawMarkers(canvas, paint, pixels, style, new CrissCross.Plot.Colormaps.Viridis());
            Drawing.DrawMarkers(canvas, paint, pixels, style);
            Drawing.DrawMarker(canvas, paint, pixels[0], style);
        });

        await Assert.That(Array.TrueForAll(picture.Pixels, static pixel => pixel == SKColor.Empty)).IsTrue();
    }

    /// <summary>Checks a plain line is drawn with its width, and not at all without one.</summary>
    /// <param name="width">The width.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(10)]
    public async Task PlainLine_HasItsWidth(int width)
    {
        using var picture = Draw((canvas, paint) => Drawing.DrawLine(canvas, paint, new(0, Middle), new(Size, Middle), Colors.Red, width));
        var count = 0;
        for (var row = 0; row < Size; row++)
        {
            count += picture.GetPixel(Middle, row) == SKColors.Red ? 1 : 0;
        }

        await Assert.That(count).IsEqualTo(width);
    }

    /// <summary>Checks points in an array and in any other sequence give the same line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_AreTheSameFromAnySequence()
    {
        Pixel[] pixels = [new(0, 0), new(Size, Middle), new(0, Size)];
        LineStyle style = new(Rounding, Colors.Red);
        using var fromArray = Draw((canvas, paint) => Drawing.DrawLines(canvas, paint, pixels, style));
        using var fromQueue = Draw((canvas, paint) => Drawing.DrawLines(canvas, paint, new Queue<Pixel>(pixels), style));

        await Assert.That(Array.Exists(fromArray.Pixels, static pixel => pixel == SKColors.Red)).IsTrue();
        await Assert.That(fromQueue.Pixels.AsSpan().SequenceEqual(fromArray.Pixels)).IsTrue();
    }

    /// <summary>Checks a surface is saved to a file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Surface_IsSaved()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(folder.FullName, "surface.png");
            using var surface = Drawing.CreateSurface(Size, Size);
            surface.Canvas.Clear(SKColors.Red);
            Drawing.SavePng(surface, path);
            using var picture = SKBitmap.Decode(path);

            await Assert.That(picture.Width).IsEqualTo(Size);
            await Assert.That(picture.GetPixel(Middle, Middle)).IsEqualTo(SKColors.Red);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>Checks circles, hairlines, rectangles of a path and shaped text are drawn, and hidden lines are not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shapes_AreDrawnOnlyWhenVisible()
    {
        var blank = Sketch(static (_, _) => { });
        var fill = new FillStyle { Color = Colors.Red };
        Pixel middle = new(DrawingOptionCases.Size * DrawingOptionCases.Half, DrawingOptionCases.Size * DrawingOptionCases.Half);
        PixelRect rect = new(0, DrawingOptionCases.Size, DrawingOptionCases.Size, 0);
        PixelLine diagonal = new(0, 0, DrawingOptionCases.Size, DrawingOptionCases.Size);
        using var path = DrawingOptionCases.Triangle();

        var circle = Sketch((canvas, paint) => Drawing.FillCircle(canvas, middle, DrawingOptionCases.Maximum, fill, paint));
        var filled = Sketch((canvas, paint) => Drawing.FillPath(canvas, paint, path, fill, rect));
        var hair = Sketch((canvas, paint) =>
        {
            var line = new LineStyle { Hairline = true, Color = Colors.Red };
            Drawing.DrawLine(canvas, paint, diagonal, line);
        });
        var hidden = Sketch((canvas, paint) =>
        {
            var line = new LineStyle { IsVisible = false };
            var none = new FillStyle { IsVisible = false };
            Drawing.DrawLine(canvas, paint, diagonal, line);
            Drawing.DrawCircle(canvas, middle, DrawingOptionCases.Maximum, line, paint);
            Drawing.FillPath(canvas, paint, path, none, rect);
            line.Render(canvas, diagonal, paint);
        });
        var shaped = Sketch((canvas, paint) =>
        {
            paint.Color = Colors.Black;
            using var shaper = new SKShaper(paint.SKTypeface);
            Drawing.DrawShapedText(canvas, shaper, "text", middle, paint);
        });

        await Assert.That(DrawingOptionCases.Same(circle, blank)).IsFalse();
        await Assert.That(DrawingOptionCases.Same(filled, blank)).IsFalse();
        await Assert.That(DrawingOptionCases.Same(hair, blank)).IsFalse();
        await Assert.That(DrawingOptionCases.Same(hidden, blank)).IsTrue();
        await Assert.That(shaped).IsNotEmpty();
    }

    /// <summary>Checks a surface is saved as the picture that was drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedSurface_ReadsBackAtItsSize()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        using var surface = Drawing.CreateSurface(DrawingPrimitiveCases.Size, Corner);
        Drawing.SavePng(surface, path);
        using Image read = new(path);
        File.Delete(path);

        await Assert.That(read.Width).IsEqualTo(DrawingPrimitiveCases.Size);
        await Assert.That(read.Height).IsEqualTo(Corner);
    }

    /// <summary>Checks a function with no range can be asked for its range before the plot has drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FunctionRange_BeforeDrawing_IsEndless()
    {
        using var plot = new Plot();

        var function = plot.Add.Function(Math.Sin);

        await Assert.That(Drawn.Of(function.MinX, function.MaxX)).IsEqualTo(Drawn.Of(double.NegativeInfinity, double.PositiveInfinity));
    }

    /// <summary>Checks drawing fills in the width, smoothing and marks left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drawing_ShortFormsDraw()
    {
        using SKBitmap bitmap = new(SharedShortFormCases.Size, SharedShortFormCases.Size);
        using SKCanvas canvas = new(bitmap);
        using var paint = Paint.NewDisposablePaint();

        Drawing.DrawLine(canvas, paint, new(0, SharedShortFormCases.Pixels), new(SharedShortFormCases.Size, SharedShortFormCases.Pixels), Colors.Red);
        Drawing.DrawLine(
            canvas,
            paint,
            new(0, SharedShortFormCases.MarkerSize * SharedShortFormCases.Twice),
            new(
            SharedShortFormCases.Size,
            SharedShortFormCases.MarkerSize * SharedShortFormCases.Twice),
            Colors.Blue,
            SharedShortFormCases.Twice,
            false);
        Drawing.DrawDebugRectangle(canvas, paint, new(0, SharedShortFormCases.Size, SharedShortFormCases.Size, 0), null);

        await Assert.That(bitmap.GetPixel(SharedShortFormCases.Size / SharedShortFormCases.Twice, (int)SharedShortFormCases.MarkerSize * SharedShortFormCases.Twice).Blue).IsEqualTo(byte.MaxValue);
    }

    /// <summary>Draws on an empty canvas.</summary>
    /// <param name="draw">The drawing.</param>
    /// <returns>The picture.</returns>
    private static SKBitmap Draw(Action<SKCanvas, Paint> draw)
    {
        var bitmap = new SKBitmap(Size, Size);
        bitmap.Erase(SKColor.Empty);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        draw(canvas, paint);
        canvas.Flush();
        return bitmap;
    }
}
