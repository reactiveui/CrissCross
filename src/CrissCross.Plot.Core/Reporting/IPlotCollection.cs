// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Reporting;

/// <summary>Plots gathered with their titles and descriptions.</summary>
public interface IPlotCollection
{
    /// <summary>Gets the figures in this collection.</summary>
    List<PlotFigure> Figures { get; }

    /// <summary>Adds a plot and its reporting metadata.</summary>
    /// <param name="plot">The plot to add.</param>
    /// <param name="title">The title for the plot.</param>
    /// <param name="description">The description for the plot.</param>
    void Add(Plot plot, string? title, string? description);
}
