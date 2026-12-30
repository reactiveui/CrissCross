// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The rules every shipped palette and colormap keeps.</summary>
internal static class ColorSetChecks
{
    /// <summary>How often a position inside the colormap is drawn.</summary>
    private const int Inside = 6;

    /// <summary>How often a position around the colormap is drawn.</summary>
    private const int Around = 2;

    /// <summary>Gets positions along a colormap: inside it, past both ends, not finite and not a number.</summary>
    internal static Gen<double> Positions => Gen.Int[0, Inside + Around + 1].SelectMany(static pick => pick switch
    {
        < Inside => Gen.Double[0, 1],
        < Inside + Around => Gen.Double[-Around - 1, Around + 1],
        Inside + Around => Gen.OneOf(0D, 1D, -0D, double.Epsilon, double.MaxValue, double.MinValue),
        _ => Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity),
    });

    /// <summary>Checks a palette hands out its colors in order, starting again after the last one.</summary>
    /// <param name="palette">The palette.</param>
    /// <param name="twin">A second palette of the same type.</param>
    /// <param name="index">The color asked for.</param>
    /// <returns>Whether the rule holds.</returns>
    internal static bool Cycles(IPalette palette, IPalette twin, int index)
    {
        var colors = palette.Colors;
        var expected = colors[index % colors.Length];
        return palette.GetColor(index) == expected
            && palette.GetColor((index % colors.Length) + colors.Length) == expected
            && twin.GetColor(index) == expected
            && twin.Name == palette.Name
            && !string.IsNullOrWhiteSpace(palette.Name)
            && twin.Description == palette.Description
            && twin.Colors.AsSpan().SequenceEqual(colors);
    }

    /// <summary>Checks a colormap holds its ends for positions past them and shows nothing for no position.</summary>
    /// <param name="colormap">The colormap.</param>
    /// <param name="twin">A second colormap of the same type.</param>
    /// <param name="position">The position asked for.</param>
    /// <returns>Whether the rule holds.</returns>
    internal static bool Clamps(IColormap colormap, IColormap twin, double position)
    {
        var color = colormap.GetColor(position);
        return double.IsNaN(position)
            ? color == Colors.Transparent
            : color == colormap.GetColor(Math.Min(1, Math.Max(0, position)))
                && color == twin.GetColor(position)
                && color.Alpha == byte.MaxValue
                && twin.Name == colormap.Name
                && !string.IsNullOrWhiteSpace(colormap.Name);
    }
}
