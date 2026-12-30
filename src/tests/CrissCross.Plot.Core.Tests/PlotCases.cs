// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a plot: what it holds, how it finds things on screen, how it saves itself and how it is styled.</summary>
internal static class PlotCases
{
    /// <summary>The largest number of items.</summary>
    internal const int Maximum = 6;

    /// <summary>The width of a picture.</summary>
    internal const int Width = 320;

    /// <summary>The height of a picture.</summary>
    internal const int Height = 240;

    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 40;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The number of ways to move an item.</summary>
    internal const int Moves = 4;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-3;

    /// <summary>Backs <see cref="Formats"/>.</summary>
    private static readonly Drawn<ImageFormat, byte, byte>[] _formats = [
        new(ImageFormat.Png, 0x89, 0x50), new(ImageFormat.Jpeg, 0xFF, 0xD8), new(ImageFormat.Bmp, 0x42, 0x4D), new(ImageFormat.Webp, 0x52, 0x49), new(ImageFormat.Svg, 0x3C, 0x3F),
    ];

    /// <summary>Gets the raster formats and the bytes that start each file.</summary>
    internal static Drawn<ImageFormat, byte, byte>[] Formats => [.. _formats];

    /// <summary>Checks a panel and an axis can each be taken off a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>Whether they went.</returns>
    internal static bool RemovesPanelsAndAxes(Plot plot)
    {
        var panel = new Panels.LegendPanel(plot.Legend);
        plot.Axes.AddPanel(panel);
        var panels = plot.Axes.GetPanels().Length;
        plot.Remove(panel);
        var fewer = plot.Axes.GetPanels().Length == panels - 1;
        plot.Remove(plot.Axes.Left);
        return fewer && plot.Axes.GetPanels().Length == panels - Two;
    }

    /// <summary>Checks a font size is the one asked for.</summary>
    /// <param name="actual">The size found.</param>
    /// <param name="expected">The size wanted.</param>
    /// <returns>Whether it is.</returns>
    internal static bool Sized(float actual, int expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Saves through the method named after a format.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="format">The format.</param>
    /// <param name="path">The file.</param>
    /// <param name="width">The width.</param>
    /// <returns>What was saved.</returns>
    internal static SavedImageInfo Save(Plot plot, ImageFormat format, string path, int width) => format switch
    {
        ImageFormat.Png => plot.SavePng(path, width, Height),
        ImageFormat.Jpeg => plot.SaveJpeg(path, width, Height),
        ImageFormat.Bmp => plot.SaveBmp(path, width, Height),
        ImageFormat.Webp => plot.SaveWebp(path, width, Height),
        _ => plot.SaveSvg(path, width, Height),
    };

    /// <summary>Counts items.</summary>
    /// <typeparam name="T">The kind of item.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int Count<T>(IEnumerable<T> items) => new List<T>(items).Count;

    /// <summary>Checks two lists hold the same items in the same order.</summary>
    /// <param name="actual">The items found.</param>
    /// <param name="expected">The items wanted.</param>
    /// <returns>Whether they do.</returns>
    internal static bool Same(IEnumerable<IPlottable> actual, List<IPlottable> expected)
    {
        var found = new List<IPlottable>(actual);
        if (found.Count != expected.Count)
        {
            return false;
        }

        for (var index = 0; index < found.Count; index++)
        {
            if (found[index] != expected[index])
            {
                return false;
            }
        }

        return true;
    }
}
