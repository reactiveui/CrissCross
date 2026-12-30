// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Colormaps;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CustomInterpolated</c>.</summary>
public sealed class CustomInterpolatedPropertyTests
{
    /// <summary>The most colors in a generated map.</summary>
    private const int MaximumColors = 60;

    /// <summary>Makes positions inside the map, with the ends and the values beside them more often than chance would.</summary>
    private static readonly Gen<double> _positions = Weighted.Choose(
        Weighted.Of(1, Gen.OneOf(0D, 1D, Math.BitDecrement(1D), double.Epsilon)),
        Weighted.Of(4, Gen.Double.Unit));

    /// <summary>Checks a custom map is the smooth or the stepped map of its colors, as asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomMaps_AreTheKindAskedFor()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.UInt.Array[0, MaximumColors], _positions, Gen.Bool, Drawn.Of), static input =>
        {
            var (argb, position, smooth) = input;
            var colors = Array.ConvertAll(argb, Color.FromARGB);
            IColormap expected = smooth ? new CustomInterpolated(colors) : new CustomPalette(colors);
            var actual = new Custom(colors, smooth);
            return actual.GetColor(position) == expected.GetColor(position) && actual.Name == expected.Name;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
