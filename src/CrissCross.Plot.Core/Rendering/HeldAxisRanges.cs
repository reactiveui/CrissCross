// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering;

/// <summary>The range of every axis at one moment, in a shared buffer. Dispose it once to give the buffer back.</summary>
/// <param name="Buffer">The ranges of the horizontal axes and then of the vertical ones. It is usually longer than needed.</param>
/// <param name="Count">The number of axes.</param>
internal readonly record struct HeldAxisRanges(CoordinateRange[] Buffer, int Count) : IDisposable
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => ArrayPool<CoordinateRange>.Shared.Return(Buffer);

    /// <summary>Reads the range of every axis.</summary>
    /// <param name="axes">The axes of a plot.</param>
    /// <returns>The ranges.</returns>
    internal static HeldAxisRanges Of(AxisManager axes)
    {
        var count = axes.XAxes.Count + axes.YAxes.Count;
        var ranges = ArrayPool<CoordinateRange>.Shared.Rent(count);
        var next = 0;
        foreach (var axis in axes.XAxes)
        {
            ranges[next] = axis.Range;
            next++;
        }

        foreach (var axis in axes.YAxes)
        {
            ranges[next] = axis.Range;
            next++;
        }

        return new(ranges, count);
    }

    /// <summary>Checks whether every axis still has its range.</summary>
    /// <param name="held">The ranges read before.</param>
    /// <param name="axes">The axes of the same plot.</param>
    /// <returns><see langword="false"/> when a range changed, or an axis was added or removed.</returns>
    internal static bool AreCurrent(in HeldAxisRanges held, AxisManager axes)
    {
        using var now = Of(axes);
        return now.Buffer.AsSpan(0, now.Count).SequenceEqual(held.Buffer.AsSpan(0, held.Count));
    }
}
