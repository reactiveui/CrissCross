// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>HorizontalEdge</c>.</summary>
public sealed class HorizontalEdgePropertyTests
{
    /// <summary>Checks a grid edge finds where a height crosses it, and contour edges are kept with their cell.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridEdges_InterpolateAlongThemselves()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, TriangulationCases.Highest], Gen.Int[0, TriangulationCases.Highest], Gen.Int[0, TriangulationCases.Side], Drawn.Of), static input =>
        {
            var (rise, part, cellId) = input;
            var height = rise * part / (double)TriangulationCases.Highest;
            RectangularGrid<Coordinates3d> grid = new([[new(0, 0, 0), new(TriangulationCases.Step, 0, rise)], [new(0, TriangulationCases.Step, rise), new(
                TriangulationCases.Step,
                TriangulationCases.Step,
                rise)]]);
            Vertex vertex = new(0, 0);
            var flat = new HorizontalEdge(vertex);
            var upright = new VerticalEdge(vertex);
            IEdge[] edges = [flat, upright];
            var one = flat.Interpolate(grid, height);
            var two = upright.Interpolate(grid, height);
            var placed = TriangulationCases.Near(one.X + one.Y, TriangulationCases.Step * height / rise) && TriangulationCases.Near(two.X + two.Y, TriangulationCases.Step * height / rise)
                && edges[0].Interpolate(grid, height).Equals(one) && edges[1].Interpolate(grid, height).Equals(two)
                && edges[0].First == vertex && edges[1].First == vertex
                && flat.First == vertex && upright.First == vertex && vertex.I == 0 && vertex.J == 0;
            var same = flat.Equals(new HorizontalEdge(vertex)) && upright.Equals(new VerticalEdge(vertex)) && !flat.Equals(upright)
                && flat.GetHashCode() == new HorizontalEdge(vertex).GetHashCode() && upright.GetHashCode() == new VerticalEdge(vertex).GetHashCode();

            var line = new EdgeLine(flat, upright, cellId);
            var pair = new EdgeLinePair(flat, upright, upright, flat, cellId);
            return placed && same && line.First == edges[0] && line.Second == edges[1] && line.CellID == cellId
                && pair.First1 == edges[1] && pair.Second1 == edges[0] && pair.CellID == cellId
                && RectangularGrid.FixContourDirections([]).Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
