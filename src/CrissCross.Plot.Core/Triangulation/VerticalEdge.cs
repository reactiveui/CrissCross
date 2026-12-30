// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Triangulation;

/// <summary>Represents a vertical edge in a rectangular coordinate grid.</summary>
[System.Diagnostics.DebuggerDisplay("VerticalEdge: {First}")]

public class VerticalEdge : IEdge
{
    /// <summary>Initializes a new instance of the <see cref="VerticalEdge"/> class.</summary>
    /// <param name="first">The grid vertex at the start of this edge.</param>
    public VerticalEdge(Vertex first) => First = first;

    /// <summary>Gets the first grid vertex associated with this edge.</summary>
    public Vertex First { get; }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VerticalEdge other && GridEdges.StartAtSameVertex(First, other.First);

    /// <inheritdoc/>
    public override int GetHashCode() => GridEdges.GetStartHashCode(First);

    /// <inheritdoc/>
    public Coordinates Interpolate(RectangularGrid<Coordinates3d> coordinateGrid, double z)
    {
        var first = coordinateGrid[First.J, First.I];
        var second = coordinateGrid[First.J + 1, First.I];
        var y = first.Y + ((second.Y - first.Y) / (second.Z - first.Z) * (z - first.Z));
        return new(first.X, y);
    }
}
