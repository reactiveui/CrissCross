// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Draws the rings or spokes behind a radial plot.</summary>
public interface IStarAxis
{
    /// <summary>Gets or sets the line style used to draw the axis.</summary>
    LineStyle LineStyle { get; set; }

    /// <summary>Draws the star axis.</summary>
    /// <param name="rp">The current render pack.</param>
    /// <param name="axes">The coordinate axes.</param>
    /// <param name="maxSpokeLength">The length of the longest spoke.</param>
    /// <param name="numSpokes">The number of spokes.</param>
    /// <param name="rotationDegrees">The rotation of the axis.</param>
    void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes, float rotationDegrees);
}
