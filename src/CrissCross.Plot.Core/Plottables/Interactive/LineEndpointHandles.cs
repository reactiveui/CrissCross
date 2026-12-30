// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>Finds and moves the handles on the two points that define a line.</summary>
internal static class LineEndpointHandles
{
    /// <summary>The handle index of the first point.</summary>
    internal const int FirstPoint = 0;

    /// <summary>The handle index of the second point.</summary>
    internal const int SecondPoint = 1;

    /// <summary>Gets the handle of the point inside a rectangle. The first point wins when both are inside.</summary>
    /// <param name="parent">The item the handle belongs to.</param>
    /// <param name="cursor">The cursor of the handle.</param>
    /// <param name="line">The line whose points are tested.</param>
    /// <param name="rect">The rectangle to test.</param>
    /// <returns>The handle, or <see langword="null"/> when neither point is inside.</returns>
    internal static InteractiveHandle? Find(IHasInteractiveHandles parent, Cursor cursor, MutableCoordinateLine line, in CoordinateRect rect)
    {
        if (rect.Contains(line.Point1))
        {
            return new(parent, cursor);
        }

        return rect.Contains(line.Point2) ? new InteractiveHandle(parent, cursor, SecondPoint) : null;
    }

    /// <summary>Moves the point that a handle belongs to. An unknown handle moves nothing.</summary>
    /// <param name="line">The line to change.</param>
    /// <param name="handleIndex">The index of the handle.</param>
    /// <param name="point">The new position of the point.</param>
    internal static void Move(MutableCoordinateLine line, int handleIndex, Coordinates point)
    {
        if (handleIndex == FirstPoint)
        {
            line.Point1 = point;
        }

        if (handleIndex != SecondPoint)
        {
            return;
        }

        line.Point2 = point;
    }
}
