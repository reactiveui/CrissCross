// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Applies and compares any <see cref="IPlotStyle"/>.</summary>
public static class PlotStyleRules
{
    /// <summary>Applies a style's values to a plot, leaving alone the settings the style has no value for.</summary>
    /// <param name="style">The style.</param>
    /// <param name="plot">The plot to update.</param>
    public static void Apply(IPlotStyle style, Plot plot)
    {
        ArgumentExceptionHelper.ThrowIfNull(style);
        ArgumentExceptionHelper.ThrowIfNull(plot);

        ApplyPlotColors(style, plot);
        ApplyLegendColors(style, plot);
    }

    /// <summary>Copies the values of a style that differ from another style into a new style.</summary>
    /// <param name="style">The style to copy from.</param>
    /// <param name="other">The style to compare with.</param>
    /// <returns>A style holding only the values that differ.</returns>
    public static PlotStyle WhereDifferent(IPlotStyle style, IPlotStyle other)
    {
        ArgumentExceptionHelper.ThrowIfNull(style);
        ArgumentExceptionHelper.ThrowIfNull(other);

        return new()
        {
            Palette = style.Palette != other.Palette ? style.Palette : null,
            FigureBackgroundColor = Changed(style.FigureBackgroundColor, other.FigureBackgroundColor),
            DataBackgroundColor = Changed(style.DataBackgroundColor, other.DataBackgroundColor),
            AxisColor = Changed(style.AxisColor, other.AxisColor),
            GridMajorLineColor = Changed(style.GridMajorLineColor, other.GridMajorLineColor),
            LegendBackgroundColor = Changed(style.LegendBackgroundColor, other.LegendBackgroundColor),
            LegendFontColor = Changed(style.LegendFontColor, other.LegendFontColor),
            LegendOutlineColor = Changed(style.LegendOutlineColor, other.LegendOutlineColor),
        };
    }

    /// <summary>Keeps a color only when it differs.</summary>
    /// <param name="value">The color.</param>
    /// <param name="other">The color to compare with.</param>
    /// <returns>The color, or null when both are the same.</returns>
    private static Color? Changed(Color? value, Color? other) => value != other ? value : null;

    /// <summary>Applies the background, palette, axis and grid settings.</summary>
    /// <param name="style">The style.</param>
    /// <param name="plot">The plot to update.</param>
    private static void ApplyPlotColors(IPlotStyle style, Plot plot)
    {
        if (style.FigureBackgroundColor is { } figure)
        {
            plot.FigureBackground.Color = figure;
        }

        if (style.DataBackgroundColor is { } data)
        {
            plot.DataBackground.Color = data;
        }

        if (style.Palette is { } palette)
        {
            plot.Add.Palette = palette;
        }

        if (style.AxisColor is { } axis)
        {
            plot.Axes.Color(axis);
        }

        if (style.GridMajorLineColor is not { } grid)
        {
            return;
        }

        plot.Grid.MajorLineColor = grid;
    }

    /// <summary>Applies the legend settings.</summary>
    /// <param name="style">The style.</param>
    /// <param name="plot">The plot to update.</param>
    private static void ApplyLegendColors(IPlotStyle style, Plot plot)
    {
        if (style.LegendBackgroundColor is { } background)
        {
            plot.Legend.BackgroundColor = background;
        }

        if (style.LegendFontColor is { } font)
        {
            plot.Legend.FontColor = font;
        }

        if (style.LegendOutlineColor is not { } outline)
        {
            return;
        }

        plot.Legend.OutlineColor = outline;
    }
}
