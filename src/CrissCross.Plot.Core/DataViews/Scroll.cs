// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.DataViews;

/// <summary>Renders streamed data as a scrolling plot.</summary>
[System.Diagnostics.DebuggerDisplay("Scroll: {Streamer}")]
public class Scroll : IDataStreamerView
{
    /// <summary>The minimum number of samples required to draw a segment.</summary>
    private const int MinimumSampleCount = 2;

    /// <summary>Whether newly added values appear on the right.</summary>
    private readonly bool _newOnRight;

    /// <summary>Initializes a new instance of the <see cref="Scroll"/> class.</summary>
    /// <param name="streamer">The data streamer to render.</param>
    /// <param name="newOnRight">Whether new values appear on the right.</param>
    public Scroll(DataStreamer streamer, bool newOnRight)
    {
        Streamer = streamer;
        _newOnRight = newOnRight;
    }

    /// <summary>Gets the data streamer rendered by this view.</summary>
    public DataStreamer Streamer { get; }

    /// <summary>Renders the visible streamed data.</summary>
    /// <param name="rp">The render pack to draw into.</param>
    public void Render(RenderPack rp)
    {
        using var pixels = RentPixels();
        DataViewDrawing.Draw(rp, pixels.Pixels, Streamer);
    }

    /// <summary>Gets the pixel segments representing the current buffer contents.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <returns>The pixel segments to draw.</returns>
    public IReadOnlyList<Pixel[]> GetSegments(RenderPack rp)
    {
        using var pixels = RentPixels();
        return pixels.Count == 0 ? [] : [pixels.Pixels.ToArray()];
    }

    /// <summary>Places the values on the plot from left to right.</summary>
    /// <returns>The pixels, or none when there are too few values to draw a line.</returns>
    private RentedPixels RentPixels()
    {
        var data = Streamer.Data;
        var capacity = data.Length;
        var sampleCount = Math.Min(data.CountTotal, capacity);
        if (sampleCount < MinimumSampleCount)
        {
            return RentedPixels.Rent(0);
        }

        // A full buffer starts at the value that is replaced next.
        var oldestIndex = sampleCount == capacity ? data.NextIndex : 0;
        var horizontalShift = _newOnRight ? capacity - sampleCount : 0;
        var rented = RentedPixels.Rent(sampleCount);
        var pixels = rented.Pixels;
        for (int screenIndex = 0; screenIndex < sampleCount; screenIndex++)
        {
            var valueIndex = _newOnRight ? screenIndex : sampleCount - 1 - screenIndex;
            var horizontalCoordinate = ((screenIndex + horizontalShift) * data.SamplePeriod) + data.OffsetX;
            var verticalCoordinate = data.Data[(oldestIndex + valueIndex) % capacity] + data.OffsetY;
            pixels[screenIndex] = new(
                Streamer.Axes.GetPixelX(horizontalCoordinate),
                Streamer.Axes.GetPixelY(verticalCoordinate));
        }

        return rented;
    }
}
