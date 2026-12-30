// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>Represents one contour line crossing a grid cell.</summary>
/// <param name="first">The first edge crossing.</param>
/// <param name="second">The second edge crossing.</param>
/// <param name="cellId">The grid cell identifier.</param>
[System.Diagnostics.DebuggerDisplay("EdgeLine: {First}")]
public class EdgeLine(IEdge first, IEdge second, int cellId) : IEdgeLine
{
    /// <inheritdoc/>
    public IEdge First { get; } = first;

    /// <inheritdoc/>
    public IEdge Second { get; } = second;

    /// <inheritdoc/>
    public int CellID { get; set; } = cellId;
}
