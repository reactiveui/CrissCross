// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Makes drawing surfaces.</summary>
internal static class Surfaces
{
    /// <summary>Creates a surface, and says so plainly when Skia cannot make one of the size.</summary>
    /// <param name="info">The size and pixel layout.</param>
    /// <returns>The surface.</returns>
    /// <exception cref="InvalidOperationException">Skia cannot make a surface of this size.</exception>
    internal static SKSurface Create(SKImageInfo info) =>
        TryCreate(info) ?? throw new InvalidOperationException(
            string.Create(CultureInfo.InvariantCulture, $"A drawing surface of {info.Width} by {info.Height} pixels could not be made. Use a smaller size."));

    /// <summary>Asks Skia for a surface. It gives none for a size it cannot hold, whatever its annotation says.</summary>
    /// <param name="info">The size and pixel layout.</param>
    /// <returns>The surface, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static SKSurface? TryCreate(SKImageInfo info) => SKSurface.Create(info);
}
