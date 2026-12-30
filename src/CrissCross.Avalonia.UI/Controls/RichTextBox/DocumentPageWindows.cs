// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Chooses the paragraphs that each sheet lays out. A paragraph wraps the same way wherever it starts, so a sheet needs
/// only the paragraphs it shows, with one more on each side for moving between lines.
/// </summary>
internal static class DocumentPageWindows
{
    /// <summary>Finds the paragraphs that start a measured line, in document order.</summary>
    /// <param name="segments">The segments of the whole document.</param>
    /// <param name="lines">The measured lines of the whole document.</param>
    /// <returns>The places where a window can start or end. The first is the start of the document.</returns>
    internal static List<Boundary> FindBoundaries(IReadOnlyList<TextSegment> segments, IReadOnlyList<DocumentPageLayout.MeasuredLine> lines)
    {
        var boundaries = new List<Boundary> { new(0, 0, 0) };
        var line = 0;
        var top = 0.0;
        for (var index = 1; index < segments.Count; index++)
        {
            if (!segments[index - 1].IsParagraphBreak)
            {
                continue;
            }

            var offset = segments[index].StartIndex;
            for (; line < lines.Count && lines[line].Start < offset; line++)
            {
                top += lines[line].Height;
            }

            if (line < lines.Count && lines[line].Start == offset)
            {
                boundaries.Add(new(index, offset, top));
            }
        }

        return boundaries;
    }

    /// <summary>Chooses the window of one sheet.</summary>
    /// <param name="boundaries">The result of <see cref="FindBoundaries"/>.</param>
    /// <param name="segmentCount">The number of segments in the document.</param>
    /// <param name="top">The top of the sheet's content when the whole document is laid out.</param>
    /// <param name="bottom">The bottom of the sheet's content when the whole document is laid out.</param>
    /// <param name="separateParagraphs">Whether the whole document mixes alignments.</param>
    /// <returns>The window.</returns>
    internal static SegmentWindow Select(IReadOnlyList<Boundary> boundaries, int segmentCount, double top, double bottom, bool separateParagraphs)
    {
        var first = 0;
        while (first + 1 < boundaries.Count && boundaries[first + 1].Top <= top)
        {
            first++;
        }

        var last = first;
        while (last < boundaries.Count && boundaries[last].Top < bottom)
        {
            last++;
        }

        var from = boundaries[Math.Max(0, first - 1)];
        var to = last + 1;
        return to < boundaries.Count
            ? new(from.Segment, boundaries[to].Segment - from.Segment, from.Offset, boundaries[to].Offset, from.Top, separateParagraphs)
            : new(from.Segment, segmentCount - from.Segment, from.Offset, int.MaxValue, from.Top, separateParagraphs);
    }

    /// <summary>Copies the segments of a window. A document that has since become shorter gives fewer.</summary>
    /// <param name="segments">The segments of the whole document.</param>
    /// <param name="first">The index of the window's first segment.</param>
    /// <param name="count">The number of segments in the window.</param>
    /// <returns>The segments in the window.</returns>
    internal static TextSegment[] Take(IReadOnlyList<TextSegment> segments, int first, int count)
    {
        var from = Math.Min(first, segments.Count);
        var result = new TextSegment[Math.Min(count, segments.Count - from)];
        for (var index = 0; index < result.Length; index++)
        {
            result[index] = segments[from + index];
        }

        return result;
    }

    /// <summary>A paragraph that starts a measured line.</summary>
    /// <param name="Segment">The index of its first segment.</param>
    /// <param name="Offset">Its document offset.</param>
    /// <param name="Top">The height of everything above it.</param>
    internal readonly record struct Boundary(int Segment, int Offset, double Top);
}
