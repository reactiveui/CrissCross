// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Pixels in a shared buffer, so that drawing the same line again needs no new array. Dispose it once to give the buffer back.</summary>
/// <param name="Buffer">The buffer, which is usually longer than needed.</param>
/// <param name="Count">The number of pixels in use.</param>
internal readonly record struct RentedPixels(Pixel[] Buffer, int Count) : IDisposable
{
    /// <summary>Gets the pixels in use.</summary>
    internal Span<Pixel> Pixels => Buffer.AsSpan(0, Count);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => ArrayPool<Pixel>.Shared.Return(Buffer);

    /// <summary>Gets a buffer for some pixels. The pixels hold old values until they are written.</summary>
    /// <param name="count">The number of pixels.</param>
    /// <returns>The buffer.</returns>
    internal static RentedPixels Rent(int count) => new(ArrayPool<Pixel>.Shared.Rent(count), count);

    /// <summary>Copies pixels from a list.</summary>
    /// <param name="pixels">The list.</param>
    /// <returns>The copy.</returns>
    internal static RentedPixels CopyOf(IReadOnlyList<Pixel> pixels)
    {
        var copy = Rent(pixels.Count);
        for (var index = 0; index < copy.Count; index++)
        {
            copy.Buffer[index] = pixels[index];
        }

        return copy;
    }

    /// <summary>Places coordinates on the plot.</summary>
    /// <param name="points">The coordinates.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>A pixel for each of the coordinates, in order.</returns>
    internal static RentedPixels Place(IReadOnlyList<Coordinates> points, IAxes axes)
    {
        var placed = Rent(points.Count);
        for (var index = 0; index < placed.Count; index++)
        {
            placed.Buffer[index] = axes.GetPixel(points[index]);
        }

        return placed;
    }
}
