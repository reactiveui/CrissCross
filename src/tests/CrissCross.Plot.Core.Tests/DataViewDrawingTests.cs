// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataViews;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the drawing shared by the views of a data streamer.</summary>
public sealed class DataViewDrawingTests
{
    /// <summary>The side of the drawing surface.</summary>
    private const int Side = 64;

    /// <summary>The row the segment is drawn on.</summary>
    private const int Row = 32;

    /// <summary>The line width that is easy to find.</summary>
    private const int Wide = 3;

    /// <summary>Checks a segment is drawn where its pixels are, and nowhere far from them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Draw_InksOnlyTheSegment()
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
            DataViewDrawing.Draw(pack, [[new(0, Row), new(Side, Row)]], streamer);
        }

        await Assert.That(bitmap.GetPixel(Row, Row)).IsNotEqualTo(SKColors.White);
        await Assert.That(bitmap.GetPixel(Row, 0)).IsEqualTo(SKColors.White);
    }
}
