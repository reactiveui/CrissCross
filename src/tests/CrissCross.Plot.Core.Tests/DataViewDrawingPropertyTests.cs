// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataViews;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for the drawing shared by the views of a data streamer.</summary>
public sealed class DataViewDrawingPropertyTests
{
    /// <summary>The side of the drawing surface.</summary>
    private const int Side = 32;

    /// <summary>The line width that is easy to find.</summary>
    private const int Wide = 3;

    /// <summary>The rows kept clear of the edges.</summary>
    private const int Margin = 4;

    /// <summary>Checks every segment is drawn on its own row, and a single pixel is not drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Draw_InksEverySegment()
    {
        var checks = PropertyCheck.Holds(Gen.Int[Margin, Side - Margin], static row =>
        {
            using var plot = new Plot();
            var streamer = plot.Add.DataStreamer(Wide);
            streamer.LineStyle.Width = Wide;
            streamer.LineStyle.Color = Colors.Black;
            using SKBitmap bitmap = new(Side, Side);
            bitmap.Erase(SKColors.White);
            using (SKCanvas canvas = new(bitmap))
            {
                using var pack = new RenderPack(plot, new(0, Side, Side, 0), canvas);
                DataViewDrawing.Draw(pack, [new(0, row), new(Side, row)], streamer);
                DataViewDrawing.Draw(pack, [new(0, 1), new(Side, 1)], streamer);
                streamer.MarkerStyle = new(MarkerShape.FilledCircle, Wide, Colors.Black);
                DataViewDrawing.Draw(pack, [new(Side - Margin, Side - 1)], streamer);
            }

            return bitmap.GetPixel(Side / Wide, row) != SKColors.White && bitmap.GetPixel(Side / Wide, 1) != SKColors.White
                && bitmap.GetPixel(Side - Margin, Side - 1) == SKColors.White;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
