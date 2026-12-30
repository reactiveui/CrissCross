// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DelaunatorState"/> through the triangulation that counts with it.</summary>
public sealed class DelaunatorStatePropertyTests
{
    /// <summary>The most points to add to the corners.</summary>
    private const int Most = 30;

    /// <summary>The side of the square that holds every point.</summary>
    private const double Side = 100;

    /// <summary>The corners of a triangle.</summary>
    private const int Corners = 3;

    /// <summary>Checks the counts give a whole number of triangles and an outline within the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Counts_SizeTheResults()
    {
        var at = Gen.Double[0, Side];
        var checks = PropertyCheck.Holds(Gen.Select(at, at, Drawn.Of).Array[0, Most], static run =>
        {
            // Three corners of the square are never in a line, whatever the other points are.
            Coordinates3d[] points = [new(0, 0, 0), new(Side, 0, 0), new(0, Side, 0), .. Array.ConvertAll(run, static point => new Coordinates3d(point.First, point.Second, 0))];
            var built = new Delaunator(points);
            var state = new DelaunatorState(built.Hull[0], built.Hull.Length, built.Triangles.Length);
            return state.TrianglesLength % Corners == 0
                && state.TrianglesLength == built.HalfEdges.Length
                && state.HullSize <= points.Length
                && Array.IndexOf(built.Hull, state.HullStart) == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
