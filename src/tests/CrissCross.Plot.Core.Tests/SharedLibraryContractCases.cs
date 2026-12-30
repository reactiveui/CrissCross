// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Colormaps;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the color maps, palettes, tick makers and conversions the library ships.</summary>
internal static class SharedLibraryContractCases
{
    /// <summary>The largest generated number.</summary>
    internal const int Most = 40;

    /// <summary>The side of a drawing.</summary>
    internal const int Side = 100;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>Backs <see cref="SampleColormaps"/>.</summary>
    private static readonly IColormap[] _sampleColormaps = [
        new Algae(), new Amp(), new Balance(), new Blues(), new Curl(), new Deep(), new Delta(), new Dense(), new Diff(), new Greens(), new Haline(),
        new Ice(), new Inferno(), new Jet(), new Magma(), new Matter(), new MellowRainbow(), new Oxy(), new Phase(), new Plasma(), new Rain(),
        new Solar(), new Speed(), new Tarn(), new Tempo(), new Thermal(), new Topo(), new Turbid(), new Turbo(),
    ];

    /// <summary>Gets makes every color map that comes with the library.</summary>
    internal static IColormap[] SampleColormaps => [.. _sampleColormaps];

    /// <summary>Makes a run of days.</summary>
    /// <returns>The days.</returns>
    internal static DateTime[] Days()
    {
        DateTime start = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var dates = new DateTime[Most];
        for (var index = 0; index < dates.Length; index++)
        {
            dates[index] = start.AddDays(index);
        }

        return dates;
    }

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
