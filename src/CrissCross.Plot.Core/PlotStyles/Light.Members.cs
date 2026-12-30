// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.PlotStyles;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class Light
{
    /// <inheritdoc/>
    public IPalette? Palette { get; set; }

    /// <inheritdoc/>
    public Color? FigureBackgroundColor { get; set; }

    /// <inheritdoc/>
    public Color? DataBackgroundColor { get; set; }

    /// <inheritdoc/>
    public Color? AxisColor { get; set; }

    /// <inheritdoc/>
    public Color? GridMajorLineColor { get; set; }

    /// <inheritdoc/>
    public Color? LegendBackgroundColor { get; set; }

    /// <inheritdoc/>
    public Color? LegendFontColor { get; set; }

    /// <inheritdoc/>
    public Color? LegendOutlineColor { get; set; }

    /// <summary>Applies these style settings to the given plot.</summary>
    /// <param name="plot">The plot to update.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Apply(Plot plot) => PlotStyleRules.Apply(this, plot);

    /// <summary>Returns a style with values cleared when they match the given style.</summary>
    /// <param name="other">The style to compare with this style.</param>
    /// <returns>A style containing only values that differ.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public PlotStyle WhereDifferentFrom(IPlotStyle other) => PlotStyleRules.WhereDifferent(this, other);
}
