// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a radial gauge against the levels, colors and labels it was given.</summary>
internal static class GaugeCases
{
    /// <summary>The most gauges.</summary>
    internal const int Maximum = 6;

    /// <summary>The largest level.</summary>
    internal const int Largest = 100;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>A full turn in degrees.</summary>
    internal const int FullTurn = 360;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Makes levels.</summary>
    internal static readonly Gen<int[]> Levels = Gen.Int[1, Largest].Array[1, Maximum];

    /// <summary>Makes a color for each gauge.</summary>
    /// <param name="count">The number.</param>
    /// <returns>The colors.</returns>
    internal static Color[] Colored(int count)
    {
        var colors = new Color[count];
        Array.Fill(colors, Colors.Red);
        return colors;
    }
}
