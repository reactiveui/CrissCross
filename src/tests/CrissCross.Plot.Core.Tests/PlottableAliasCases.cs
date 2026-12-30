// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>
/// Checks that each shortcut property of a plottable is the style or value it is named after: what is written to one
/// side is read from the other.
/// </summary>
internal static class PlottableAliasCases
{
    /// <summary>The largest size tried.</summary>
    internal const int LargestSize = 200;

    /// <summary>Two different colors.</summary>
    internal static readonly Gen<Drawn<Color, Color>> SampleColors =
        Gen.Select(Gen.UInt, Gen.UInt, static (first, second) => Drawn.Of(Color.FromARGB(first), Color.FromARGB(second)));

    /// <summary>Two sizes.</summary>
    internal static readonly Gen<Drawn<float, float>> Sizes =
        Gen.Select(Gen.Int[0, LargestSize], Gen.Int[0, LargestSize], static (first, second) => Drawn.Of((float)first, (float)second));

    /// <summary>Two texts.</summary>
    internal static readonly Gen<Drawn<string, string>> Texts = Gen.Select(Gen.String, Gen.String, Drawn.Of);

    /// <summary>Two switches.</summary>
    internal static readonly Gen<Drawn<bool, bool>> Flags = Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of);

    /// <summary>Everything a shortcut can be given.</summary>
    internal static readonly Gen<Values> SampleValues = Gen.Select(SampleColors, Sizes, Texts, Flags, static (colors, sizes, texts, flags) => new Values(colors, sizes, texts, flags));

    /// <summary>Writes each value on one side and reads it on the other.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="shortcut">The shortcut property.</param>
    /// <param name="target">What it is a shortcut for.</param>
    /// <param name="values">The value written to the shortcut, then the value written to the target.</param>
    /// <returns>Whether both sides agree both times.</returns>
    internal static bool Same<T>(Side<T> shortcut, Side<T> target, Drawn<T, T> values)
    {
        shortcut.Set(values.First);
        var forward = EqualityComparer<T>.Default.Equals(target.Get(), values.First);
        target.Set(values.Second);
        return forward && EqualityComparer<T>.Default.Equals(shortcut.Get(), values.Second);
    }

    /// <summary>One way to read and write a value.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="Get">Reads it.</param>
    /// <param name="Set">Writes it.</param>
    internal readonly record struct Side<T>(Func<T> Get, Action<T> Set);

    /// <summary>The values tried.</summary>
    /// <param name="Colors">Two colors.</param>
    /// <param name="Sizes">Two sizes.</param>
    /// <param name="Texts">Two texts.</param>
    /// <param name="Flags">Two switches.</param>
    internal sealed record Values(Drawn<Color, Color> Colors, Drawn<float, float> Sizes, Drawn<string, string> Texts, Drawn<bool, bool> Flags);
}
