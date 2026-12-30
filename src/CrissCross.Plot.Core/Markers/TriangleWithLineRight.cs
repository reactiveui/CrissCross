// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
namespace CrissCross.Plot.Markers;

/// <summary>Renders a right-facing triangle marker with a horizontal line.</summary>
internal sealed class TriangleWithLineRight : IMarker
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Render(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle) =>
        LineMarkerDrawing.DrawTriangleOnLine(canvas, paint, center, size, markerStyle, true);
}
