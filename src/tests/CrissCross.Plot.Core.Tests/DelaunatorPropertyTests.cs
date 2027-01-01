// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Triangulation;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="Delaunator"/> against the definition of a Delaunay triangulation.</summary>
public sealed class DelaunatorPropertyTests
{
    /// <summary>The side of the square that holds every point.</summary>
    private const int Side = 20;

    /// <summary>The most points to add to the corners.</summary>
    private const int MaximumPoints = 30;

    /// <summary>The number of corners in a triangle.</summary>
    private const int Corners = 3;

    /// <summary>Makes steps along a line that do not divide exactly.</summary>
    private const double Tenths = 10;

    /// <summary>Makes starting places that do not divide exactly.</summary>
    private const double Sevenths = 7;

    /// <summary>Divides a length to find its middle.</summary>
    private const double Halves = 2;

    /// <summary>The largest rounding error allowed in a measured length or area.</summary>
    private const double Tolerance = 1e-6;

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

    /// <summary>Checks no point lies inside the circle through the corners of any triangle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_HaveNoPointInsideTheirCircle()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            foreach (var triangle in new Delaunator(points).GetTriangles())
            {
                Coordinates3d[] corners = [.. triangle.Points];
                if (Array.Exists([.. points], point => IsInsideCircle(corners, point)))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the triangles cover the whole square without overlapping.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_CoverTheHull()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            double doubleArea = 0;
            foreach (var triangle in new Delaunator(points).GetTriangles())
            {
                Coordinates3d[] corners = [.. triangle.Points];
                doubleArea += Math.Abs(Cross(corners[0], corners[1], corners[Corners - 1]));
            }

            return Math.Abs(doubleArea - (Side * Side) - (Side * Side)) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks neighbouring triangles agree about the edge they share, and each edge is listed once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HalfEdges_PairUp()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            var unpaired = 0;
            for (var edge = 0; edge < mesh.HalfEdges.Length; edge++)
            {
                var opposite = mesh.HalfEdges[edge];
                if (opposite == -1)
                {
                    unpaired++;
                }
                else if (mesh.HalfEdges[opposite] != edge
                    || mesh.Triangles[edge] != mesh.Triangles[Delaunator.NextHalfedge(opposite)]
                    || Delaunator.PreviousHalfedge(Delaunator.NextHalfedge(edge)) != edge)
                {
                    return false;
                }
            }

            var edges = new List<Edge3D>(mesh.GetEdges());
            var shared = new List<Edge3D>(mesh.GetVoronoEdgesBasedOnCircumCenter());
            return unpaired == mesh.Hull.Length
                && new List<Edge3D>(mesh.GetHullEdges()).Count == unpaired
                && edges.Count + shared.Count == mesh.HalfEdges.Length
                && new List<Edge3D>(mesh.GetVoronoEdgesBasedOnCentroids()).Count == shared.Count;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the edges of a triangle join its own corners, and its neighbours are those across its edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgesOfATriangle_JoinItsCorners()
    {
        var checks = PropertyCheck.Holds(_points, static points =>
        {
            var mesh = new Delaunator(points);
            for (var triangle = 0; triangle < mesh.Triangles.Length / Corners; triangle++)
            {
                var corners = mesh.GetTrianglePoints(triangle);
                Edge3D[] edges = [.. mesh.GetEdgesOfTriangle(triangle)];
                if (!Array.ConvertAll(edges, static edge => edge.P).SequenceEqual(corners)
                    || !Array.ConvertAll(edges, static edge => edge.Q).SequenceEqual([corners[1], corners[Corners - 1], corners[0]])
                    || !new List<int>(mesh.TrianglesAdjacentToTriangle(triangle)).TrueForAll(other => new List<int>(mesh.TrianglesAdjacentToTriangle(other)).Contains(triangle)))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks inputs that hold no triangle are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsWithoutATriangle_AreRefused()
    {
        await Assert.That(static () => new Delaunator(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new Delaunator(new Coordinates3d[Corners - 1])).Throws<ArgumentException>();
        await Assert.That(static () => new Delaunator([new(0, 0, 0), new(1, 1, 0), new(Corners, Corners, 0)])).Throws<ArgumentException>();
        await Assert.That(static () => new Delaunator([new(0, 0, 0), new(0, double.Epsilon, 0), new(0, Side, 0)])).Throws<ArgumentException>();
        await Assert.That(static () => new Delaunator([new(0, 0, 0), new(double.MaxValue, 0, 0), new(0, double.MaxValue, 0)])).Throws<ArgumentException>();
        await Assert.That(static () => Delaunator.CreateHull(null!)).Throws<ArgumentNullException>();
        await Assert.That(Delaunator.CreateHull([])).IsEmpty();
    }

    /// <summary>
    /// Checks points in a flat, upright or sloped line, or all in one place, are refused by the triangulation and the network.
    /// Points worked out along a slope are only in line to within rounding.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsInALine_AreRefused()
    {
        var start = Gen.Int[-Side, Side];
        var step = Gen.Int[-Side, Side];
        var inputs = Gen.Select(Gen.Select(start, start, step, step, Drawn.Of), Gen.Int[0, Side].Array[Corners, MaximumPoints], Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of), Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var ((x, y, alongX, alongY), places, (across, up)) = input;

            // Neither direction puts every point in one place.
            var dx = across ? alongX / Tenths : 0D;
            var dy = up ? alongY / Tenths : 0D;
            var points = Array.ConvertAll(places, place => new Coordinates3d((x / Sevenths) + (place * dx), (y / Sevenths) + (place * dy), place));
            return Refuses(() => new Delaunator(points)) && Refuses(() => new TriangulatedIrregularNetwork(points));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the balance point of a rectangle is its middle, of a flat shape the middle of its points, and of no points the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetCentroid_FindsTheMiddle()
    {
        var inputs = Gen.Select(Gen.Int[-Side, Side], Gen.Int[-Side, Side], Gen.Int[1, Side], Gen.Int[1, Side], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (left, bottom, width, height) = input;
            var centroid = Delaunator.GetCentroid([new(left, bottom, 0), new(left + width, bottom, 0), new(left + width, bottom + height, 0), new(left, bottom + height, 0)]);
            var flat = Delaunator.GetCentroid([new(left, bottom, 0), new(left + width, bottom, 0)]);
            return Math.Abs((centroid.X - left) - (left + width - centroid.X)) < Tolerance
                && Math.Abs((centroid.Y - bottom) - (bottom + height - centroid.Y)) < Tolerance
                && Math.Abs(flat.X - (left + (width / Halves))) < Tolerance
                && Math.Abs(flat.Y - bottom) < Tolerance
                && Delaunator.GetCentroid([]) == default;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks contour lines over a sloping plane follow the height they are drawn for, including across flat edges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourLines_FollowTheirHeight()
    {
        var inputs = Gen.Select(_points, Gen.Int[-1, 1], Gen.Int[-1, 1], Gen.Int[-Side, Side], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (points, slopeX, slopeY, z) = input;
            var network = new TriangulatedIrregularNetwork(Array.ConvertAll(points, point => new Coordinates3d(point.X, point.Y, (point.X * slopeX) + (point.Y * slopeY))));
            var lines = network.GetContourLines([z]);
            return lines.Length > 0 == (z >= network.MinZ && z <= network.MaxZ)
                && network.GetCells().Length == points.Length
                && Array.TrueForAll(lines, line => Array.TrueForAll([.. line.Path.Points], point => Math.Abs((point.X * slopeX) + (point.Y * slopeY) - z) < Tolerance));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks heights start at the lowest point, rise by the interval and stay within the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContourHeights_StayWithinThePoints()
    {
        var network = new TriangulatedIrregularNetwork([new(0, 0, 0), new(Side, 0, Side), new(0, Side, 0)]);

        await Assert.That(network.GetZsByInterval(Side)).IsEquivalentTo([0D, Side]);
        await Assert.That(network.GetZsByCount(1)).IsEquivalentTo([0D, Side / (Corners - 1D), Side]);
        await Assert.That(network.GetLines().Length).IsEqualTo(Corners);
        await Assert.That(() => network.Update([])).Throws<InvalidOperationException>();
    }

    /// <summary>Checks the triangles fill the hull, neighbors point back at each other and the edge numbers run round each triangle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Triangles_FillTheHull()
    {
        var checks = PropertyCheck.Holds(Gen.Select(TriangulationCases.Points, Gen.Int[0, TriangulationCases.Count - 1], Drawn.Of), static input =>
        {
            var (points, chosen) = input;
            var mesh = new Delaunator(points);
            var triangles = mesh.Triangles.Length / TriangulationCases.Corners;
            var ok = mesh.Points.Length == TriangulationCases.Count && triangles == TriangulationCases.Count + TriangulationCases.Count - 1 - 1 - mesh.Hull.Length
                && mesh.GetHullPoints().Length == mesh.Hull.Length && mesh.GetHullPoints()[0].Equals(points[mesh.Hull[0]]);
            for (var edge = 0; edge < mesh.Triangles.Length; edge++)
            {
                var pair = mesh.HalfEdges[edge];
                ok &= (pair < 0 || mesh.HalfEdges[pair] == edge)
                    && Delaunator.PreviousHalfedge(Delaunator.NextHalfedge(edge)) == edge
                    && Delaunator.TriangleOfEdge(edge) == edge / TriangulationCases.Corners
                    && Array.IndexOf(Delaunator.EdgesOfTriangle(Delaunator.TriangleOfEdge(edge)), edge) >= 0;
            }

            var triangle = chosen % triangles;
            int[] corners = [.. mesh.PointsOfTriangle(triangle)];
            var held = mesh.GetTrianglePoints(triangle);
            int[] around = [.. mesh.EdgesAroundPoint(Delaunator.EdgesOfTriangle(triangle)[0])];
            int[] adjacent = [.. mesh.TrianglesAdjacentToTriangle(triangle)];
            return ok && corners.Length == TriangulationCases.Corners && held.Length == TriangulationCases.Corners && held[0].Equals(points[corners[0]])
                && around.Length > 0 && adjacent.Length is > 0 and <= TriangulationCases.Corners
                && TriangulationCases.CountOf(mesh.GetEdgesOfTriangle(triangle)) == TriangulationCases.Corners;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the circle round a triangle is centred the same distance from each corner, and the centroid is the average.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Centres_AreBetweenTheCorners()
    {
        var checks = PropertyCheck.Holds(Gen.Select(TriangulationCases.Points, Gen.Int[0, TriangulationCases.Side], Drawn.Of), static input =>
        {
            var (points, triangle) = input;
            var mesh = new Delaunator(points);
            var corners = mesh.GetTrianglePoints(triangle);
            var circle = mesh.GetTriangleCircumcenter(triangle);
            var same = Delaunator.GetCircumcenter(corners[0], corners[1], corners[TriangulationCases.Corners - 1]);
            var middle = mesh.GetCentroid(triangle);
            var average = Delaunator.GetCentroid(corners);
            var first = TriangulationCases.Distance(circle, corners[0]);
            return TriangulationCases.NearForItsSize(TriangulationCases.Distance(circle, corners[1]), first)
                && TriangulationCases.NearForItsSize(TriangulationCases.Distance(circle, corners[TriangulationCases.Corners - 1]), first)
                && TriangulationCases.Near(same.X, circle.X) && TriangulationCases.Near(same.Y, circle.Y)
                && TriangulationCases.Near(average.X, middle.X)
                && TriangulationCases.Near(average.X, (corners[0].X + corners[1].X + corners[TriangulationCases.Corners - 1].X) / TriangulationCases.Corners);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the edges, cells and hull drawn from a triangulation agree with its counts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EdgesAndCells_FollowTheTriangles()
    {
        var checks = PropertyCheck.Holds(TriangulationCases.Points, static points =>
        {
            var mesh = new Delaunator(points);
            var triangles = mesh.Triangles.Length / TriangulationCases.Corners;
            var edges = (mesh.Triangles.Length + mesh.Hull.Length) / (1 + 1);
            var inner = edges - mesh.Hull.Length;
            return TriangulationCases.CountOf(mesh.GetTriangles()) == triangles
                && TriangulationCases.CountOf(mesh.GetEdges()) == edges
                && TriangulationCases.CountOf(mesh.GetHullEdges()) == mesh.Hull.Length
                && TriangulationCases.CountOf(Delaunator.CreateHull(points)) == TriangulationCases.Count
                && TriangulationCases.CountOf(mesh.GetVoronoEdges()) == inner
                && TriangulationCases.CountOf(mesh.GetVoronoEdgesBasedOnCircumCenter()) <= inner
                && TriangulationCases.CountOf(mesh.GetVoronoEdgesBasedOnCentroids()) == inner
                && TriangulationCases.CountOf(mesh.GetVoronoiCells()) == TriangulationCases.CountOf(mesh.GetVoronoiCellsBasedOnCircumcenters())
                && TriangulationCases.CountOf(mesh.GetVoronoiCellsBasedOnCentroids()) == TriangulationCases.CountOf(mesh.GetVoronoiCells())
                && mesh.GetRelaxedPoints().Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks whether building something is refused with an argument error.</summary>
    /// <param name="build">The builder.</param>
    /// <returns>Whether it was refused.</returns>
    private static bool Refuses(Func<object> build)
    {
        try
        {
            _ = build();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    /// <summary>Checks whether a point is strictly inside the circle through three corners. Exact for whole numbers.</summary>
    /// <param name="corners">The corners.</param>
    /// <param name="point">The point.</param>
    /// <returns>Whether the point is inside.</returns>
    private static bool IsInsideCircle(Coordinates3d[] corners, Coordinates3d point)
    {
        var a = corners[0];
        var b = corners[1];
        var c = corners[Corners - 1];
        var determinant = (SquaredDistance(a, point) * Cross(point, b, c))
            + (SquaredDistance(b, point) * Cross(point, c, a))
            + (SquaredDistance(c, point) * Cross(point, a, b));
        return determinant * Cross(a, b, c) > 0;
    }

    /// <summary>Gets twice the signed area of a triangle.</summary>
    /// <param name="a">The first corner.</param>
    /// <param name="b">The second corner.</param>
    /// <param name="c">The third corner.</param>
    /// <returns>Twice the area, positive when the corners turn left.</returns>
    private static double Cross(Coordinates3d a, Coordinates3d b, Coordinates3d c) => ((b.X - a.X) * (c.Y - a.Y)) - ((b.Y - a.Y) * (c.X - a.X));

    /// <summary>Gets the squared distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The squared distance.</returns>
    private static double SquaredDistance(Coordinates3d a, Coordinates3d b) => ((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y));

    /// <summary>Gets the distance between two points.</summary>
    /// <param name="a">The first point.</param>
    /// <param name="b">The second point.</param>
    /// <returns>The distance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double DistanceBetween(Coordinates3d a, Coordinates3d b) => Math.Sqrt(SquaredDistance(a, b));
}
