// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules;

/// <summary>The geometry of an arc drawn on an ellipse, with angles in degrees measured from the top.</summary>
internal static class ArcPoints
{
    /// <summary>The degrees in a full turn.</summary>
    private const double FullTurn = 360D;

    /// <summary>The degrees in half a turn.</summary>
    private const double HalfTurn = 180D;

    /// <summary>The degrees between the top of the ellipse and its right side.</summary>
    private const double QuarterTurn = 90D;

    /// <summary>Gets whether the arc between two angles is longer than half the ellipse.</summary>
    /// <param name="startAngle">The angle at one end.</param>
    /// <param name="endAngle">The angle at the other end.</param>
    /// <returns><see langword="true"/> when the angles are more than half a turn apart.</returns>
    internal static bool IsLarge(double startAngle, double endAngle) => Math.Abs(endAngle - startAngle) > HalfTurn;

    /// <summary>Gets the point of the ellipse at an angle, relative to the top left of the ellipse's bounds.</summary>
    /// <param name="angle">The angle from the top.</param>
    /// <param name="counterClockwise">Whether angles grow counterclockwise.</param>
    /// <param name="horizontalRadius">The horizontal radius.</param>
    /// <param name="verticalRadius">The vertical radius.</param>
    /// <returns>The point, with y growing downwards.</returns>
    internal static ArcPoint At(double angle, bool counterClockwise, double horizontalRadius, double verticalRadius)
    {
        var screenAngle = counterClockwise ? -(angle + QuarterTurn) : angle - QuarterTurn;
        var radians = screenAngle % FullTurn * (Math.PI / HalfTurn);
        return new(
            horizontalRadius + (horizontalRadius * Math.Cos(radians)),
            verticalRadius + (verticalRadius * Math.Sin(radians)));
    }
}
