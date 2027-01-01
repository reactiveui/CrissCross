// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>A signal source that can place its line in a shared buffer instead of a new array.</summary>
internal interface IRentsPixels
{
    /// <summary>Gets the same pixels as <see cref="ISignalXYSource.GetPixelsToDraw"/>.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels, which the caller gives back.</returns>
    RentedPixels RentPixels(RenderPack rp, IAxes axes, ConnectStyle connectStyle);
}
