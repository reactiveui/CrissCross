// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the styling contracts on everything that offers them.</summary>
internal static class StyleCases
{
    /// <summary>The largest generated number.</summary>
    internal const int Most = 40;

    /// <summary>The largest rounding error allowed.</summary>
    internal const float Tolerance = 0.001F;

    /// <summary>Backs <see cref="SampleColors"/>.</summary>
    private static readonly Color[] _sampleColors = [Colors.Red, Colors.Green, Colors.Blue, Colors.Black, Colors.White, Colors.Orange];

    /// <summary>Backs <see cref="Names"/>.</summary>
    private static readonly string[] _names = Sorted();

    /// <summary>Backs <see cref="Parts"/>.</summary>
    private static readonly Func<object>[] _parts = [
        static () => new LegendItem(),
        static () => new MarkerStyle(),
        static () => new ArrowStyle(),
        static () => new Bar(),
        static () => new Box(),
        static () => new RadarSeries(),
        static () => new PolarAxisCircle(1),
        static () => new PolarAxisSpoke(Angle.FromDegrees(0), 1),
    ];

    /// <summary>Gets the colors used.</summary>
    internal static Color[] SampleColors => [.. _sampleColors];

    /// <summary>Gets the names of everything in the catalogue, in a fixed order.</summary>
    internal static string[] Names => [.. _names];

    /// <summary>Gets makes each styled object that is not added to a plot on its own.</summary>
    internal static Func<object>[] Parts => [.. _parts];

    /// <summary>Gets makes a subject, a number and two colors.</summary>
    internal static Gen<StyleInput> Inputs => Gen.Select(
        Gen.Int[0, Names.Length + Parts.Length - 1],
        Gen.Int[1, Most],
        Gen.Int[0, SampleColors.Length - 1],
        Gen.Int[0, SampleColors.Length - 1],
        static (subject, number, first, second) => new StyleInput(subject, number, first, second));

    /// <summary>Gets the names in the catalogue in a fixed order.</summary>
    /// <returns>The names.</returns>
    internal static string[] Sorted()
    {
        string[] names = [.. PlottableCatalogue.GetNames()];
        Array.Sort(names, StringComparer.Ordinal);
        return names;
    }

    /// <summary>Makes the object a number stands for.</summary>
    /// <param name="plot">The plot to add to.</param>
    /// <param name="subject">The number.</param>
    /// <returns>The object.</returns>
    internal static object Subject(Plot plot, int subject) =>
        subject < Names.Length ? PlottableCatalogue.Items[Names[subject]][0](plot) : Parts[subject - Names.Length]();

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(float actual, float expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>A subject and what it is given.</summary>
    /// <param name="Subject">The number of the subject.</param>
    /// <param name="Number">A size.</param>
    /// <param name="First">The position of the first color.</param>
    /// <param name="Second">The position of the second color.</param>
    internal readonly record struct StyleInput(int Subject, int Number, int First, int Second);
}
