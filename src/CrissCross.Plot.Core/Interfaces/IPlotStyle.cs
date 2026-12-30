// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The colors and palette that give a plot its look. A value of null leaves the plot's own setting.</summary>
public interface IPlotStyle
{
    /// <summary>Gets or sets the plot palette.</summary>
    IPalette? Palette { get; set; }

    /// <summary>Gets or sets the figure background color.</summary>
    Color? FigureBackgroundColor { get; set; }

    /// <summary>Gets or sets the data-area background color.</summary>
    Color? DataBackgroundColor { get; set; }

    /// <summary>Gets or sets the axis color.</summary>
    Color? AxisColor { get; set; }

    /// <summary>Gets or sets the major grid line color.</summary>
    Color? GridMajorLineColor { get; set; }

    /// <summary>Gets or sets the legend background color.</summary>
    Color? LegendBackgroundColor { get; set; }

    /// <summary>Gets or sets the legend font color.</summary>
    Color? LegendFontColor { get; set; }

    /// <summary>Gets or sets the legend outline color.</summary>
    Color? LegendOutlineColor { get; set; }
}
