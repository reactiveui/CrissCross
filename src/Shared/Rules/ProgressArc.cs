// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules;

/// <summary>Holds the arc rule of the progress rings.</summary>
internal static class ProgressArc
{
    /// <summary>The largest progress, in percent.</summary>
    private const double MaximumProgress = 100D;

    /// <summary>The degrees of arc for one percent.</summary>
    private const double DegreesPerPercent = 3.6D;

    /// <summary>The degrees of a full circle.</summary>
    private const double FullCircleDegrees = 360D;

    /// <summary>The longest arc. An arc of a full circle starts where it ends and draws nothing.</summary>
    private const double MaximumArcDegrees = 359D;

    /// <summary>Gets the end of the arc for a progress value.</summary>
    /// <param name="progress">The progress in percent. Values outside 0 to 100 count as the nearest limit.</param>
    /// <returns>The angle in degrees. A value that is not a number gives no arc.</returns>
    internal static double EndAngle(double progress)
    {
        if (double.IsNaN(progress))
        {
            return 0D;
        }

        var angle = DegreesPerPercent * Math.Clamp(progress, 0D, MaximumProgress);
        return angle >= FullCircleDegrees ? MaximumArcDegrees : angle;
    }
}
