// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.Markers;

namespace CrissCross.Plot;

/// <summary>Provides helpers for standard marker shapes.</summary>
public static class MarkerShapeExtensions
{
    /// <summary>The marker shapes rendered using only a line.</summary>
    private static readonly HashSet<MarkerShape> LineOnlyShapes = new()
    {
        MarkerShape.OpenCircle,
        MarkerShape.OpenSquare,
        MarkerShape.OpenTriangleUp,
        MarkerShape.OpenTriangleDown,
        MarkerShape.OpenDiamond,
        MarkerShape.Eks,
        MarkerShape.Cross,
        MarkerShape.VerticalBar,
        MarkerShape.HorizontalBar,
        MarkerShape.TriUp,
        MarkerShape.TriDown,
        MarkerShape.Asterisk,
        MarkerShape.HashTag,
        MarkerShape.OpenCircleWithDot,
        MarkerShape.OpenCircleWithCross,
        MarkerShape.OpenCircleWithEks,
    };

    /// <summary>A marker for each shape, at the place of its value. Markers hold nothing, so every drawing shares them.</summary>
    private static readonly IMarker[] SharedMarkers =
    [
        new None(),
        new FilledCircle(),
        new OpenCircle(),
        new FilledSquare(),
        new OpenSquare(),
        new FilledTriangleUp(),
        new OpenTriangleUp(),
        new FilledTriangleDown(),
        new OpenTriangleDown(),
        new FilledDiamond(),
        new OpenDiamond(),
        new Eks(),
        new Cross(),
        new VerticalBar(),
        new HorizontalBar(),
        new TriUp(),
        new TriDown(),
        new Asterisk(),
        new HashTag(),
        new OpenCircleWithDot(),
        new OpenCircleWithCross(),
        new OpenCircleWithEks(),
        new CircleWithLineLeft(),
        new CircleWithLineRight(),
        new TriangleWithLineLeft(),
        new TriangleWithLineRight(),
    ];

    /// <summary>Extension members for <c>MarkerShape</c>.</summary>
    /// <param name="shape">The marker shape used by the extension members.</param>
    extension(MarkerShape shape)
    {
        /// <summary>Gets the marker object for a standard marker shape.</summary>
        /// <returns>The marker corresponding to this shape.</returns>
        /// <exception cref="ArgumentOutOfRangeException">An argument is outside its allowed range.</exception>
        public IMarker CreateMarker() => (uint)shape < (uint)SharedMarkers.Length
            ? SharedMarkers[(int)shape]
            : throw new ArgumentOutOfRangeException(nameof(shape), shape, "The marker shape is not supported.");

        /// <summary>Determines whether this marker uses only a line.</summary>
        /// <returns><see langword="true"/> when the marker uses only a line.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsLineOnly() => LineOnlyShapes.Contains(shape);
    }
}
