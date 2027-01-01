// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.DataViews;

    /// <summary>Renders streamed data with a wiping transition.</summary>
[System.Diagnostics.DebuggerDisplay("Wipe: {Streamer}")]
public class Wipe : IDataStreamerView
{
    /// <summary>The maximum number of segments returned by this view.</summary>
    private const int MaximumSegmentCount = 2;

    /// <summary>Whether the wipe proceeds from right to left.</summary>
    private readonly bool _wipeRight;

    /// <summary>Initializes a new instance of the <see cref="Wipe"/> class.</summary>
    /// <param name="streamer">The data streamer to render.</param>
    /// <param name="wipeRight">Whether the wipe proceeds from the right.</param>
    public Wipe(DataStreamer streamer, bool wipeRight)
    {
        Streamer = streamer;
        _wipeRight = wipeRight;
    }

    /// <summary>Gets the data streamer rendered by this view.</summary>
    public DataStreamer Streamer { get; }

    /// <summary>Gets or sets the fraction of the display left blank during the wipe.</summary>
    public double BlankFraction { get; set; }

    /// <summary>Renders the visible streamed data.</summary>
    /// <param name="rp">The render pack to draw into.</param>
    public void Render(RenderPack rp)
    {
        using var rented = RentedPixels.Rent(Streamer.Data.Data.Length);
        var (first, second) = PlaceParts(rented.Pixels);
        DataViewDrawing.Draw(rp, rented.Pixels.Slice(first.Start, first.Length), Streamer);
        DataViewDrawing.Draw(rp, rented.Pixels.Slice(second.Start, second.Length), Streamer);
    }

    /// <summary>Gets the pixel segments representing the current buffer contents.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <returns>The pixel segments to draw.</returns>
    public IReadOnlyList<Pixel[]> GetSegments(RenderPack rp)
    {
        using var rented = RentedPixels.Rent(Streamer.Data.Data.Length);
        var (first, second) = PlaceParts(rented.Pixels);
        List<Pixel[]> segments = [with(capacity: MaximumSegmentCount)];
        AddVisibleSegment(segments, rented.Pixels.Slice(first.Start, first.Length));
        AddVisibleSegment(segments, rented.Pixels.Slice(second.Start, second.Length));
        return segments;
    }

    /// <summary>Adds a segment when it contains enough points to draw.</summary>
    /// <param name="segments">The ordered segment list.</param>
    /// <param name="pixels">The candidate segment.</param>
    private static void AddVisibleSegment(List<Pixel[]> segments, ReadOnlySpan<Pixel> pixels)
    {
        if (pixels.Length <= 1)
        {
            return;
        }

        segments.Add(pixels.ToArray());
    }

    /// <summary>Places every value on the plot, and finds the two parts on either side of the newest value.</summary>
    /// <param name="pixels">Receives a pixel for each value.</param>
    /// <returns>The parts in drawing order. The part hidden by the blank region is left out.</returns>
    private WipeParts PlaceParts(Span<Pixel> pixels)
    {
        var data = Streamer.Data;
        var maximumHorizontalCoordinate = (pixels.Length * data.SamplePeriod) + data.OffsetX;
        for (int i = 0; i < pixels.Length; i++)
        {
            var horizontalCoordinate = (i * data.SamplePeriod) + data.OffsetX;
            var displayedCoordinate = _wipeRight ? horizontalCoordinate : maximumHorizontalCoordinate + data.OffsetX - horizontalCoordinate;
            pixels[i] = new(
                Streamer.Axes.GetPixelX(displayedCoordinate),
                Streamer.Axes.GetPixelY(data.Data[i] + data.OffsetY));
        }

        // The blank region hides the oldest values first, and then the newest ones.
        var newestCount = data.NextIndex;
        var oldestCount = pixels.Length - newestCount;
        var blankCount = BlankFraction > 0 ? (int)(BlankFraction * data.Length) : 0;
        var hiddenOldest = Math.Min(blankCount, oldestCount);
        var hiddenNewest = Math.Min(blankCount - hiddenOldest, newestCount);
        PixelPart newest = new(hiddenNewest, newestCount - hiddenNewest);
        PixelPart oldest = new(newestCount + hiddenOldest, oldestCount - hiddenOldest);
        if (_wipeRight)
        {
            return new(oldest, newest);
        }

        pixels.Slice(newest.Start, newest.Length).Reverse();
        pixels.Slice(oldest.Start, oldest.Length).Reverse();
        return new(newest, oldest);
    }

    /// <summary>A run of pixels in a buffer.</summary>
    /// <param name="Start">The place of the first pixel.</param>
    /// <param name="Length">The number of pixels.</param>
    private readonly record struct PixelPart(int Start, int Length);

    /// <summary>The two parts of a wiped line, in drawing order.</summary>
    /// <param name="First">The part drawn first.</param>
    /// <param name="Second">The part drawn second.</param>
    private readonly record struct WipeParts(PixelPart First, PixelPart Second);
}
