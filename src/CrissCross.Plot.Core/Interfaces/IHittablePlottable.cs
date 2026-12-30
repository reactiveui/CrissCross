// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A plot item that wraps another and can tell whether a pixel touches what it draws.</summary>
public interface IHittablePlottable : IPlottable, IDisposable
{
    /// <summary>Gets the wrapped plot item.</summary>
    IPlottable Source { get; }

    /// <summary>Checks whether the wrapped item drew anything near a pixel in the last render.</summary>
    /// <param name="pixel">The pixel.</param>
    /// <param name="radius">How near counts, in pixels.</param>
    /// <returns>Whether it is hit.</returns>
    bool IsHit(Pixel pixel, float radius);
}
