// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>How a source of paired X and Y values is turned, scaled, moved and cut down when it is read.</summary>
/// <param name="Rotated">Whether X values run up the vertical axis.</param>
/// <param name="XOffset">The offset added to each X value after scaling.</param>
/// <param name="YOffset">The offset added to each Y value after scaling.</param>
/// <param name="XScale">The scale of the X values.</param>
/// <param name="YScale">The scale of the Y values.</param>
/// <param name="MinimumIndex">The index of the first point to show.</param>
/// <param name="MaximumIndex">The index of the last point asked for, which can be past the last point.</param>
internal readonly record struct SignalXYView(
    bool Rotated,
    double XOffset,
    double YOffset,
    double XScale,
    double YScale,
    int MinimumIndex,
    int MaximumIndex)
{
    /// <summary>Gets the view of a new source: every point, as stored.</summary>
    internal static SignalXYView Unchanged => new(false, 0, 0, 1, 1, 0, int.MaxValue);
}
