// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Statistics;
using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.EdgeCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>VoronoiCell</c>.</summary>
public sealed partial class VoronoiCellPropertyTests
{
    /// <summary>The number of corners in a triangle.</summary>
    private const int Corners = 3;

    /// <summary>The largest rounding error allowed in a measured length or area.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The side of the square that holds every point.</summary>
    private const int Side = 20;

    /// <summary>The most points to add to the corners.</summary>
    private const int MaximumPoints = 30;

    /// <summary>
    /// Distinct whole-number points that always include the corners of the square, so that they never lie on one line,
    /// the hull is known, and the tests can use exact arithmetic.
    /// </summary>
    private static readonly Gen<Coordinates3d[]> _points =
        Gen.Select(Gen.Int[0, Side], Gen.Int[0, Side], Drawn.Of).Array[0, MaximumPoints].Select(static drawn =>
        {
            HashSet<Drawn<int, int>> distinct = [new(0, 0), new(Side, 0), new(Side, Side), new(0, Side), .. drawn];
            return Array.ConvertAll([.. distinct], static point => new Coordinates3d(point.First, point.Second, 0));
        });

    /// <summary>Checks each point gets one cell, whose corners are all as far from the point as from the corners of their triangle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VoronoiCells_SurroundEachPoint()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            var cells = new List<VoronoiCell>(mesh.GetVoronoiCellsBasedOnCircumcenters());
            var circumcenters = new List<Coordinates3d>();
            for (var triangle = 0; triangle < mesh.Triangles.Length / Corners; triangle++)
            {
                var center = mesh.GetTriangleCircumcenter(triangle);
                var corners = mesh.GetTrianglePoints(triangle);
                if (!Array.TrueForAll(corners, corner => Math.Abs(DistanceBetween(corner, center) - DistanceBetween(corners[0], center)) < Tolerance))
                {
                    return false;
                }

                circumcenters.Add(center);
            }

            return cells.Count == points.Length
                && new List<VoronoiCell>(mesh.GetVoronoiCellsBasedOnCentroids()).Count == points.Length
                && mesh.GetRelaxedPoints().Length == points.Length
                && cells.TrueForAll(cell => Array.TrueForAll(cell.Points, circumcenters.Contains));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks small text helpers: versions, numbers near zero and bad kernel input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TextAndNumberHelpers_HandleTheirEdges()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, EdgeCases.Most], static size =>
        {
            var refused = false;
            try
            {
                _ = Statistics.KernelDensity.Estimate(double.NaN, [1, size + 1], Statistics.KdeKernel.Triangular);
            }
            catch (ArgumentOutOfRangeException)
            {
                refused = true;
            }

            var noPoints = false;
            try
            {
                _ = new VoronoiCell(size, null!).GetPoints2d();
            }
            catch (InvalidOperationException)
            {
                noPoints = true;
            }

            return refused && noPoints && Version.WithoutMetadata($"{size}.0+abc") == $"{size}.0" && Version.WithoutMetadata($"{size}.0") == $"{size}.0"
                && LabelFormatters.Numeric(NearZero * size) == "0" && Platform.CurrentOS == Platform.GetOS(System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double DistanceBetween(Coordinates3d a, Coordinates3d b) => Math.Sqrt(SquaredDistance(a, b));

    /// <summary>Gets the squared distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The squared distance.</returns>
    private static double SquaredDistance(Coordinates3d a, Coordinates3d b) => ((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y));
}
