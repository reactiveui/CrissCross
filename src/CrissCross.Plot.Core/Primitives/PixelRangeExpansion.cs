// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Widens a pixel range to hold a coordinate.</summary>
internal static class PixelRangeExpansion
{
    /// <summary>Gets the ends that hold both a range and a coordinate.</summary>
    /// <param name="ends">The ends of the range.</param>
    /// <param name="value">The coordinate to hold.</param>
    /// <returns>The new ends. A value that is not a number becomes the high end.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static PixelRangeEnds Include(PixelRangeEnds ends, float value)
    {
        if (value < ends.Low)
        {
            ends = ends with { Low = value };
        }

        return value <= ends.High ? ends : ends with { High = value };
    }
}
