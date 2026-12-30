// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A star axis with straight spokes from its centre.</summary>
public interface ISpokedStarAxis : IStarAxis
{
    /// <summary>Draws the spokes around the origin.</summary>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="spokeLength">The length of each spoke in pixels.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    /// <param name="rotationDegrees">The rotation of the spokes.</param>
    void RenderSpokes(RenderPack rp, IAxes axes, double spokeLength, int numSpokes, float rotationDegrees);
}
