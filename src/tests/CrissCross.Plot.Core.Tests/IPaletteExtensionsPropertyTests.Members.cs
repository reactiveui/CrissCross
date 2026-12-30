// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IPaletteExtensions</c>.</summary>
public sealed class IPaletteExtensionsPropertyTests
{
    /// <summary>Checks a list of colors goes round the palette, and derived palettes change each color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColors_CycleThroughThePalette()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Tints.Array[1, Six], Count, static (colors, count) => new PaletteCase(colors, count)), static input =>
        {
            var palette = new Palettes.Custom(input.Colors, "made", "for a test");
            var cycled = palette.GetColors(input.Count);
            var right = cycled.Length == input.Count && palette.Count() == input.Colors.Length;
            for (var i = 0; right && i < cycled.Length; i++)
            {
                right = cycled[i] == input.Colors[i % input.Colors.Length];
            }

            var inverted = palette.Inverted();
            var turned = palette.InvertedHue();
            for (var i = 0; right && i < input.Colors.Length; i++)
            {
                right = inverted.GetColor(i) == input.Colors[i].Inverted() && turned.GetColor(i) == input.Colors[i].InvertedHue();
            }

            return right && inverted.Name == "made (inverted)" && turned.Name == "made (inverted hue)" && inverted.Description == palette.Description
                && Refuses<ArgumentOutOfRangeException>(() => _ = palette.GetColors(-1));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A palette and how many colors are asked of it.</summary>
    /// <param name="Colors">The palette.</param>
    /// <param name="Count">The number asked for.</param>
    private readonly record struct PaletteCase(Color[] Colors, int Count);
}
