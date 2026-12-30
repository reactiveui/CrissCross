// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Edge3D</c>.</summary>
public sealed class Edge3DPropertyTests
{
    /// <summary>Checks the small values of a triangulation give back their points, flattened where they are drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgesTrianglesAndCells_GiveTheirPoints()
    {
        var checks = PropertyCheck.Holds(Gen.Select(TriangulationCases.Points, Gen.Int[0, TriangulationCases.Count], Drawn.Of), static input =>
        {
            var (points, number) = input;
            Edge3D edge = new(number, points[0], points[1]);
            Triangle3D triangle = new(number, [points[0], points[1], points[TriangulationCases.Side]]);
            VoronoiCell cell = new(number, [points[0], points[1], points[TriangulationCases.Side]]);
            var low = Math.Min(points[0].Z, Math.Min(points[1].Z, points[TriangulationCases.Side].Z));
            var high = Math.Max(points[0].Z, Math.Max(points[1].Z, points[TriangulationCases.Side].Z));
            Coordinates second = new(points[1].X, points[1].Y);
            return edge.Index == number && edge.P.Equals(points[0]) && edge.Q.Equals(points[1])
                && edge.PCoordinates.Equals(new(points[0].X, points[0].Y)) && edge.QCoordinates.Equals(second)
                && edge.CoordinateLine.Start.Equals(edge.PCoordinates) && edge.CoordinateLine.End.Equals(second)
                && triangle.Index == number && TriangulationCases.Near(triangle.MinZ, low) && TriangulationCases.Near(triangle.MaxZ, high)
                && triangle.GetPoints2d()[1].Equals(second) && triangle.Path.Points.Count == TriangulationCases.Corners && triangle.Path.Close
                && cell.Index == number && cell.Points.Length == TriangulationCases.Corners && cell.GetPoints2d()[1].Equals(second) && cell.Path.Close;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
