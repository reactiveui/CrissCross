// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Picks one of several generators by weight.</summary>
internal static class Weighted
{
    /// <summary>Gives a generator the weight it is picked with.</summary>
    /// <typeparam name="T">The generated type.</typeparam>
    /// <param name="weight">How often the generator is picked, relative to the others.</param>
    /// <param name="generator">The generator.</param>
    /// <returns>The weighted generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WeightedGenerator<T> Of<T>(int weight, Gen<T> generator) => new(weight, generator);

    /// <summary>Picks a generator with a chance in proportion to its weight. Shrinking moves towards the first one.</summary>
    /// <typeparam name="T">The generated type.</typeparam>
    /// <param name="choices">The generators and their weights.</param>
    /// <returns>The combined generator.</returns>
    internal static Gen<T> Choose<T>(params WeightedGenerator<T>[] choices)
    {
        var total = 0;
        foreach (var choice in choices)
        {
            total += choice.Weight;
        }

        return Gen.Int[0, total - 1].SelectMany(roll => Picked(choices, roll));
    }

    /// <summary>Finds the generator whose share of the weights holds a roll.</summary>
    /// <typeparam name="T">The generated type.</typeparam>
    /// <param name="choices">The generators and their weights.</param>
    /// <param name="roll">A number from zero up to the sum of the weights, not including it.</param>
    /// <returns>The generator.</returns>
    private static Gen<T> Picked<T>(WeightedGenerator<T>[] choices, int roll)
    {
        var index = 0;
        while (roll >= choices[index].Weight)
        {
            roll -= choices[index].Weight;
            index++;
        }

        return choices[index].Generator;
    }
}
