// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
namespace CrissCross.Plot.Markers;

/// <summary>Renders an outlined downward-pointing triangle marker.</summary>
internal sealed class OpenTriangleDown : IMarker
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle) =>
        EquilateralTriangleMarker.DrawOpen(canvas, paint, center, size, markerStyle, 1);
}
