// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>How held values are turned into plot positions: each is multiplied, then moved.</summary>
/// <param name="ScaleX">What each X value is multiplied by.</param>
/// <param name="OffsetX">What is then added to each X value.</param>
/// <param name="ScaleY">What each Y value is multiplied by.</param>
/// <param name="OffsetY">What is then added to each Y value.</param>
internal readonly record struct PointScale(double ScaleX, double OffsetX, double ScaleY, double OffsetY)
{
    /// <summary>Gets the scale that leaves values as they are.</summary>
    internal static PointScale None => new(1, 0, 1, 0);
}
