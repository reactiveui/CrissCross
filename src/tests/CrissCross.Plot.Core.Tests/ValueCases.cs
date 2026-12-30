// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the arithmetic and drawing of the small types plots are described with.</summary>
internal static class ValueCases
{
    /// <summary>The side of the drawing.</summary>
    internal const int Side = 100;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 40;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The words drawn.</summary>
    internal const string Words = "label";

    /// <summary>Half of the way from one color to another.</summary>
    internal const double Midway = 0.5;

    /// <summary>Makes four different positions.</summary>
    internal static readonly Gen<Drawn<int, int, int, int>> Numbers = Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Gen.Int[1, Most], Gen.Int[1, Most], Drawn.Of);

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>Gets whether an action is refused.</summary>
    /// <param name="action">The action.</param>
    /// <returns>Whether it threw.</returns>
    internal static bool Throws(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
