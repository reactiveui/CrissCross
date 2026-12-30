// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;

namespace CrissCross.Plot.Core.Tests;

/// <summary>An axis that already has a range.</summary>
internal static class RangedAxis
{
    /// <summary>Makes an axis with a range.</summary>
    /// <param name="start">The first end.</param>
    /// <param name="end">The second end.</param>
    /// <returns>The axis.</returns>
    internal static BottomAxis CreateAxis(double start, double end)
    {
        BottomAxis axis = new();
        axis.Range = new(start, end);
        return axis;
    }
}
