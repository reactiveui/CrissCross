// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Hatches;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Sets the settings of an object one at a time and reports the ones that do not behave.</summary>
internal static class SettingExpect
{
    /// <summary>The largest whole number tried.</summary>
    private const int Maximum = 40;

    /// <summary>The number of quarters in one.</summary>
    private const float Quarters = 4;

    /// <summary>The inputs to draw. Each one builds a plot.</summary>
    private const int Iterations = 200;

    /// <summary>Makes one value of each simple kind.</summary>
    private static readonly Gen<SettingValues> _values =
        Gen.Select(Gen.Int[1, Maximum], Gen.Int[0, (int)Quarters - 1], Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, Maximum], Gen.UInt, Drawn.Of)
            .Select(static input => new SettingValues(input.First, input.Second / Quarters, input.Third, input.Fourth, input.Fifth));

    /// <summary>Sets every setting of one object.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="target">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal delegate void Apply<in T>(T target, in SettingValues values, List<string> problems);

    /// <summary>Makes a new object for each generated input, sets its settings and checks that each one behaves.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="apply">Sets the settings.</param>
    /// <returns>The number of inputs checked.</returns>
    /// <exception cref="InvalidOperationException">A setting did not keep its value or reach its style.</exception>
    internal static long Holds<T>(Apply<T> apply)
    {
        long count = 0;
        _values.Sample(
            values =>
            {
                count++;
                using var plot = new Plot();
                var problems = new List<string>();
                apply((T)SettingOwners.Make(typeof(T), plot), values, problems);
                return problems.Count == 0 ? true : throw new InvalidOperationException(string.Join("; ", problems));
            },
            iter: Iterations,
            threads: 1);
        return count;
    }

    /// <summary>Sets one setting and reads it back.</summary>
    /// <typeparam name="T">The type of the setting.</typeparam>
    /// <param name="problems">The problems found so far.</param>
    /// <param name="name">The type and name of the setting.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="write">Writes it.</param>
    /// <param name="read">Reads it.</param>
    internal static void Expect<T>(List<string> problems, string name, T value, Action<T> write, Func<T> read)
    {
        write(value);
        var kept = read();
        if (!EqualityComparer<T>.Default.Equals(kept, value))
        {
            problems.Add($"{name}: set {value} but read {kept}");
        }
    }

    /// <summary>Checks a setting named after a style reached the matching member of that style.</summary>
    /// <typeparam name="T">The type of the setting.</typeparam>
    /// <param name="problems">The problems found so far.</param>
    /// <param name="name">The type and name of the setting.</param>
    /// <param name="value">The value that was set.</param>
    /// <param name="read">Reads it.</param>
    internal static void Reach<T>(List<string> problems, string name, T value, Func<T> read)
    {
        var reached = read();
        if (!EqualityComparer<T>.Default.Equals(reached, value))
        {
            problems.Add($"{name}: set {value} but its style has {reached}");
        }
    }

    /// <summary>Checks a setting that follows another object takes no value of its own.</summary>
    /// <typeparam name="T">The type of the setting.</typeparam>
    /// <param name="problems">The problems found so far.</param>
    /// <param name="name">The type and name of the setting.</param>
    /// <param name="value">The value to set.</param>
    /// <param name="write">Writes it.</param>
    /// <param name="read">Reads it.</param>
    internal static void Ignores<T>(List<string> problems, string name, T value, Action<T> write, Func<T> read)
    {
        var followed = read();
        write(value);
        var kept = read();
        if (!EqualityComparer<T>.Default.Equals(kept, followed))
        {
            problems.Add($"{name}: set {value} and read {kept} in place of {followed}");
        }
    }

    /// <summary>Chooses a single precision number.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static float AsSingle(in SettingValues values) => values.Whole + values.Part;

    /// <summary>Chooses a double precision number.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double AsNumber(in SettingValues values) => AsSingle(values);

    /// <summary>Chooses a color.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color Tint(in SettingValues values) => Color.FromARGB(values.Argb);

    /// <summary>Chooses a line pattern.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The pattern.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static LinePattern Pattern(in SettingValues values) => LinePattern.GetAllPatterns()[values.Whole % LinePattern.GetAllPatterns().Length];

    /// <summary>Chooses a hatch.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The hatch.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Striped Hatch(in SettingValues values) => new(Member<StripeDirection>(values));

    /// <summary>Chooses a padding.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The padding.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static PixelPadding Padding(in SettingValues values) => new(values.Whole, values.Part, values.Whole, values.Part);

    /// <summary>Chooses an offset.</summary>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The offset.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static PixelOffset Offset(in SettingValues values) => new(values.Whole, values.Part);

    /// <summary>Chooses a member of an enum.</summary>
    /// <typeparam name="T">The enum.</typeparam>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The member.</returns>
    internal static T Member<T>(in SettingValues values)
        where T : struct, Enum
    {
        var members = Enum.GetValues<T>();
        return members[values.Whole % members.Length];
    }
}
