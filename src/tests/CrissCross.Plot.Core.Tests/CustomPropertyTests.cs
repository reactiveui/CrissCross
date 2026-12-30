// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Custom</c>.</summary>
public sealed class CustomPropertyTests
{
    /// <summary>Checks a palette made from colors gives those colors, in any of the ways to make one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomPalettes_GiveTheirColors()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.UInt.Array[1, FamilyCases.MaximumSteps], Gen.Int[0, FamilyCases.MaximumIndex], Drawn.Of), static input =>
        {
            var colors = Array.ConvertAll(input.First, Color.FromARGB);
            var index = input.Second;
            var made = Palette.FromColors(colors);
            var named = new Palettes.Custom(colors, null);
            return made.GetColor(index) == colors[index % colors.Length]
                && named.GetColor(index) == colors[index % colors.Length]
                && named.Name == "unnamed"
                && named.Description == "no description";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a palette made from text or colors keeps them, with a name when none is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomPalettes_KeepTheirColors()
    {
        var hex = Gen.Int[0, 0xFFFFFF].Select(static value => $"#{value:x6}").Array[1, 8];

        var checks = PropertyCheck.Holds(hex, static values =>
        {
            var expected = Color.FromHex(values);
            var fromText = Palette.FromColors(values);
            var named = new Palettes.Custom(values, "Name", "Description");
            var unnamed = new Palettes.Custom(expected, null);
            return fromText.Colors.AsSpan().SequenceEqual(expected)
                && Drawn.Of(named.Name, named.Description) == Drawn.Of("Name", "Description")
                && Drawn.Of(unnamed.Name, unnamed.Description) == Drawn.Of("unnamed", "no description")
                && unnamed.Colors.AsSpan().SequenceEqual(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a color map made from colors starts and ends with them, smooth or stepped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomColormaps_StartAndEndWithTheirColors()
    {
        var colors = Gen.Int[0, 0xFFFFFF].Select(static value => Color.FromHex($"#{value:x6}")).Array[2, 8];
        var inputs = Gen.Select(colors, Gen.Bool, Gen.Double.Unit, Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (values, smooth, share) = input;
            var map = new Colormaps.Custom(values, smooth);
            var made = Colormap.FromColors(values, smooth);
            return map.GetColor(0) == values[0]
                && map.GetColor(1) == values[^1]
                && made.GetColor(share) == map.GetColor(share)
                && map.Name.Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
