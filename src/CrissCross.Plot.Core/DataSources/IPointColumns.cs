// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Points whose X values and Y values are each held in an array.</summary>
internal interface IPointColumns
{
    /// <summary>Gets the arrays and how their values are scaled.</summary>
    /// <param name="xs">Receives the X values, at least as many as the source has points.</param>
    /// <param name="ys">Receives the Y values, at least as many as the source has points.</param>
    /// <param name="scale">Receives the scale of the values.</param>
    /// <returns>Whether the points are held this way.</returns>
    bool TryGetColumns(out ReadOnlySpan<double> xs, out ReadOnlySpan<double> ys, out PointScale scale);
}
