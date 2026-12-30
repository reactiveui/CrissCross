// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>A grid cell that a contour line crosses.</summary>
public interface IEdgeLine
{
    /// <summary>Gets the first edge crossing.</summary>
    IEdge First { get; }

    /// <summary>Gets the second edge crossing.</summary>
    IEdge Second { get; }

    /// <summary>Gets or sets the grid cell identifier.</summary>
    int CellID { get; set; }
}
