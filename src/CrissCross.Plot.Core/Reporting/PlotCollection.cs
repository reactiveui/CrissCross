// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Reporting;

/// <summary>Collects plots with optional titles and descriptions for reporting.</summary>
[System.Diagnostics.DebuggerDisplay("PlotCollection: {Figures}")]
public class PlotCollection : IPlotCollection
{
    /// <inheritdoc/>
    public List<PlotFigure> Figures { get; } = [];

    /// <summary>Adds a plot with no title or description.</summary>
    /// <param name="plot">The plot to add.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Add(Plot plot) => Add(plot, string.Empty, string.Empty);

    /// <summary>Adds a plot with a title.</summary>
    /// <param name="plot">The plot to add.</param>
    /// <param name="title">The title for the plot.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Add(Plot plot, string? title) => Add(plot, title, string.Empty);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Add(Plot plot, string? title, string? description) => Figures.Add(new(plot, title ?? string.Empty, description ?? string.Empty));
}
