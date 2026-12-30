// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the arithmetic of the rectangles, lines, limits and statistics.</summary>
internal static class GeometryModelCases
{
    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 100;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The number of alignments.</summary>
    internal const int Alignments = 9;

    /// <summary>An amount smaller than a quarter of the smallest side.</summary>
    internal const float Sliver = 0.125F;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>Makes four whole numbers.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>> Four =
        Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[-Largest, Largest], Gen.Int[1, Largest], Gen.Int[1, Largest], Drawn.Of);

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
