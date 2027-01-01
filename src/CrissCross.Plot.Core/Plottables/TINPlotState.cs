// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Triangulation;

namespace CrissCross.Plot.Plottables;

/// <summary>The data of a triangulated plot, with what was worked out from it for the last drawing.</summary>
/// <param name="Network">The network of triangles.</param>
/// <param name="Edges">The edges of the triangles, or <see langword="null"/> before they are drawn.</param>
/// <param name="Cells">The Voronoi cells, or <see langword="null"/> before they are drawn.</param>
/// <param name="Levels">The heights of the contour lines.</param>
/// <param name="Contours">The contour lines at those heights, or <see langword="null"/> before they are drawn.</param>
internal readonly record struct TINPlotState(
    TriangulatedIrregularNetwork Network,
    CoordinateLine[]? Edges = null,
    CoordinatePath[]? Cells = null,
    double[]? Levels = null,
    ContourLine[]? Contours = null)
{
    /// <summary>Finds the edges when they are not known yet.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The state with its edges.</returns>
    internal static TINPlotState WithEdges(in TINPlotState state) =>
        state.Edges is null ? state with { Edges = state.Network.GetLines() } : state;

    /// <summary>Finds the Voronoi cells when they are not known yet.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The state with its cells.</returns>
    internal static TINPlotState WithCells(in TINPlotState state) =>
        state.Cells is null ? state with { Cells = state.Network.GetCells() } : state;

    /// <summary>Finds the contour lines when they are not known yet, or were found at other heights.</summary>
    /// <param name="state">The state.</param>
    /// <param name="levels">The heights.</param>
    /// <returns>The state with its contour lines.</returns>
    internal static TINPlotState WithContours(in TINPlotState state, double[] levels) =>
        state.Contours is not null && levels.AsSpan().SequenceEqual(state.Levels)
            ? state
            : state with { Levels = levels, Contours = state.Network.GetContourLines(levels) };
}
