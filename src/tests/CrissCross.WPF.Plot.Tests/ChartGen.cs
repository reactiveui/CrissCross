// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Holds the generators and checks that the chart property tests share.</summary>
internal static class ChartGen
{
    /// <summary>The number of generated cases for tests that build WPF objects.</summary>
    internal const int Cases = 25;

    /// <summary>The longest generated list.</summary>
    internal const int Longest = 10;

    /// <summary>Whole numbers that are exact as doubles.</summary>
    internal static readonly Gen<double> Value = Gen.Int[-LargestValue, LargestValue].Select(static value => (double)value);

    /// <summary>Short lists of small values.</summary>
    internal static readonly Gen<double[]> Values = Value.Array[1, Longest];

    /// <summary>Short names that are not empty.</summary>
    internal static readonly Gen<string> Name = Gen.String[Gen.Char['a', 'z'], 1, LongestName];

    /// <summary>Colors as six hexadecimal digits.</summary>
    internal static readonly Gen<string> HexColor = Gen.Int[0, LargestColor].Select(static value => $"#{value:X6}");

    /// <summary>Colors that both the plot and the system know by name.</summary>
    internal static readonly Gen<string> NamedColor = Gen.OneOf("Red", "Blue", "Gold", "Crimson");

    /// <summary>The largest generated value.</summary>
    private const int LargestValue = 100;

    /// <summary>The longest generated name.</summary>
    private const int LongestName = 6;

    /// <summary>The largest six digit color.</summary>
    private const int LargestColor = 0xFF_FF_FF;

    /// <summary>Checks a rule over generated input on a chart thread.</summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="gen">The input generator.</param>
    /// <param name="property">The rule.</param>
    /// <returns>A task that gives true when every case holds, and fails with the smallest case otherwise.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<bool> Holds<T>(Gen<T> gen, Func<T, bool> property)
    {
        gen.Sample(property, iter: Cases, threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Compares drawn points with a plain list.</summary>
    /// <param name="actual">The drawn points.</param>
    /// <param name="expected">The expected points.</param>
    /// <returns>True if the lists match in order.</returns>
    internal static bool Same(IReadOnlyList<Coordinates> actual, IReadOnlyList<Coordinates> expected)
    {
        if (actual.Count != expected.Count)
        {
            return false;
        }

        for (var i = 0; i < expected.Count; i++)
        {
            if (actual[i] != expected[i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Pairs positions with values.</summary>
    /// <param name="x">The horizontal positions.</param>
    /// <param name="y">The values.</param>
    /// <returns>The points.</returns>
    internal static Coordinates[] Points(IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        var points = new Coordinates[x.Count];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = new(x[i], y[i]);
        }

        return points;
    }

    /// <summary>Gives the whole numbers from zero.</summary>
    /// <param name="count">How many to give.</param>
    /// <returns>The positions.</returns>
    internal static double[] Positions(int count)
    {
        var positions = new double[count];
        for (var i = 0; i < count; i++)
        {
            positions[i] = i;
        }

        return positions;
    }
}
