// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.StarAxes;

/// <summary>A base for a spoked star axis of your own: supply the line style and the rings.</summary>
[System.Diagnostics.DebuggerDisplay("SpokedStarAxis: {LineStyle}")]
public abstract class SpokedStarAxis : ISpokedStarAxis
{
    /// <inheritdoc/>
    public abstract LineStyle LineStyle { get; set; }

    /// <summary>Draws the star axis without rotation.</summary>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="maxSpokeLength">The length of the longest spoke.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes) => Render(rp, axes, maxSpokeLength, numSpokes, 0);

    /// <inheritdoc/>
    public abstract void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes, float rotationDegrees);

    /// <summary>Draws the spokes without rotation.</summary>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="spokeLength">The length of each spoke in pixels.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void RenderSpokes(RenderPack rp, IAxes axes, double spokeLength, int numSpokes) => RenderSpokes(rp, axes, spokeLength, numSpokes, 0);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public virtual void RenderSpokes(RenderPack rp, IAxes axes, double spokeLength, int numSpokes, float rotationDegrees) =>
        StarAxisDrawing.RenderSpokes(rp, axes, LineStyle, spokeLength, numSpokes, rotationDegrees);
}
