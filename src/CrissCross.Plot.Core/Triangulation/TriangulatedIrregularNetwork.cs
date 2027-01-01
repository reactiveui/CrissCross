// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Triangulation;

/// <summary>Provides triangulation and contour operations for irregular coordinate networks.</summary>
[System.Diagnostics.DebuggerDisplay("TriangulatedIrregularNetwork: {AxisLimits}")]
public class TriangulatedIrregularNetwork
{
    /// <summary>The number of corners, and of sides, of a triangle.</summary>
    private const int TriangleCornerCount = 3;

    /// <summary>How far the last corner of a triangle is from its first.</summary>
    private const int LastCornerOffset = 2;

    /// <summary>The points and what follows from them.</summary>
    private TriangulatedIrregularNetworkState _state;

    /// <summary>Initializes a new instance of the <see cref="TriangulatedIrregularNetwork"/> class.</summary>
    /// <param name="coordinates">The three-dimensional points to triangulate.</param>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line.</exception>
    public TriangulatedIrregularNetwork(IEnumerable<Coordinates3d> coordinates) => Update(coordinates);

    /// <summary>Gets the bounds of the network.</summary>
    public AxisLimits3d AxisLimits => _state.AxisLimits;

    /// <summary>Gets the points used to construct the triangulation.</summary>
    public Coordinates3d[] Points3D => _state.Points3D;

    /// <summary>Gets the minimum Z coordinate.</summary>
    public double MinZ => _state.MinZ;

    /// <summary>Gets the maximum Z coordinate.</summary>
    public double MaxZ => _state.MaxZ;

    /// <summary>Replaces the points and rebuilds the network triangulation.</summary>
    /// <param name="coordinates">The three-dimensional points to triangulate.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>points.Length == 0</c>.</exception>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line. The network keeps its old points.</exception>
    public void Update(IEnumerable<Coordinates3d> coordinates)
    {
        Coordinates3d[] points = [.. coordinates];
        if (points.Length == 0)
        {
            throw new InvalidOperationException("Sequence contains no elements.");
        }

        var minimumZ = points[0].Z;
        var maximumZ = points[0].Z;
        for (int i = 1; i < points.Length; i++)
        {
            minimumZ = Math.Min(minimumZ, points[i].Z);
            maximumZ = Math.Max(maximumZ, points[i].Z);
        }

        _state = new(new(points), points, AxisLimits3d.FromPoints(points), minimumZ, maximumZ);
    }

    /// <summary>Gets evenly spaced Z coordinates for a requested number of contour intervals.</summary>
    /// <param name="count">The number of intervals between the minimum and maximum Z values.</param>
    /// <returns>The generated Z coordinates.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double[] GetZsByCount(int count) => GetZsByCount(count, null);

    /// <summary>Gets evenly spaced Z coordinates, within limits of its own.</summary>
    /// <param name="count">The number of intervals between the minimum and maximum Z values.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The generated Z coordinates.</returns>
    /// <exception cref="ArgumentOutOfRangeException">There would be too many levels.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double[] GetZsByCount(int count, PlotResourceLimits? limits) => GetZsByInterval((MaxZ - MinZ) / (count + 1.0), limits);

    /// <summary>Gets Z coordinates separated by the specified interval.</summary>
    /// <param name="interval">The distance between adjacent Z coordinates.</param>
    /// <returns>The generated Z coordinates.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive, or would give too many levels.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double[] GetZsByInterval(double interval) => GetZsByInterval(interval, null);

    /// <summary>Gets Z coordinates separated by an interval, within limits of its own.</summary>
    /// <param name="interval">The distance between adjacent Z coordinates.</param>
    /// <param name="limits">The limits, or <see langword="null"/> to follow <see cref="PlotResourceLimits.Default"/>.</param>
    /// <returns>The generated Z coordinates.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive, or would give too many levels.</exception>
    public double[] GetZsByInterval(double interval, PlotResourceLimits? limits)
    {
        var span = MaxZ - MinZ;

        // Flat data has one level, whatever the spacing.
        if (!(span > 0))
        {
            return [MinZ];
        }

        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(interval);
        var wanted = Math.Floor(span / interval) + 1;
        var limit = (limits ?? PlotResourceLimits.Default).MaximumContourLevels;
        PlotResourceLimits.ThrowIfOver(wanted, limit, nameof(PlotResourceLimits.MaximumContourLevels), nameof(interval), "Use a larger interval or fewer levels");

        var count = (int)wanted;
        var zs = new double[count];
        for (int i = 0; i < count; i++)
        {
            zs[i] = MinZ + (interval * i);
        }

        return zs;
    }

    /// <summary>Gets the lines connecting the triangulation points.</summary>
    /// <returns>The triangulation edges.</returns>
    public CoordinateLine[] GetLines()
    {
        List<CoordinateLine> lines = [];
        foreach (var edge in _state.Delaunator.GetEdges())
        {
            lines.Add(edge.CoordinateLine);
        }

        return [.. lines];
    }

    /// <summary>Gets the Voronoi cells associated with the triangulation points.</summary>
    /// <returns>The Voronoi cell paths.</returns>
    public CoordinatePath[] GetCells()
    {
        List<CoordinatePath> cells = [];
        foreach (var cell in _state.Delaunator.GetVoronoiCells())
        {
            cells.Add(cell.Path);
        }

        return [.. cells];
    }

    /// <summary>Calculates contour lines at the specified Z coordinates.</summary>
    /// <param name="zs">The Z coordinates at which to calculate contours.</param>
    /// <returns>The generated contour lines.</returns>
    public ContourLine[] GetContourLines(double[] zs)
    {
        List<ContourLine> paths = [];

        var corners = _state.Delaunator.Triangles;
        var points = _state.Delaunator.Points;
        for (var corner = 0; corner < corners.Length; corner += TriangleCornerCount)
        {
            var first = points[corners[corner]];
            var second = points[corners[corner + 1]];
            var third = points[corners[corner + LastCornerOffset]];
            var lowest = Math.Min(Math.Min(first.Z, second.Z), third.Z);
            var highest = Math.Max(Math.Max(first.Z, second.Z), third.Z);
            foreach (var z in zs)
            {
                if (z < lowest || z > highest)
                {
                    continue;
                }

                paths.Add(GetContourLine(first, second, third, z));
            }
        }

        return [.. paths];
    }

    /// <summary>Finds the contour line for a triangle at one Z coordinate.</summary>
    /// <param name="first">The first corner of the triangle.</param>
    /// <param name="second">The second corner.</param>
    /// <param name="third">The third corner.</param>
    /// <param name="z">The contour Z coordinate, which is between the lowest and the highest corner.</param>
    /// <returns>The contour line. That height lies on at least one side, so the line always has a point.</returns>
    private static ContourLine GetContourLine(in Coordinates3d first, in Coordinates3d second, in Coordinates3d third, double z)
    {
        Span<Coordinates> points = stackalloc Coordinates[TriangleCornerCount];
        var count = 0;
        AddPointAtZ(first, second, z, points, ref count);
        AddPointAtZ(second, third, z, points, ref count);
        AddPointAtZ(third, first, z, points, ref count);
        return new(CoordinatePath.Open(points[..count].ToArray()), z);
    }

    /// <summary>Adds the point where a side of a triangle is at a height.</summary>
    /// <param name="start">The start of the side.</param>
    /// <param name="end">The end of the side.</param>
    /// <param name="z">The height.</param>
    /// <param name="points">The points found so far.</param>
    /// <param name="count">The number of points found so far.</param>
    private static void AddPointAtZ(in Coordinates3d start, in Coordinates3d end, double z, Span<Coordinates> points, ref int count)
    {
        if (FindPointAtZ(start, end, z) is not { } found)
        {
            return;
        }

        points[count] = new(found.X, found.Y);
        count++;
    }

    /// <summary>Finds the intersection of a 3D line segment with a Z plane.</summary>
    /// <param name="startPoint">The start of the line segment.</param>
    /// <param name="endPoint">The end of the line segment.</param>
    /// <param name="z">The Z coordinate of the plane.</param>
    /// <returns>The intersection point, or <see langword="null"/> when both endpoints are on the same side.</returns>
    private static Coordinates3d? FindPointAtZ(Coordinates3d startPoint, Coordinates3d endPoint, double z)
    {
        var bothValuesOnSameSideOfContour = (startPoint.Z < z && endPoint.Z < z) || (startPoint.Z > z && endPoint.Z > z);
        if (bothValuesOnSameSideOfContour)
        {
            return null;
        }

        // A flat edge at this height lies on the contour, and has no single crossing point to calculate.
        if (startPoint.Z >= endPoint.Z && startPoint.Z <= endPoint.Z)
        {
            return startPoint;
        }

        var t = (z - startPoint.Z) / (endPoint.Z - startPoint.Z);
        var x = startPoint.X + (t * (endPoint.X - startPoint.X));
        var y = startPoint.Y + (t * (endPoint.Y - startPoint.Y));
        return new Coordinates3d(x, y, z);
    }
}
