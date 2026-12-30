// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>
/// This object holds many common plot style customizations
/// and facilitates switching between styles or copying styles
/// from one plot to another.
/// </summary>
[System.Diagnostics.DebuggerDisplay("PlotStyle: {Palette}")]
public class PlotStyle : IPlotStyle
{
    /// <summary>Gets or sets the plot palette.</summary>
    public IPalette? Palette { get; set; }

    /// <summary>Gets or sets the figure background color.</summary>
    public Color? FigureBackgroundColor { get; set; }

    /// <summary>Gets or sets the data-area background color.</summary>
    public Color? DataBackgroundColor { get; set; }

    /// <summary>Gets or sets the axis color.</summary>
    public Color? AxisColor { get; set; }

    /// <summary>Gets or sets the major grid line color.</summary>
    public Color? GridMajorLineColor { get; set; }

    /// <summary>Gets or sets the legend background color.</summary>
    public Color? LegendBackgroundColor { get; set; }

    /// <summary>Gets or sets the legend font color.</summary>
    public Color? LegendFontColor { get; set; }

    /// <summary>Gets or sets the legend outline color.</summary>
    public Color? LegendOutlineColor { get; set; }

    /// <summary>Creates a style containing the settings represented by the given plot.</summary>
    /// <param name="plot">The plot whose style settings are read.</param>
    /// <returns>A style populated from the plot.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>!axes.MoveNext()</c>.</exception>
    public static PlotStyle FromPlot(Plot plot)
    {
        Color axisColor;
        using (var axes = plot.Axes.GetAxes().GetEnumerator())
        {
            if (!axes.MoveNext())
            {
                throw new InvalidOperationException("Sequence contains no elements");
            }

            axisColor = axes.Current.FrameLineStyle.Color;
        }

        return new PlotStyle
        {
            // plot
            Palette = plot.Add.Palette,
            FigureBackgroundColor = plot.FigureBackground.Color,
            DataBackgroundColor = plot.DataBackground.Color,

            // axes and grids
            AxisColor = axisColor,
            GridMajorLineColor = plot.Grid.MajorLineColor,

            // legend
            LegendBackgroundColor = plot.Legend.BackgroundColor,
            LegendFontColor = plot.Legend.FontColor,
            LegendOutlineColor = plot.Legend.OutlineColor,
        };
    }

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
