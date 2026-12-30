// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Searches data sources within the usual distance.</summary>
public static class NearestPointExtensions
{
    /// <summary>The furthest a point may be from the mouse, in pixels, when no distance is given.</summary>
    internal const float DefaultDistance = 15;

    /// <summary>Searches a scatter source.</summary>
    /// <param name="source">The source.</param>
    extension(IScatterSource source)
    {
        /// <summary>Gets the point nearest the mouse.</summary>
        /// <param name="location">The mouse position.</param>
        /// <param name="renderInfo">The last render.</param>
        /// <returns>The point, or none when no point is near.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo) =>
            source.GetNearest(location, renderInfo, DefaultDistance);

        /// <summary>Gets the point nearest the mouse across the horizontal axis.</summary>
        /// <param name="location">The mouse position.</param>
        /// <param name="renderInfo">The last render.</param>
        /// <returns>The point, or none when no point is near.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo) =>
            source.GetNearestX(location, renderInfo, DefaultDistance);
    }

    /// <summary>Searches a signal source with its own positions.</summary>
    /// <param name="source">The source.</param>
    extension(ISignalXYSource source)
    {
        /// <summary>Gets the point nearest the mouse.</summary>
        /// <param name="location">The mouse position.</param>
        /// <param name="renderInfo">The last render.</param>
        /// <returns>The point, or none when no point is near.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo) =>
            source.GetNearest(location, renderInfo, DefaultDistance);

        /// <summary>Gets the point nearest the mouse across the horizontal axis.</summary>
        /// <param name="location">The mouse position.</param>
        /// <param name="renderInfo">The last render.</param>
        /// <returns>The point, or none when no point is near.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo) =>
            source.GetNearestX(location, renderInfo, DefaultDistance);
    }

    /// <summary>Searches a vector field source.</summary>
    /// <param name="source">The source.</param>
    extension(IVectorFieldSource source)
    {
        /// <summary>Gets the point nearest the mouse.</summary>
        /// <param name="location">The mouse position.</param>
        /// <param name="renderInfo">The last render.</param>
        /// <returns>The point, or none when no point is near.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo) =>
            source.GetNearest(location, renderInfo, DefaultDistance);
    }
}
