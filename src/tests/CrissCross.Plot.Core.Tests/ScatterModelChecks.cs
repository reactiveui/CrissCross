// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>A plain model of a list of points, and the checks every scatter source keeps.</summary>
internal static class ScatterModelChecks
{
    /// <summary>The furthest a point is from the middle of the view.</summary>
    private const int Reach = 50;

    /// <summary>The most points.</summary>
    private const int Most = 12;

    /// <summary>The side of the picture drawn on.</summary>
    private const int Side = 400;

    /// <summary>The furthest a nearest point is searched for, in pixels.</summary>
    private const int Search = 60;

    /// <summary>The rounding allowed.</summary>
    private const double Close = 1e-6;

    /// <summary>Gets points, sorted or not, which of them are shown, and a place near them.</summary>
    internal static Gen<Scene> Scenes => Gen.Select(
        Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[-Reach, Reach], static (x, y) => new Coordinates(x, y)).Array[1, Most],
        Gen.Bool,
        Gen.Select(Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of),
        Gen.Select(Gen.Int[-Reach, Reach], Gen.Int[-Reach, Reach], Gen.Int[0, Search], Drawn.Of),
        static (points, sorted, shown, place) =>
        {
            if (sorted)
            {
                Array.Sort(points, static (first, second) => first.X.CompareTo(second.X));
            }

            var minimum = shown.First % points.Length;
            var maximum = Math.Max(minimum, shown.Second % points.Length);
            return new Scene(points, minimum, maximum, new(place.First, place.Second), place.Third);
        });

    /// <summary>Checks a source gives the points it shows and the limits round them.</summary>
    /// <param name="source">A source made from the points of the scene.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it agrees with the model.</returns>
    internal static bool ShowsItsPoints(IScatterSource source, in Scene scene)
    {
        source.MinRenderIndex = scene.Minimum;
        source.MaxRenderIndex = scene.Maximum;
        var shown = scene.Points[scene.Minimum..(scene.Maximum + 1)];
        var left = double.PositiveInfinity;
        var right = double.NegativeInfinity;
        var bottom = double.PositiveInfinity;
        var top = double.NegativeInfinity;
        foreach (var point in shown)
        {
            left = Math.Min(left, point.X);
            right = Math.Max(right, point.X);
            bottom = Math.Min(bottom, point.Y);
            top = Math.Max(top, point.Y);
        }

        var limits = source.GetLimits();
        return source.MinRenderIndex == scene.Minimum
            && source.MaxRenderIndex == scene.Maximum
            && source.GetScatterPoints().SequenceEqual(shown)
            && source.GetLimitsX() == new CoordinateRange(left, right)
            && source.GetLimitsY() == new CoordinateRange(bottom, top)
            && limits.Rect.XRange == source.GetLimitsX()
            && limits.Rect.YRange == source.GetLimitsY();
    }

    /// <summary>Checks the nearest point searches find a shown point no other shown point is nearer than.</summary>
    /// <param name="source">A source made from the points of the scene.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it agrees with a search of every point.</returns>
    internal static bool FindsTheNearest(IScatterSource source, in Scene scene)
    {
        source.MinRenderIndex = scene.Minimum;
        source.MaxRenderIndex = scene.Maximum;
        using var plot = new Plot();
        plot.Axes.SetLimits(-Reach, Reach, -Reach, Reach);
        plot.RenderInMemory(Side, Side);
        var render = plot.LastRender;
        var acrossUnit = render.DataRect.Width / (Reach + (double)Reach);
        var upUnit = render.DataRect.Height / (Reach + (double)Reach);
        var nearest = double.PositiveInfinity;
        var nearestAcross = double.PositiveInfinity;
        for (var i = scene.Minimum; i <= scene.Maximum; i++)
        {
            var across = (scene.Points[i].X - scene.Place.X) * acrossUnit;
            var up = (scene.Points[i].Y - scene.Place.Y) * upUnit;
            nearest = Math.Min(nearest, Math.Sqrt((across * across) + (up * up)));
            nearestAcross = Math.Min(nearestAcross, Math.Abs(across));
        }

        var found = source.GetNearest(scene.Place, render, scene.Within);
        var foundAcross = source.GetNearestX(scene.Place, render, scene.Within);
        var right = nearest < scene.Within
            ? Holds(scene, found) && Math.Abs(Distance(found, scene.Place, acrossUnit, upUnit) - nearest) < Close
            : found == DataPoint.None;
        return right && (nearestAcross <= scene.Within
            ? Holds(scene, foundAcross) && Math.Abs(Distance(foundAcross, scene.Place, acrossUnit, 0) - nearestAcross) < Close
            : foundAcross == DataPoint.None);
    }

    /// <summary>Gets whether a found point is one of the shown points, under its own index.</summary>
    /// <param name="scene">The scene.</param>
    /// <param name="found">The point found.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool Holds(in Scene scene, DataPoint found) =>
        found.Index >= scene.Minimum && found.Index <= scene.Maximum && found.Coordinates == scene.Points[found.Index];

    /// <summary>Gets how far a found point is from a place, in pixels.</summary>
    /// <param name="found">The point.</param>
    /// <param name="place">The place.</param>
    /// <param name="acrossUnit">The pixels in a unit across.</param>
    /// <param name="upUnit">The pixels in a unit up, or nought to measure only across.</param>
    /// <returns>The distance.</returns>
    private static double Distance(DataPoint found, Coordinates place, double acrossUnit, double upUnit)
    {
        var across = (found.Coordinates.X - place.X) * acrossUnit;
        var up = (found.Coordinates.Y - place.Y) * upUnit;
        return Math.Sqrt((across * across) + (up * up));
    }

    /// <summary>Points, which of them are shown, and a search.</summary>
    /// <param name="Points">The points.</param>
    /// <param name="Minimum">The first point shown.</param>
    /// <param name="Maximum">The last point shown.</param>
    /// <param name="Place">Where the search starts.</param>
    /// <param name="Within">The furthest searched, in pixels.</param>
    internal readonly record struct Scene(Coordinates[] Points, int Minimum, int Maximum, Coordinates Place, int Within);
}
