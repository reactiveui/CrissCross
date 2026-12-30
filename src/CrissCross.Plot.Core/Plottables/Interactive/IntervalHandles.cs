// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>Finds and moves the handles of an item that covers an interval of one axis: two edges and a body.</summary>
internal static class IntervalHandles
{
    /// <summary>The handle index of the first edge.</summary>
    internal const int FirstEdge = 0;

    /// <summary>The handle index of the body.</summary>
    internal const int Body = 1;

    /// <summary>The handle index of the second edge.</summary>
    internal const int SecondEdge = 2;

    /// <summary>The divisor used to calculate half of a span.</summary>
    private const double HalfDivisor = 2;

    /// <summary>Gets the handle under the pointer. The first edge wins over the second, and an edge wins over the body.</summary>
    /// <param name="parent">The item the handle belongs to.</param>
    /// <param name="pointer">Which edges are under the pointer, and where the pointer is along the axis.</param>
    /// <param name="interval">The two edges, in either order.</param>
    /// <param name="edgeCursor">The cursor of an edge handle.</param>
    /// <param name="bodyCursor">The cursor of the body handle.</param>
    /// <returns>The handle, or <see langword="null"/> when the pointer is outside the interval and over neither edge.</returns>
    internal static InteractiveHandle? Find(
        IHasInteractiveHandles parent,
        in IntervalPointer pointer,
        in IntervalEdges interval,
        Cursor edgeCursor,
        Cursor bodyCursor)
    {
        if (pointer.OverFirstEdge)
        {
            return new(parent, edgeCursor);
        }

        if (pointer.OverSecondEdge)
        {
            return new(parent, edgeCursor, SecondEdge);
        }

        return pointer.Position >= Math.Min(interval.First, interval.Second) && pointer.Position <= Math.Max(interval.First, interval.Second)
            ? new InteractiveHandle(parent, bodyCursor, Body)
            : null;
    }

    /// <summary>Gets the edges of a span after a drag that started on an edge or on the body.</summary>
    /// <param name="interval">The edges before this step of the drag.</param>
    /// <param name="start">What was under the pointer when the drag started.</param>
    /// <param name="position">Where the pointer is now along the axis.</param>
    /// <param name="startPosition">Where the pointer was along the axis when the drag started.</param>
    /// <returns>The edges after the drag. A dragged edge follows the pointer, and a dragged body keeps the size it started with.</returns>
    internal static IntervalEdges Drag(in IntervalEdges interval, AxisSpanUnderMouse start, double position, double startPosition)
    {
        if (start.ResizeEdge1)
        {
            return interval with { First = position };
        }

        if (start.ResizeEdge2)
        {
            return interval with { Second = position };
        }

        var moved = startPosition - position;
        return new(start.OriginalRange.Min - moved, start.OriginalRange.Max - moved);
    }

    /// <summary>Gets where a line segment with handles is after one of them moves.</summary>
    /// <param name="handleIndex">The index of the handle that moves.</param>
    /// <param name="placement">Where the segment is before the move.</param>
    /// <param name="along">Where the handle moved to along the segment.</param>
    /// <param name="across">Where the handle moved to across the segment.</param>
    /// <returns>An end moves along the segment and the body moves across it. An unknown handle changes nothing.</returns>
    internal static SegmentPlacement MoveSegment(int handleIndex, in SegmentPlacement placement, double along, double across) => handleIndex switch
    {
        FirstEdge => placement with { First = along },
        SecondEdge => placement with { Second = along },
        Body => placement with { Cross = across },
        _ => placement,
    };

    /// <summary>Gets the edges of a span after one of its handles moves. Moving the body centers the span on the position.</summary>
    /// <param name="handleIndex">The index of the handle that moves.</param>
    /// <param name="interval">The edges before the move.</param>
    /// <param name="position">Where the handle moved to along the axis.</param>
    /// <returns>The edges after the move. They are unchanged for an unknown handle.</returns>
    internal static IntervalEdges Move(int handleIndex, in IntervalEdges interval, double position)
    {
        switch (handleIndex)
        {
            case FirstEdge:
                return interval with { First = position };
            case SecondEdge:
                return interval with { Second = position };
            case Body:
            {
                var span = Math.Abs(interval.First - interval.Second);
                return new(position - (span / HalfDivisor), position + (span / HalfDivisor));
            }

            default:
                return interval;
        }
    }
}
