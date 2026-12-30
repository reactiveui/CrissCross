// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the pictures of the plot around the items: legend, axes, grid, backgrounds, panels, patterns and markers.</summary>
public static class DrawnStyleCases
{
    /// <summary>The units an item is placed from the middle.</summary>
    internal const int Near = 2;

    /// <summary>The pixels a mark may be out by.</summary>
    internal const int Rounding = 2;

    /// <summary>A view with no grid line on its edge.</summary>
    internal const double Inside = 9;

    /// <summary>A large marker.</summary>
    internal const float Large = 30;

    /// <summary>A small marker.</summary>
    internal const float Small = 14;

    /// <summary>A thick line.</summary>
    internal const float Thick = 5;

    /// <summary>The color looked for.</summary>
    internal static readonly Color Ink = new(255, 0, 255);

    /// <summary>Gets the marker shapes that draw something.</summary>
    /// <returns>The shapes.</returns>
    public static IEnumerable<MarkerShape> Shapes()
    {
        foreach (var shape in Enum.GetValues<MarkerShape>())
        {
            if (shape != MarkerShape.None)
            {
                yield return shape;
            }
        }
    }

    /// <summary>Gets every alignment.</summary>
    /// <returns>The alignments.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<Alignment> Alignments() => Enum.GetValues<Alignment>();

    /// <summary>Gets the line patterns with gaps.</summary>
    /// <returns>The patterns.</returns>
    public static IEnumerable<Func<LinePattern>> Gapped() =>
        [static () => LinePattern.Dashed, static () => LinePattern.DenselyDashed, static () => LinePattern.Dotted];

    /// <summary>Gets which side of the middle a name puts something.</summary>
    /// <param name="before">Whether it is named for the near side.</param>
    /// <param name="after">Whether it is named for the far side.</param>
    /// <returns>Minus one, zero or one.</returns>
    internal static int Side(bool before, bool after)
    {
        if (before)
        {
            return -1;
        }

        return after ? 1 : 0;
    }

    /// <summary>Makes a plot that keeps its axes and panels, which a blank picture does not have.</summary>
    /// <returns>The plot.</returns>
    internal static Plot Framed()
    {
        var plot = new Plot();
        plot.Layout.Fixed(new PixelPadding(Picture.Margin));
        return plot;
    }

    /// <summary>Puts a colored label on an axis.</summary>
    /// <param name="axis">The axis.</param>
    internal static void Label(IAxis axis)
    {
        axis.Label.Text = "M";
        axis.Label.ForeColor = Ink;
    }
}
