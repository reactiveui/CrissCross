// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Stylers;

/// <summary>Helper methods for setting fonts to all components of a plot.</summary>
/// <param name="plot">The plot whose fonts are managed.</param>
[System.Diagnostics.DebuggerDisplay("FontStyler: {_plot}")]
public class FontStyler(Plot plot)
{
    /// <summary>The plot whose fonts are managed.</summary>
    private readonly Plot _plot = plot;

    /// <summary>Applies a font to common plot components and sets the default for future plot objects.</summary>
    /// <param name="fontName">The requested font family.</param>
    /// <returns>The resolved typeface, or <see langword="null"/> if it cannot be located.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SKTypeface? Set(string fontName) =>
        Set(fontName, FontWeight.Normal, FontSlant.Upright, FontSpacing.Normal);

    /// <summary>Applies a font to common plot components and sets the default for future plot objects.</summary>
    /// <param name="fontName">The requested font family.</param>
    /// <param name="weight">The requested font weight.</param>
    /// <returns>The resolved typeface, or <see langword="null"/> if it cannot be located.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SKTypeface? Set(string fontName, FontWeight weight) =>
        Set(fontName, weight, FontSlant.Upright, FontSpacing.Normal);

    /// <summary>Applies a font to common plot components and sets the default for future plot objects.</summary>
    /// <param name="fontName">The requested font family.</param>
    /// <param name="weight">The requested font weight.</param>
    /// <param name="slant">The requested font slant.</param>
    /// <returns>The resolved typeface, or <see langword="null"/> if it cannot be located.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public SKTypeface? Set(string fontName, FontWeight weight, FontSlant slant) =>
        Set(fontName, weight, slant, FontSpacing.Normal);

    /// <summary>Applies a font to common plot components and sets the default for future plot objects.</summary>
    /// <param name="fontName">The requested font family.</param>
    /// <param name="weight">The requested font weight.</param>
    /// <param name="slant">The requested font slant.</param>
    /// <param name="spacing">The requested font spacing.</param>
    /// <returns>The resolved typeface, or <see langword="null"/> if it cannot be located.</returns>
    public SKTypeface? Set(
        string fontName,
        FontWeight weight,
        FontSlant slant,
        FontSpacing spacing)
    {
        // A name that no font has gives the default typeface, so there is always one to use.
        var typeFace = Fonts.GetTypeface(fontName, weight, slant, spacing);

        // set default font so future added objects will use it
        Fonts.Default = fontName;
        Fonts.DefaultFontStyle = typeFace;

        // title
        _plot.Axes.Title.Label.FontName = fontName;
        _plot.Axes.Title.Label.Font = typeFace;

        // axis labels and ticks
        foreach (var axis in _plot.Axes.GetAxes())
        {
            axis.Label.FontName = fontName;
            axis.Label.Font = typeFace;
            axis.TickLabelStyle.FontName = fontName;
            axis.TickLabelStyle.Font = typeFace;
        }

        // controls newly instantated LabelStyle objects
        Fonts.DefaultFontStyle = typeFace;

        return typeFace;
    }

    /// <summary>
    /// Detects the best font to apply to every label in the plot based on the characters they contain.
    /// If the best font for a label cannot be detected, the most recently configured font will be used.
    /// </summary>
    public void Automatic()
    {
        // title
        _plot.Axes.Title.Label.SetBestFont();

        // axis labels and ticks
        foreach (var axis in _plot.Axes.GetAxes())
        {
            axis.Label.SetBestFont();
            axis.TickLabelStyle.SetBestFont();
        }

        _plot.Legend.SetBestFontOnEachRender = true;
    }
}
