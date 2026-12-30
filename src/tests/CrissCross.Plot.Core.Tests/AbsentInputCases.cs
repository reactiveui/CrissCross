// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks what a caller sees when a plot is given nothing, or numbers that are not numbers.</summary>
internal static partial class AbsentInputCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 120;

    /// <summary>A height halfway between two generated ones.</summary>
    internal const double Halfway = 0.5;

    /// <summary>Generates heights, including ones that are not numbers.</summary>
    internal static readonly Gen<double> Heights = Gen.OneOf(
        Gen.Int[-1, 1].Select(static value => (double)value),
        Gen.Const(double.NaN),
        Gen.Const(double.PositiveInfinity),
        Gen.Const(double.NegativeInfinity),
        Gen.Const(Halfway));

    /// <summary>Gets whether an action refused its arguments.</summary>
    /// <param name="act">The action.</param>
    /// <returns><see langword="true"/> when it threw an argument error.</returns>
    internal static bool Refused(Action act)
    {
        try
        {
            act();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }
}
