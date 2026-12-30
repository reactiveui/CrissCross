// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>Represents a saddle cell containing two contour lines.</summary>
/// <param name="first">The first edge of the first contour line.</param>
/// <param name="second">The second edge of the first contour line.</param>
/// <param name="first1">The first edge of the second contour line.</param>
/// <param name="second1">The second edge of the second contour line.</param>
/// <param name="cellId">The grid cell identifier.</param>
[System.Diagnostics.DebuggerDisplay("EdgeLinePair: {First1}")]
public class EdgeLinePair(IEdge first, IEdge second, IEdge first1, IEdge second1, int cellId) : IEdgeLine
{
    /// <inheritdoc/>
    public IEdge First { get; } = first;

    /// <inheritdoc/>
    public IEdge Second { get; } = second;

    /// <inheritdoc/>
    public int CellID { get; set; } = cellId;

    /// <summary>Gets the first edge crossing of the second contour line.</summary>
    public IEdge First1 { get; } = first1;

    /// <summary>Gets the second edge crossing of the second contour line.</summary>
    public IEdge Second1 { get; } = second1;
}
